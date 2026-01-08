
//* Copyright (c) 2026 Kazuo Kawamura
//*
//* 本ソースコードは MIT License に基づき配布されています。
//*
//* 詳細については LICENSE ファイルを参照してください。


using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
/* システムメニュー変更処理*/
using System.Runtime.InteropServices;

namespace PCalen
{
    public partial class PCalenForm : Form
    {
        // class FileIOの初期化
         FileIO m_fileIO = new FileIO();
        // class UTimeIOの初期化
        UTimeIO m_uTimeIO = new UTimeIO();
        // class HolidayCalcの初期化
        HCalc m_hc = new HCalc();
        // class DSetの初期化
        DSet m_dSet = new DSet();
        // class POutの初期化
        POut m_pout = new POut();

        // ##### 変数宣言及び初期化 #####

        // ラベルコントロール配列(曜日)の作成
        private System.Windows.Forms.Label[] lbYoubi = new Label[7];
        // ラベルコントロール配列(日付)の作成
        private System.Windows.Forms.Label[] lbDate = new Label[Comm.iSumTargetDay];
        // ラベルコントロール配列(祝日名称)の作成
        private System.Windows.Forms.Label[] lbSyuku = new Label[Comm.iSumTargetDay];
        // ラベルコントロール配列(年単位：メモ)の作成(誕生日など)
        private System.Windows.Forms.Label[] lbMemoY = new Label[Comm.iSumTargetDay];
        // テキストコントロール配列(単純メモ)の作成
        private System.Windows.Forms.TextBox[] txtMemo = new TextBox[Comm.iSumTargetDay];
        // グループボックスコントロール配列の作成
        private System.Windows.Forms.GroupBox[] gbUnit = new GroupBox[Comm.iSumTargetDay];

        // ToolTipの作成(txtMemoで文字列がボックスをはみ出したときに使用)
        ToolTip toolTipMsg = new ToolTip();

        // 年・月 初期値
        private string strYearOrg;
        private string strMonthOrg;
        //private bool bTxtYear;
        //private bool bTxtMonth;

        // txtMemoにEnterしたらLeaveまで背景色を変化させないようにする処理
        bool flgTxtMemoFocused;

        // primary display 幅と高さ
        private int iPriW, iPriH;
        // 当日を特定(現在未使用)
        //int iToday = 0;
        int iTodayNum = 0;

        /***************************/
        /* システムメニュー変更処理*/
        /***************************/
        /*---------------------------------------------------------------------------------*/
        [StructLayout(LayoutKind.Sequential)]
        struct MENUITEMINFO
        {
            public uint cbSize;
            public uint fMask;
            public uint fType;
            public uint fState;
            public uint wID;
            public IntPtr hSubMenu;
            public IntPtr hbmpChecked;
            public IntPtr hbmpUnchecked;
            public IntPtr dwItemData;
            public string dwTypeData;
            public uint cch;
            public IntPtr hbmpItem;

            // return the size of the structure
            public static uint sizeOf
            {
                get { return (uint)Marshal.SizeOf(typeof(MENUITEMINFO)); }
            }
        }

        [DllImport("user32.dll")]
        static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        static extern bool InsertMenuItem(IntPtr hMenu, uint uItem, bool fByPosition,
          [In] ref MENUITEMINFO lpmii);

        private const uint MENU_ID_01 = 0x0001;
        private const uint MENU_ID_02 = 0x0002;
        private const uint MENU_ID_03 = 0x0003;

        private const uint MFT_BITMAP = 0x00000004;
        private const uint MFT_MENUBARBREAK = 0x00000020;
        private const uint MFT_MENUBREAK = 0x00000040;
        private const uint MFT_OWNERDRAW = 0x00000100;
        private const uint MFT_RADIOCHECK = 0x00000200;
        private const uint MFT_RIGHTJUSTIFY = 0x00004000;
        private const uint MFT_RIGHTORDER = 0x000002000;

        private const uint MFT_SEPARATOR = 0x00000800;
        private const uint MFT_STRING = 0x00000000;

        private const uint MIIM_FTYPE = 0x00000100;
        private const uint MIIM_STRING = 0x00000040;
        private const uint MIIM_ID = 0x00000002;

        private const uint WM_SYSCOMMAND = 0x0112;
        /*---------------------------------------------------------------------------------*/

        public PCalenForm()
        {
            InitializeComponent();


            /***************************/
            /* システムメニュー変更処理*/
            /***************************/
            /*---------------------------------------------------------------------------------*/
            IntPtr hSysMenu = GetSystemMenu(this.Handle, false);

            MENUITEMINFO item1 = new MENUITEMINFO();
            item1.cbSize = (uint)Marshal.SizeOf(item1);
            item1.fMask = MIIM_FTYPE;
            item1.fType = MFT_SEPARATOR;
            InsertMenuItem(hSysMenu, 5, true, ref item1);

            MENUITEMINFO item2 = new MENUITEMINFO();
            item2.cbSize = (uint)Marshal.SizeOf(item2);
            item2.fMask = MIIM_STRING | MIIM_ID;
            item2.wID = MENU_ID_01;
            item2.dwTypeData = "印刷";
            InsertMenuItem(hSysMenu, 6, true, ref item2);
            /*---------------------------------------------------------------------------------*/
        }

        private void PCalenForm_Load(object sender, EventArgs e)
        {
            // 表示位置指定
            Screen s = (Screen)System.Windows.Forms.Screen.PrimaryScreen;
            iPriW = s.WorkingArea.Width;
            iPriH = s.WorkingArea.Height;
//            this.Location = new Point(Comm.iPCalenPosX, Comm.iPCalenPosY);
            this.Location = new Point(Comm.iPCalenPosX, (iPriH - this.Size.Height) / 2);
            // ロード時は、本日の日付が含まれる月を表示する
            DateTime dt = DateTime.Now;
            int iYear = dt.Year;
            string strYear = iYear.ToString();
            int iMonth = dt.Month;
            string strMonth = iMonth.ToString();

            int posLeft = 50;
//            int posTop = 50;
            int posTop = 48;
            int posIntW = 100;
//            int posIntH = 102;
            int posIntH = 89;
            //            int posTop2 = 10;
            int posTop2 = 4;

            // コントロールのインスタンス作成し、プロパティを設定する
            this.SuspendLayout();

            // 曜日設定(固定)
            for (int i = 0; i < 7; i++) {
                //インスタンス作成
                this.lbYoubi[i] = new System.Windows.Forms.Label();
                //プロパティ設定
                this.lbYoubi[i].Name = "lbYoubi" + i.ToString();
                this.lbYoubi[i].Size = new Size(Comm.iDefW, Comm.iDefH);
                this.lbYoubi[i].Font = new Font("Arial", 9, FontStyle.Bold);
//                this.lbYoubi[i].Location = new Point(posLeft + i * posIntW, posTop + 20);
                this.lbYoubi[i].Location = new Point(posLeft + i * posIntW, posTop + 18);
            }
            this.lbYoubi[0].Text = "sun";
            this.lbYoubi[0].ForeColor = ColorTranslator.FromHtml(Comm.cRed);
            this.lbYoubi[1].Text = "mon";
            this.lbYoubi[2].Text = "tue";
            this.lbYoubi[3].Text = "wed";
            this.lbYoubi[4].Text = "thu";
            this.lbYoubi[5].Text = "fri";
            this.lbYoubi[6].Text = "sat";
            this.lbYoubi[6].ForeColor = ColorTranslator.FromHtml(Comm.cBlu);

            // 日付・祝日名称設定(可変)
            // ロード時は、インスタンス作成と基本プロパティの設定のみ行い、とりあえず、非表示にしておく
            int j = 0;
            int k = 0;
            for (int i = 0; i < Comm.iSumTargetDay; i++) {
                k++;
                if (i % 7 == 0) {
                    j++;
                    k = 0;
                }

                // lbDate
                // インスタンス作成
                this.lbDate[i] = new System.Windows.Forms.Label();
                //プロパティ設定
                this.lbDate[i].Name = "lb" + i.ToString();
                this.lbDate[i].Text = i.ToString();
                //this.lbDate[i].BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                this.lbDate[i].Size = new Size(Comm.iDefW / 3, 15);
                this.lbDate[i].Font = new Font("Meiryo UI", 9, FontStyle.Regular);
                this.lbDate[i].Location = new Point(posLeft + k * posIntW, posTop2 + j * posIntH);
                if (k == 0) {
                    this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cRed);
                }
                if (k == 6) {
                    this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cBlu);
                }
                this.lbDate[i].Visible = false;

                //lbSyuku
                //インスタンス作成
                this.lbSyuku[i] = new System.Windows.Forms.Label();
                //プロパティ設定
                this.lbSyuku[i].Name = "lbSyuku" + i.ToString();
                this.lbSyuku[i].Text = i.ToString();
                this.lbSyuku[i].Size = new Size(Comm.iDefW, Comm.iDefH);
                this.lbSyuku[i].Font = new Font("Meiryo UI", 9, FontStyle.Regular);
                this.lbSyuku[i].ForeColor = ColorTranslator.FromHtml(Comm.cRed);
                this.lbSyuku[i].AutoSize = true;
                //this.lbSyuku[i].BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                this.lbSyuku[i].Location = new Point(posLeft + k * posIntW, 17 + posTop2 + j * posIntH);
                this.lbSyuku[i].Visible = false;

                //lbMemoY
                //インスタンス作成
                this.lbMemoY[i] = new System.Windows.Forms.Label();
                //プロパティ設定
                this.lbMemoY[i].AutoEllipsis = true;
                this.lbMemoY[i].Name = "lbMemoY" + i.ToString();
                this.lbMemoY[i].Text = i.ToString();
                this.lbMemoY[i].Size = new Size(Comm.iDefW, Comm.iDefH);
                this.lbMemoY[i].ForeColor = ColorTranslator.FromHtml(Comm.cMemoY);
                //this.lbMemoY[i].BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                this.lbMemoY[i].Location = new Point(posLeft + k * posIntW, 32 + posTop2 + j * posIntH);
                this.lbMemoY[i].Visible = false;

                //txtMemo
                //インスタンス作成
                this.txtMemo[i] = new System.Windows.Forms.TextBox();
                //プロパティ設定
                this.txtMemo[i].Name = "txtMemo" + i.ToString();
                this.txtMemo[i].Text = i.ToString();
                this.txtMemo[i].Multiline = true;
                this.txtMemo[i].Size = new Size(Comm.iDefW, Comm.iTxtMemoH);
                this.txtMemo[i].ForeColor = ColorTranslator.FromHtml(Comm.cTxtMemo);
                this.txtMemo[i].BackColor = SystemColors.Control;
                this.txtMemo[i].BorderStyle = System.Windows.Forms.BorderStyle.None;
                this.txtMemo[i].Location = new Point(posLeft + k * posIntW, 47 + posTop2 + j * posIntH);
                this.txtMemo[i].Visible = false;
                this.txtMemo[i].MouseEnter += new EventHandler(this.txtMemo_MouseEnter);
                this.txtMemo[i].MouseLeave += new EventHandler(this.txtMemo_MouseLeave);
                this.txtMemo[i].Enter += new EventHandler(this.txtMemo_Enter);
                this.txtMemo[i].Leave += new EventHandler(this.txtMemo_Leave);
                this.txtMemo[i].PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtMemo_PreviewKeyDown);

                //gbUnit
                //インスタンス作成
                this.gbUnit[i] = new System.Windows.Forms.GroupBox();
                //プロパティ設定
                this.gbUnit[i].Name = "gbUnit" + i.ToString();
                this.gbUnit[i].Text = "";
//                this.gbUnit[i].Size = new Size(Comm.iDefW + 12,
//                                               Comm.iDefH * 4 + Comm.iTxtMemoH + Comm.iDateH);
//                this.gbUnit[i].Location = new Point(posLeft - 6 + k * posIntW, posTop2 - 12 + j * posIntH);
                this.gbUnit[i].Size = new Size(Comm.iDefW + 12,
                                                Comm.iDefF + 4);
                this.gbUnit[i].Location = new Point(posLeft - 6 + k * posIntW, posTop2 - 10 + j * posIntH);
                this.gbUnit[i].Visible = false;
            }

            //フォームにコントロールを追加
            this.Controls.AddRange(this.lbYoubi);
            this.Controls.AddRange(this.lbDate);
            this.Controls.AddRange(this.lbSyuku);
            this.Controls.AddRange(this.lbMemoY);
            this.Controls.AddRange(this.txtMemo);
            this.Controls.AddRange(this.gbUnit);
            this.ResumeLayout(false);

            // 日付と祝日名称をセットする
            setData(strYear, strMonth);

            // Year, Monthテキストボックスが直接処理された場合の判定フラグ
            //bTxtYear = false;
            //bTxtMonth = false;

            flgTxtMemoFocused = false;
        }

        private void setData(string strYear, string strMonth)
        {
            // 当日を特定(現在未使用)
            DateTime dt2 = DateTime.Now;
            int iToday = dt2.Day;

            // DSetクラスからデータを取得
            m_dSet.fileReadMemoY(strYear, strMonth);
            m_dSet.fileReadTextMemo(strYear, strMonth);
            m_dSet.fileReadHoliday(strYear, strMonth);

            //// class HCalc パブリックプロパティの初期化
            // memoY
            m_hc.numY = m_dSet.numMemoY;
            m_hc.strYValue = m_dSet.strMemoYValue;
            m_hc.lY_TimeStamp = m_dSet.lArrMemoY_TimeStamp;
            m_hc.strYID = m_dSet.strArrTargetMonthMemoYID;
            // textMemo
            m_hc.numText = m_dSet.numTextMemo;
            m_hc.strTextValue = m_dSet.strTextMemoValue;
            m_hc.lText_TimeStamp = m_dSet.lArrTextMemo_TimeStamp;
            m_hc.strTextID = m_dSet.strArrTargetTextMemoID;
            // textHoliday
            m_hc.iSectionHoliday = m_dSet.iSectionNum;
            m_hc.iHolidayIndex = m_dSet.iHolidayIndex;
            m_hc.numHoliday = m_dSet.numTextHoliday;
            m_hc.strHolidayValue = m_dSet.strTextHolidayValue;
            m_hc.lHoliday_TimeStamp = m_dSet.lArrTextHoliday_TimeStamp;

            // 祝日計算処理
            m_hc.happyHoliday(strYear, strMonth);
            m_hc.targetMonth(strYear, strMonth);
            m_hc.subHoliday(strYear, strMonth);

            // 日付・祝日名称・memoY・txtMemoのラベルのプロパティをデフォルトに戻し、一旦、非表示に設定する
            int j = 0;
            int k = 0;
            for (int i = 0; i < Comm.iSumTargetDay; i++) {
                k++;
                if (i % 7 == 0) {
                    j++;
                    k = 0;
                }
                this.lbDate[i].ForeColor = Color.Black;
                if (k == 0) {
                    this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cRed);
                }
                if (k == 6) {
                    this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cBlu);
                }
                this.lbDate[i].Visible = false;
                this.lbSyuku[i].ForeColor = ColorTranslator.FromHtml(Comm.cRed);
                this.lbSyuku[i].Visible = false;
                this.lbMemoY[i].ForeColor = ColorTranslator.FromHtml(Comm.cMemoY);
                this.txtMemo[i].ForeColor = ColorTranslator.FromHtml(Comm.cTxtMemo);
                this.lbMemoY[i].Visible = false;
                this.txtMemo[i].Visible = false;
                this.gbUnit[i].Visible = false;
            }

            // 日付・祝日名称 設定()
            // 指定月のカレンダーを表示するのに何行必要か調べておく
            // 以下のパターン以外は、全て5行
            int rowNum = 5;
            if (HCalc.iLastDay == 31) {
                // １日が金曜, 土曜の場合は、6行必要
                if ((int)HCalc.iFirstDays > 4) {
                    rowNum = 6;
                }
            }
            if (HCalc.iLastDay == Comm.iTxtMemoH) {
                // １日が土曜の場合は、6行必要
                if ((int)HCalc.iFirstDays > 5) {
                    rowNum = 6;
                }
            }
            if (HCalc.iLastDay == 28) {
                // １日が日曜なら、4行でよい
                if ((int)HCalc.iFirstDays == 0) {
                    rowNum = 4;
                }
            }

            j = 0;
            k = 0;
            for (int i = 0; i < Comm.iSumTargetDay; i++) {
                k++;
                if (i % 7 == 0) {
                    j++;
                    k = 0;
                    if (j > rowNum) {
                        break;
                    }
                }
                this.lbDate[i].BackColor = SystemColors.Control;   // 一旦初期化
                DateTime dt = m_uTimeIO.FromUnixTime(HCalc.lArrTargetDay_TimeStamp[i]);
                this.lbDate[i].Text = dt.Day.ToString();
                this.lbSyuku[i].Text = HCalc.strArrTargetMonthHolidayID[i];
                if (this.lbSyuku[i].Text != "") {
                    this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cRed);
                }
                // memoデータの格納
                this.lbMemoY[i].Text = m_dSet.strArrTargetMonthMemoYID[i];
                this.txtMemo[i].Text = m_dSet.strArrTargetTextMemoID[i];
                // 当日を特定(現在未使用)
                if (iToday == dt.Day) {
                    iTodayNum = i;
                }
                // 当月を表示する行列に含まれる 前月・翌月分のデータの色分け
                if (dt.Month != Int32.Parse(strMonth)) {
                    // 日付と祝日名称
                    this.lbSyuku[i].ForeColor = ColorTranslator.FromHtml(Comm.cPnk);
                    if (this.lbSyuku[i].Text != "") {
                        this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cPnk);
                    }
                    else {
                        this.lbDate[i].ForeColor = Color.LightGray;
                        if (k == 0) {
                            this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cPnk);
                        }
                        if (k == 6) {
                            this.lbDate[i].ForeColor = ColorTranslator.FromHtml(Comm.cLSB);
                        }
                    }
                    // memoYとtxtMemo
                    this.lbMemoY[i].ForeColor = ColorTranslator.FromHtml(Comm.cMemoYBA);
                    this.txtMemo[i].ForeColor = ColorTranslator.FromHtml(Comm.cTxtMemoBA);
                }
                this.lbDate[i].Visible = true;
                this.lbSyuku[i].Visible = true;
                this.lbMemoY[i].Visible = true;
                this.txtMemo[i].Visible = true;
                this.gbUnit[i].Visible = true;
            }
            // テキストボックスに年・月を表示させる
            txtYear.Text = strYear;
            txtMonth.Text = strMonth;

            //2019/06/17
            // したいこと
            // カレンダーが表示されたときは、当日のtxtMemoの背景色をwhiteにする
            // メモをクリックした後、何もせずに他の月、年に移動したときは、
            // 背景色を元に戻す


            // 当日を特定
            // ロード時は、本日の日付が含まれる月を表示し、日付の背景を若干濃いグレーにする
            DateTime dt1 = DateTime.Now;
            int iYear = dt1.Year;
            string strYear1 = iYear.ToString();
            int iMonth = dt1.Month;
            string strMonth1 = iMonth.ToString();
            if (strYear == strYear1 && strMonth == strMonth1) {
                this.lbDate[iTodayNum].BackColor = SystemColors.ControlLight;
            }

        }

        /*==================*/
        /* 各種イベント処理 */
        /*==================*/

        /*--------------*/
        /* 1. txtYear   */
        /*--------------*/

        // MouseEnterでテキストボックスであることを明示する
        private void txtYear_MouseEnter(object sender, EventArgs e)
        {
            this.txtYear.BackColor = Color.White;
        }

        // MouseLeaveでテキストボックスであることの明示を終了する
        private void txtYear_MouseLeave(object sender, EventArgs e)
        {
            this.txtYear.BackColor = SystemColors.Control;
        }

        private void txtYear_Enter(object sender, EventArgs e)
        {
            strYearOrg = this.txtYear.Text;
        }

        private void txtYear_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                btOK.Select();
            }
        }

        private void txtYear_Leave(object sender, EventArgs e)
        {
            string strYear = this.txtYear.Text;
            string strMonth = this.txtMonth.Text;
            // strYearが文字列が数値に変換できるか確認
            int i;
            if (int.TryParse(strYear, out i)) {
                if (strMonth != "") {
                    int iYear = i;
                    if (iYear > Comm.iMaxYear) {
                        iYear = Comm.iMaxYear;
                    }
                    if (iYear < Comm.iMinYear) {
                        iYear = Comm.iMinYear;
                    }
                    strYear = iYear.ToString();
                }
            }
            else {
                strYear = strYearOrg;
            }
            setData(strYear, strMonth);

            // フォーカスが外れたときはテキストボックスの背景色をフォームの背景色と同化させる
            this.txtYear.BackColor = SystemColors.Control;
        }

        private void btPrevY_Click(object sender, EventArgs e)
        {
            string strYear = this.txtYear.Text;
            string strMonth = this.txtMonth.Text;
            int iYear = Int32.Parse(strYear);
            iYear--;
            if (iYear < Comm.iMinYear) {
                iYear = Comm.iMinYear;
            }
            strYear = iYear.ToString();
            setData(strYear, strMonth);
        }

        private void btNextY_Click(object sender, EventArgs e)
        {
            string strYear = this.txtYear.Text;
            string strMonth = this.txtMonth.Text;
            int iYear = Int32.Parse(strYear);
            iYear++;
            if (iYear > Comm.iMaxYear) {
                iYear = Comm.iMaxYear;
            }
            strYear = iYear.ToString();
            setData(strYear, strMonth);
        }

        /*--------------*/
        /* 2. txtMonth  */
        /*--------------*/

        private void txtMonth_Enter(object sender, EventArgs e)
        {
            strMonthOrg = this.txtMonth.Text;
        }

        private void txtMonth_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                btOK.Select();
            }
        }

        // MouseEnterでテキストボックスであることを明示する
        private void txtMonth_MouseEnter(object sender, EventArgs e)
        {
            this.txtMonth.BackColor = Color.White;
        }

        // MouseLeaveでテキストボックスであることの明示を終了する
        private void txtMonth_MouseLeave(object sender, EventArgs e)
        {
            this.txtMonth.BackColor = SystemColors.Control;
        }

        private void txtMonth_Leave(object sender, EventArgs e)
        {
            string strYear = this.txtYear.Text;
            string strMonth = this.txtMonth.Text;
            // strMonthが文字列が数値に変換できるか確認
            int i;
            if (int.TryParse(strMonth, out i)) {
                if (strYear != "") {
                    int iMonth = i;
                    if (iMonth > 12) {
                        iMonth = 12;
                    }
                    if (iMonth < 1) {
                        iMonth = 1;
                    }
                    strMonth = iMonth.ToString();
                }
            }
            else {
                strMonth = strMonthOrg;
            }
            setData(strYear, strMonth);

            // フォーカスが外れたときはテキストボックスの背景色をフォームの背景色と同化させる
            this.txtMonth.BackColor = SystemColors.Control;
        }

        private void btPrevM_Click(object sender, EventArgs e)
        {
            string strYear = this.txtYear.Text;
            string strMonth = this.txtMonth.Text;
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);
            iMonth--;
            if (iMonth < 1) {
                iYear--;
                if (iYear == Comm.iMinYear) {
                    iYear = Comm.iMinYear;
                }
                iMonth = 12;
            }
            strYear = iYear.ToString();
            strMonth = iMonth.ToString();
            setData(strYear, strMonth);
        }

        private void btNextM_Click(object sender, EventArgs e)
        {
            string strYear = this.txtYear.Text;
            string strMonth = this.txtMonth.Text;
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);
            iMonth++;
            if (iMonth > 12) {
                iYear++;
                if (iYear == Comm.iMaxYear) {
                    iYear = Comm.iMaxYear;
                }
                iMonth = 1;
            }
            strYear = iYear.ToString();
            strMonth = iMonth.ToString();
            setData(strYear, strMonth);
        }

        /*--------------*/
        /* 3. txtMemo   */
        /*--------------*/

        // txtMemoのMouseEntter時イベントハンドラ
        private void txtMemo_MouseEnter(object sender, EventArgs e)
        {
            if (!flgTxtMemoFocused) {
                string strText = ((System.Windows.Forms.TextBox)sender).Text;
                string strName = ((System.Windows.Forms.TextBox)sender).Name;

                // 当該テキストボックスのネームから配列番号を取得
                int iNum = int.Parse(Comm.vbRight(strName, strName.Length - strName.IndexOf("o") - 1));
                this.txtMemo[iNum].BackColor = Color.White;
                this.txtMemo[iNum].BorderStyle = System.Windows.Forms.BorderStyle.None;

                if (txtMemo[iNum].PreferredSize.Width > txtMemo[iNum].Width * 2) {
                    //ToolTipが表示されるまでの時間
                    toolTipMsg.InitialDelay = 1200;
                    toolTipMsg.SetToolTip(txtMemo[iNum], strText);
                }
            }
        }
        // txtMemoのMouseLeave時イベントハンドラ
        private void txtMemo_MouseLeave(object sender, EventArgs e)
        {
            if (!flgTxtMemoFocused) {
                string strText = ((System.Windows.Forms.TextBox)sender).Text;
                string strName = ((System.Windows.Forms.TextBox)sender).Name;

                // 当該テキストボックスのネームから配列番号を取得
                int iNum = int.Parse(Comm.vbRight(strName, strName.Length - strName.IndexOf("o") - 1));
                this.txtMemo[iNum].BackColor = SystemColors.Control;
                this.txtMemo[iNum].BorderStyle = System.Windows.Forms.BorderStyle.None;
            }
        }

        private void txtMemo_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            string strText = ((System.Windows.Forms.TextBox)sender).Text;
            string strName = ((System.Windows.Forms.TextBox)sender).Name;

            // txtMemoからOKボタンにフォーカスを移し、txtMemoLeaveイベントを発生させる
            // Enter, Tab 押下時の空文字列の場合の処理は、txtMemo_Leaveで行う
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab || e.KeyCode == Keys.Escape) {
                // 当該テキストボックスのネームから配列番号を取得
                int iNum = int.Parse(Comm.vbRight(strName, strName.Length - strName.IndexOf("o") - 1));
                this.txtMemo[iNum].BackColor = SystemColors.Control;
                this.txtMemo[iNum].BorderStyle = System.Windows.Forms.BorderStyle.None;
                // Esc 押下時の処理
                if (e.KeyCode == Keys.Escape) {
                    // 書き込まれた文字列は空にして、後処理をtxtMemoLeaveに任せる
                    this.txtMemo[iNum].Text = "";
                }
                flgTxtMemoFocused = false;
                btOK.Select();
            }
        }

        // txtMemoのEnter時処理
        private void txtMemo_Enter(object sender, EventArgs e)
        {
            string strText = ((System.Windows.Forms.TextBox)sender).Text;
            string strName = ((System.Windows.Forms.TextBox)sender).Name;
            int iNum = int.Parse(Comm.vbRight(strName, strName.Length - strName.IndexOf("o") - 1));
            flgTxtMemoFocused = true;
            this.txtMemo[iNum].BackColor = Color.White;
        }
            // txtMemoのLeave時イベントハンドラ
        private void txtMemo_Leave(object sender, EventArgs e)
        {
            string strText = ((System.Windows.Forms.TextBox)sender).Text;
            string strName = ((System.Windows.Forms.TextBox)sender).Name;

            // 当該テキストボックスのネームから配列番号を取得
            int iNum = int.Parse(Comm.vbRight(strName, strName.Length - strName.IndexOf("o") - 1));
            // 配列番号取得 -> UnixTime判明 -> デートタイムを取得(特に当該テキストボックスの位置が何日なのかを知りたい)
            DateTime dt = m_uTimeIO.FromUnixTime(HCalc.lArrTargetDay_TimeStamp[iNum]);
            string strYear = dt.Year.ToString();
            string strMonth = dt.Month.ToString();
            string strDay = dt.Day.ToString();
            string strData = strYear + "," + strMonth + "," + strDay + "," + strText;

            List<string> list = new List<string>();          // 一時的なListを作成
            // textMemo.txtを開いて、各行をlistに格納
            list = m_fileIO.ReadFileList(m_dSet.fTextMemo, m_dSet.utf8);
            m_dSet.numTextMemo = list.Count();

            // ファイルにデータを追加する
            if (strText != "" && m_dSet.strArrTargetTextMemoID[iNum] == "")
            {
                m_fileIO.WriteFile(m_dSet.fTextMemo, strData, m_dSet.utf8);
                m_dSet.strArrTargetTextMemoID[iNum] = strText;  // 20221212 年・月を変更せず、同一画面で追加、変更、削除を行ったときtxtMemo.txtに反映されるための修正
            }

            // ファイルから1行データを削除する
            if (strText == "" && m_dSet.strArrTargetTextMemoID[iNum] != "")
            {
                for (int i = 0; i < m_dSet.numTextMemo; i++) {
                    string[] value;
                    //int num = list[i].Split(',').Count();   // ","で区切られた行内の項目数
                    value = list[i].Split(',');
                    if (value[0] == strYear &&
                        value[1] == strMonth &&
                        value[2] == strDay &&
                        value[3] == m_dSet.strArrTargetTextMemoID[iNum]) {
                        list.RemoveAt(i);
                        break;
                    }
                }
                m_fileIO.WriteFileList(m_dSet.fTextMemo, ref list, m_dSet.utf8);
                m_dSet.strArrTargetTextMemoID[iNum] = "";       // 20221212 年・月を変更せず、同一画面で追加、変更、削除を行ったときtxtMemo.txtに反映されるための修正
            }

            // ファイルのデータを変更する
            if (strText != "" && m_dSet.strArrTargetTextMemoID[iNum] != "")
            {
                // 既存データの削除
                for (int i = 0; i < m_dSet.numTextMemo; i++) {
                    string[] value;
                    //int num = list[i].Split(',').Count();   // ","で区切られた行内の項目数
                    value = list[i].Split(',');
                    if (value[0] == strYear &&
                        value[1] == strMonth &&
                        value[2] == strDay &&
                        value[3] == m_dSet.strArrTargetTextMemoID[iNum]) {
                        list.RemoveAt(i);
                        break;
                    }
                }
                m_fileIO.WriteFileList(m_dSet.fTextMemo, ref list, m_dSet.utf8);
                // 変更データ追加
                m_fileIO.WriteFile(m_dSet.fTextMemo, strData, m_dSet.utf8);
                m_dSet.strArrTargetTextMemoID[iNum] = strText;  // 20221212 年・月を変更せず、同一画面で追加、変更、削除を行ったときtxtMemo.txtに反映されるための修正
            }
            list.Clear();                                   // listのクリア
            flgTxtMemoFocused = false;

            // txtMemoEnterで入力可能な状態で、何も書き込まずにページ遷移(指定年・月変更)した場合は、
            // txtMemoの背景色をデフォルトに戻す
            this.txtMemo[iNum].BackColor = SystemColors.Control;
            // Refreshメソッドがうまく機能しないので、強制的にボックス内を再描画させ、
            // メモの先頭文字列から表示されるように工夫
            this.txtMemo[iNum].Text = "";
            this.txtMemo[iNum].Text = strText;
        }

        /*--------------*/
        /* 4. btReset   */
        /*--------------*/

        private void btReset_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void reset()
        {
            DateTime dt = DateTime.Now;
            int iYear = dt.Year;
            string strYear = iYear.ToString();
            int iMonth = dt.Month;
            string strMonth = iMonth.ToString();

            setData(strYear, strMonth);
        }

        /*-----------------*/
        /* 5. subForm Call */
        /*-----------------*/

        private void lbSubForm1_Click(object sender, EventArgs e)
        {
            string strYear = this.txtYear.Text;
            string strMonth = this.txtMonth.Text;
            MemoEditFormY mef = new MemoEditFormY();

            // MemoEditFormのプロパティに値をセット
            mef.strYear = strYear;
            mef.strMonth = strMonth;
            mef.strDay = DateTime.Now.Day.ToString();
            mef.iPriDispWidth = iPriW;
            mef.iPriDispHeight = iPriH;
            mef.iPCalenFormWidth = this.Width;
            mef.iPCalenFormHeight = this.Height;                    // 20221208 現在未使用
            mef.iPCalenFormPosX = Comm.iPCalenPosX;
            mef.iPCalenFormPosY = (iPriH - this.Size.Height) / 2;   // 20221208 現在未使用

            mef.ShowDialog();
            mef.Close();

            setData(strYear, strMonth);
        }

        private void lbVerInfo_Click(object sender, EventArgs e)
        {
            InfoForm inf = new InfoForm();
            inf.iPriDispWidth = iPriW;
            inf.iPriDispHeight = iPriH;
            inf.iPCalenFormWidth = this.Width;
            inf.iPCalenFormHeight = this.Height;                    // 20221208 現在未使用
            inf.iPCalenFormPosX = Comm.iPCalenPosX;
            inf.iPCalenFormPosY = (iPriH - this.Size.Height) / 2;   // 20221208 現在未使用

            inf.ShowDialog();
            inf.Close();
        }

        private void btInfo_Click(object sender, EventArgs e)
        {
        }

        /***************************/
        /* システムメニュー変更処理*/
        /***************************/
        /*---------------------------------------------------------------------------------*/
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_SYSCOMMAND) {
                uint menuid = (uint)(m.WParam.ToInt32() & 0xffff);

                switch (menuid) {
                    case MENU_ID_01:
                        //MessageBox.Show("印刷が選択されました。");
                        m_pout.PrintForm(this);
                        break;
                    default:
                        break;
                }
            }
        }
        /*---------------------------------------------------------------------------------*/
    }
}
