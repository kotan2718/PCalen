
//* Copyright (c) 2026 Kazuo Kawamura
//*
//* 本ソースコードは MIT License に基づき配布されています。
//*
//* 詳細については LICENSE ファイルを参照してください。


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PCalen
{
    public partial class MemoEditFormY : Form
    {
        // class FileIOの初期化
        FileIO m_fileIO = new FileIO();
        // class Memoの初期化
        DSet m_dSet = new DSet();

        public string strYear { get; set; }
        public string strMonth { get; set; }
        public string strDay { get; set; }
        public int iPriDispWidth { get; set; }       // Primary Display width
        public int iPriDispHeight { get; set; }      // Primary Display height
        public int iPCalenFormWidth { get; set; }    // PCalen width
        public int iPCalenFormHeight { get; set; }   // PCalen height           // 20221208 現在未使用
        public int iPCalenFormPosX { get; set; }     // PCalen position x
        public int iPCalenFormPosY { get; set; }     // PCalen position y       // 20221208 現在未使用

        // ComboBoxで選択された項目
        private string m_strCbList = "";

        // CheckBox初期化
        // 表示回数指定
        private bool m_bChbKeika = true;

        // メモ リスト
        private string[] m_aryMemoList;

        // ComboBoxで選択された項目のインデックス
        private int m_cbIndex;

        // PCalenとのマージン
        private static int iFormMrgnX = -20;

        public MemoEditFormY()
        {
            InitializeComponent();
        }

        private void MemoEditForm_Load(object sender, EventArgs e)
        {
            //// 現在フォームが存在しているディスプレイを取得
            //System.Windows.Forms.Screen s =
            //    System.Windows.Forms.Screen.FromControl(this);
            //// ディスプレイの高さと幅を取得
            //int iCurrentDispHeight = s.Bounds.Height;
            //int iCurrentDispWidth = s.Bounds.Width;

            // 子フォーム(MemoEditFormY)の幅と高さ
            //this.Size = new Size(this.Width, this.Height);

            // 親フォーム(PCalen)と子フォームの表示幅が表示ディスプレイの幅を超えるときは、マージンを調整する
//            iPriDispWidth = 1200; // for test
            int w = iPCalenFormPosX + iPCalenFormWidth + this.Width;
            if (w > iPriDispWidth) {
                iFormMrgnX = iPriDispWidth - w;
            }
//            MessageBox.Show(iFormMrgnX.ToString());   // for test
            this.Location = new Point(iPCalenFormPosX + iPCalenFormWidth + iFormMrgnX,
                                      (iPriDispHeight - this.Size.Height) / 2);

            // 初期化
            gbMode.Enabled = true;
            rbModeAdd.Checked = true;

            setState(1);
            btUpdate.Visible = false;
            btCansel.Visible = false;
            btClose.Visible = true;

            // メモリスト
            fileRead();

        }

        private void fileRead()
        {
            List<string> list = new List<string>();          // 一時的なListを作成
            // memoY.txtを開いて、各行をlistに格納
            list = m_fileIO.ReadFileList(m_dSet.fMemoY, m_dSet.utf8);
            int numList = list.Count;

            // m_aryMemoList初期化
            m_aryMemoList = new string[numList];
            m_aryMemoList = list.ToArray();
            getList(ref m_aryMemoList);

            list.Clear();                                   // listのクリア
        }

        public void getList(ref string[] strMemoList)
        {
            cbList.Items.Clear();

            for (int i = 0; i < strMemoList.Count(); i++) {
//                cbList.Items.Add(i.ToString() + " : " + strMemoList.ElementAt(i));
                cbList.Items.Add(strMemoList.ElementAt(i));
            }

            cbList.Refresh();
        }

        private void fListAdd(int n)
        {
            string[] value = new string[Comm.iMomoY];

            // item 0: 経過回数表示有無
            if (chbKeika.Checked) {
                value[0] = "1";
            }
            else {
                value[0] = "0";
            }

            // item 1: 指定月
            value[1] = nudSetMonth.Value.ToString();

            // item 2: 指定日
            value[2] = nudSetDay.Value.ToString();

            // item 3: 開始年
            value[3] = nudStartYear.Value.ToString();

            // item 4: 終了年
            if (chbEndYear.Checked) {
                value[4] = nudEndYear.Value.ToString();
            }
            else {
                value[4] = "";
            }
            // item 5: メモ本体
            value[5] = tbMemo.Text;

            string str = "";
            for (int i = 0; i < value.Count(); i++) {
                str += value[i] + ",";
            }
            str = Comm.vbLeft(str, str.Length - 1);

            List<string> list = new List<string>();
            Array.Resize(ref m_aryMemoList, cbList.Items.Count + 1);
            m_aryMemoList[cbList.Items.Count] = str;
            list.AddRange(m_aryMemoList);
            m_fileIO.WriteFileList(m_dSet.fMemoY, ref list, m_dSet.utf8);
            list.Clear();
        }

        private void fListEdit(int n)
        {
            string[] value = new string[Comm.iMomoY];

            // item 0: 経過回数表示有無
            if (chbKeika.Checked) {
                value[0] = "1";
            }
            else {
                value[0] = "0";
            }

            // item 1: 指定月
            value[1] = nudSetMonth.Value.ToString();

            // item 2: 指定日
            value[2] = nudSetDay.Value.ToString();

            // item 3: 開始年
            value[3] = nudStartYear.Value.ToString();

            // item 4: 終了年
            if (chbEndYear.Checked) {
                value[4] = nudEndYear.Value.ToString();
            }
            else {
                value[4] = "";
            }
            // item 5: メモ本体
            value[5] = tbMemo.Text;

            string str = "";
            for (int i = 0; i < value.Count(); i++) {
                str += value[i] + ",";
            }
            str = Comm.vbLeft(str, str.Length - 1);

            m_aryMemoList[n] = str;
            List<string> list = new List<string>();          // 一時的なListを作成
            list.AddRange(m_aryMemoList);
            m_fileIO.WriteFileList(m_dSet.fMemoY, ref list, m_dSet.utf8);
            list.Clear();                                   // listのクリア
        }

        private void fListDel(int n)
        {
            List<string> list = new List<string>();          // 一時的なListを作成
            list.AddRange(m_aryMemoList);
            list.RemoveAt(n);
            m_fileIO.WriteFileList(m_dSet.fMemoY, ref list, m_dSet.utf8);
            Array.Resize(ref m_aryMemoList, list.Count);
            m_aryMemoList = list.ToArray();
            list.Clear();                                   // listのクリア
        }

        private void cbList_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_cbIndex = cbList.SelectedIndex;

            if (rbModeDel.Checked) {
                btUpdate.Visible = true;
                btCansel.Visible = true;
            }

            if (rbModeAdd.Checked || rbModeEdit.Checked) {
                setState(2);

                // ComboBox cbListで選択された項目の値を格納
                m_strCbList = cbList.Text;
                string[] value;
                //int num = list[i].Split(',').Count();   // ","で区切られた行内の項目数
                value = m_strCbList.Split(',');

                // item 0: 経過回数表示有無
                // item 1: 指定月
                // item 2: 指定日
                // item 3: 開始年(指定がなければ、メモが追加されたときの年)
                // item 4: 終了年(指定がなければ、iMaxYear)
                // item 5: メモ本体

                // item 0: 経過回数表示有無
                if (Int32.Parse(value[0]) == 1) {
                    chbKeika.Checked = true;
                }
                else {
                    chbKeika.Checked = false;
                }

                // item 1: 指定月
                nudSetMonth.Value = Int32.Parse(value[1]);

                // item 2: 指定日
                nudSetDay.Value = Int32.Parse(value[2]);

                // item 3: 開始年
                nudStartYear.Value = Int32.Parse(value[3]);

                // item 4: 終了年(指定がなければ、何もしない)
                if (value[4] == "") {
                    chbEndYear.Checked = false;
                    nudEndYear.Visible = false;
                }
                else {
                    chbEndYear.Checked = true;
                    nudEndYear.Value = Int32.Parse(value[4]);
                    nudEndYear.Visible = true;
                }
                // item 5: メモ本体
                tbMemo.Text = value[5];

                btUpdate.Visible = true;
                btCansel.Visible = true;
            }
        }

        private void setState(int n)
        {
            switch (n) {
                case 1:
                    // add mode
                    chbKeika.Visible = true;
                    chbKeika.Enabled = true;
                    chbKeika.Checked = m_bChbKeika;

                    lbSetMonth.Visible = true;
                    nudSetMonth.Visible = true;
                    nudSetMonth.Enabled = true;
                    nudSetMonth.Value = Int32.Parse(strMonth);

                    lbSetDay.Visible = true;
                    nudSetDay.Visible = true;
                    nudSetDay.Enabled = true;
                    nudSetDay.Value = Int32.Parse(strDay);

                    lbStartYear.Visible = true;
                    nudStartYear.Visible = true;
                    nudStartYear.Enabled = true;
                    nudStartYear.Value = Int32.Parse(strYear);

                    nudEndYear.Visible = false;
                    chbEndYear.Enabled = true;

                    tbMemo.Enabled = true;
                    tbMemo.Text = "";
                    break;
                case 2:
                    // add, edit mode
                    chbKeika.Enabled = true;
                    lbSetMonth.Enabled = true;
                    nudSetMonth.Visible = true;
                    lbSetDay.Enabled = true;
                    nudSetDay.Visible = true;
                    lbStartYear.Enabled = true;
                    nudStartYear.Visible = true;
                    lbEndYear.Enabled = true;
                    chbEndYear.Visible = true;
                    chbEndYear.Checked = false;
                    lbMemo.Enabled = true;
                    tbMemo.Visible = true;
                    break;
                case 3:
                    // edit, del mode
                    chbKeika.Checked = false;
                    chbKeika.Enabled = false;
                    lbSetMonth.Enabled = false;
                    nudSetMonth.Visible = false;
                    lbSetDay.Enabled = false;
                    nudSetDay.Visible = false;
                    lbStartYear.Enabled = false;
                    nudStartYear.Visible = false;
                    lbEndYear.Enabled = false;
                    chbEndYear.Visible = false;
                    nudEndYear.Visible = false;
                    lbMemo.Enabled = false;
                    tbMemo.Visible = false;
                    break;
                default:
                    break;
            }

        }

        private void rbModeAdd_CheckedChanged(object sender, EventArgs e)
        {
            setState(2);
            setState(1);
            cbList.Refresh();

        }

        private void rbModeEdit_CheckedChanged(object sender, EventArgs e)
        {
            setState(3);

            btUpdate.Visible = false;
            btCansel.Visible = false;
            btClose.Visible = true;
        }

        private void rbModeDel_CheckedChanged(object sender, EventArgs e)
        {
            setState(3);

            btUpdate.Visible = false;
            btCansel.Visible = false;
            btClose.Visible = true;
        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            if (rbModeAdd.Checked) {
                bool flgDaburi = false;
                int monthSitei = (int)nudSetMonth.Value;
                int daySitei = (int)nudSetDay.Value;
                // リストに同一月日がないか調べ、一致した場合は処理から抜ける
                // メモリスト
                fileRead();
                foreach (string str in m_aryMemoList) {
                    string[] value;
                    value = str.Split(',');
                    // item 1: 指定月, item 2: 指定日
                    if (monthSitei == Int32.Parse(value[1]) && daySitei == Int32.Parse(value[2])) {
                        flgDaburi = true;
                        break;
                        //none (指定月と指定日が一致する場合は[変更]モードで処理させる <- 仕様)
                    }
                }

                if (!flgDaburi) {
                        fListAdd(cbList.Items.Count + 1);
                }

                setState(1);
            }
            if (rbModeEdit.Checked) {
                // コンボボックスのウインドウに表示されているアイテムの番号を引数とする
                fListEdit(m_cbIndex);
            }
            if (rbModeDel.Checked) {
                // コンボボックスのウインドウに表示されているアイテムの番号を引数とする
                fListDel(m_cbIndex);
            }
            btUpdate.Visible = false;
            btCansel.Visible = false;
            btClose.Visible = true;
            // メモリスト
            fileRead();
            cbList.Text = "";
            btClose.Select();
        }

        private void btCansel_Click(object sender, EventArgs e)
        {
            setState(3);
            if (rbModeAdd.Checked) {
                setState(1);
                setState(2);
            }
            btUpdate.Visible = false;
            btCansel.Visible = false;
            btClose.Visible  = true;

            // メモリスト
            fileRead();
            cbList.Text = "";
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chbEndYear_CheckedChanged(object sender, EventArgs e)
        {
            if (chbEndYear.Checked) {
                nudEndYear.Visible = true;
                nudEndYear.Value = Int32.Parse(strYear);
            }
            else {
                //nudEndYear.Value = Comm.iMaxYear; // 20221212 コメント化 チェックを外したときのエラー解消のため
                nudEndYear.Visible = false;
            }
        }

        private void tbMemo_Leave(object sender, EventArgs e)
        {
            btUpdate.Visible = true;
            btCansel.Visible = true;
            btClose.Visible = true;
        }

        private void tbMemo_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                btEnter.Select();
            }
        }

    }
}
