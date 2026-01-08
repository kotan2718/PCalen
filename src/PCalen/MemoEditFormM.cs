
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
    public partial class MemoEditFormM : Form
    {
        // class FileIOの初期化
        FileIO m_fileIO = new FileIO();
        // class Memoの初期化
        Memo m_mem = new Memo();
        // class UTimeIOの初期化
        UTimeIO m_uTimeIO = new UTimeIO();

        public string strYear { get; set; }
        public string strMonth { get; set; }
        public string strDay { get; set; }

        // ComboBoxで選択された項目
        private string m_strCbList = "";

        // CheckBox初期化
        // 表示回数指定
        private bool m_bChbKeika = true;

        // メモ リスト
        private string[] m_aryMemoList;

        // ComboBoxで選択された項目のインデックス
        private int m_cbIndex;

        public MemoEditFormM()
        {
            InitializeComponent();
        }

        private void MemoEditForm_Load(object sender, EventArgs e)
        {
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
            // memoM.txtを開いて、各行をlistに格納
            list = m_fileIO.ReadFileList(m_mem.fMemoM, m_mem.utf8);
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
            string[] value = new string[Comm.iMomoM];

            // item 0: 経過回数表示有無
            if (chbKeika.Checked) {
                value[0] = "1";
            }
            else {
                value[0] = "0";
            }

            // item 1: 開始月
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

            // item 5: 終了月
            if (chbEndMonth.Checked) {
                value[5] = nudEndMonth.Value.ToString();
            }
            else {
                value[5] = "";
            }

            // item 6: メモ本体
            value[6] = tbMemo.Text;

            string str = "";
            for (int i = 0; i < value.Count(); i++) {
                str += value[i] + ",";
            }
            str = Comm.vbLeft(str, str.Length - 1);

            List<string> list = new List<string>();
            Array.Resize(ref m_aryMemoList, cbList.Items.Count + 1);
            m_aryMemoList[cbList.Items.Count] = str;
            list.AddRange(m_aryMemoList);
            m_fileIO.WriteFileList(m_mem.fMemoM, ref list, m_mem.utf8);
            list.Clear();
        }

        private void fListEdit(int n)
        {
            string[] value = new string[Comm.iMomoM];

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

            // item 5: 終了月
            if (chbEndMonth.Checked) {
                value[5] = nudEndMonth.Value.ToString();
            }
            else {
                value[5] = "";
            }

            // item 6: メモ本体
            value[6] = tbMemo.Text;


            string str = "";
            for (int i = 0; i < value.Count(); i++) {
                str += value[i] + ",";
            }
            str = Comm.vbLeft(str, str.Length - 1);

            m_aryMemoList[n] = str;
            List<string> list = new List<string>();          // 一時的なListを作成
            list.AddRange(m_aryMemoList);
            m_fileIO.WriteFileList(m_mem.fMemoM, ref list, m_mem.utf8);
            list.Clear();                                   // listのクリア
        }

        private void fListDel(int n)
        {
            List<string> list = new List<string>();          // 一時的なListを作成
            list.AddRange(m_aryMemoList);
            list.RemoveAt(n);
            m_fileIO.WriteFileList(m_mem.fMemoM, ref list, m_mem.utf8);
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
                // item 1: 開始月
                // item 2: 指定日
                // item 3: 開始年(指定がなければ、メモが追加されたときの年)
                // item 4: 終了年(指定がなければ、iMaxYear)
                // item 5: 終了月(指定がなければ、12月r)
                // item 6: メモ本体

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

                // item 4: 終了年(指定がなければ、iMaxYear)
                if (value[4] == "") {
                    chbEndYear.Checked = false;
                    nudEndYear.Visible = false;
                }
                else {
                    chbEndYear.Checked = true;
                    nudEndYear.Value = Int32.Parse(value[4]);
                    nudEndYear.Visible = true;
                }

                // item 5: 終了月(指定がなければ、iMaxYear)
                if (value[5] == "") {
                    chbEndMonth.Checked = false;
                    nudEndMonth.Visible = false;
                }
                else {
                    chbEndMonth.Checked = true;
                    nudEndMonth.Value = Int32.Parse(value[5]);
                    nudEndMonth.Visible = true;
                }

                // item 6: メモ本体
                tbMemo.Text = value[6];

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
                    lbSetMonth.Enabled = true;
                    nudSetMonth.Visible = true;
                    nudSetMonth.Enabled = true;
                    nudSetMonth.Value = Int32.Parse(strMonth);

                    lbSetDay.Visible = true;
                    lbSetDay.Enabled = true;
                    nudSetDay.Visible = true;
                    nudSetDay.Enabled = true;
                    nudSetDay.Value = Int32.Parse(strDay);

                    lbStartYear.Visible = true;
                    nudStartYear.Visible = true;
                    nudStartYear.Enabled = true;
                    nudStartYear.Value = Int32.Parse(strYear);

                    nudEndYear.Visible = false;
                    chbEndYear.Enabled = true;

                    nudEndMonth.Visible = false;
                    chbEndMonth.Enabled = true;

                    lbMemo.Enabled = true;
                    tbMemo.Enabled = true;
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
                int yearStartSitei = (int)nudStartYear.Value;
                int yearEndSitei = (int)nudEndYear.Value;
                int monthStartSitei = (int)nudSetMonth.Value;
                int monthEndSitei = (int)nudEndMonth.Value;
                int daySitei = (int)nudSetDay.Value;

                List<string> list = new List<string>();          // 一時的なListを作成
                list.AddRange(m_aryMemoList);
                string[] value;
                // 指定日が既に登録されている <- まずはこれを調べる
                bool flgTouroku = false;
                for (int i = 0; i < 31; i++) {
                    if (flgTouroku) {
                        break;
                    }
                    for (int j = 0; j < list.Count; j++) {
                        value = list[j].Split(',');
                        if (Int32.Parse(value[2]) == daySitei) {
                            flgTouroku = true;
                            break;
                        }
                    }
                }
                if (flgTouroku) {
                    // 指定日が既に登録されている
                    // 開始年・開始月がバッティングしていないか調べる
                    // 既存の終了年・終了月Maxより未来なら追加できる
                    // 終了年・終了月がバッティングしていないか調べる
                    // 既存の開始年・開始月Minより過去なら追加できる
                    long lMax = -9223372036854775808;
                    long lMin = 9223372036854775807;
                    long lTmpS;
                    long lTmpE;
                    for (int i = 0; i < list.Count; i++) {
                        value = list[i].Split(',');
                        lTmpS = m_uTimeIO.GetUnixTime(Int32.Parse(value[3]), Int32.Parse(value[1]), 1, 0, 0, 0);
                        lTmpE = m_uTimeIO.GetUnixTime(Int32.Parse(value[4]), Int32.Parse(value[5]) + 1, 1, 0, 0, 0);
                        if (lTmpE > lMax) {
                            lMax = lTmpE;
                        }
                         if (lTmpS < lMin) {
                            lMin = lTmpS;
                        }
                    }
                    long lSiteiDayS = m_uTimeIO.GetUnixTime(yearStartSitei, monthStartSitei, daySitei, 0, 0, 0);
                    long lSiteiDayE = m_uTimeIO.GetUnixTime(yearEndSitei, monthEndSitei, daySitei, 0, 0, 0);
                    if (lSiteiDayS < lMin) {
                        //ToDo: 追加処理
                        fListAdd(cbList.Items.Count + 1);
                    }
                    if (lSiteiDayE > lMax) {
                        //ToDo: 追加処理
                        fListAdd(cbList.Items.Count + 1);
                    }
                }
                else {
                    //ToDo: 追加処理
                    fListAdd(cbList.Items.Count + 1);
                }
                btUpdate.Visible = false;
                btCansel.Visible = false;
                btClose.Visible = true;

                // メモリスト
                fileRead();
                cbList.Text = "";
                list.Clear();                                   // listのクリア
            }

            if (rbModeEdit.Checked) {
                fListEdit(m_cbIndex);

                btUpdate.Visible = false;
                btCansel.Visible = false;
                btClose.Visible = true;

                // メモリスト
                fileRead();
                cbList.Text = "";
            }
            if (rbModeDel.Checked) {
                fListDel(m_cbIndex);

                btUpdate.Visible = false;
                btCansel.Visible = false;
                btClose.Visible = true;

                // メモリスト
                fileRead();
                cbList.Text = "";
            }
        }

        private void btCansel_Click(object sender, EventArgs e)
        {
            if (rbModeDel.Checked) {
                btUpdate.Visible = false;
                btCansel.Visible = false;
                btClose.Visible = true;

                // メモリスト
                fileRead();
                cbList.Text = "";

            }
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
                nudEndYear.Value = Comm.iMaxYear;
                nudEndYear.Visible = false;
            }
        }

    }
}
