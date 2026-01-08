
//* Copyright (c) 2026 Kazuo Kawamura
//*
//* 本ソースコードは MIT License に基づき配布されています。
//*
//* 詳細については LICENSE ファイルを参照してください。


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCalen
{
    /* ファイルから読み込んだデータの整形処理 */
    class DSet
    {
        // class FileIOの初期化
        FileIO m_fileIO = new FileIO();
        // class UTimeIOの初期化
        UTimeIO m_uTimeIO = new UTimeIO();

        // [data]フォルダーの参照設定(パッケージ版もデバッグ時もPCalen直下の[data]フォルダーを参照する設定)
        public static string GetDataPath()
        {
            // ① パッケージ版(exe と [data]フォルダーが同階層に位置する)
            // PCalen - PCalen.exe
            //        - [data]
            string exeData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            if (Directory.Exists(exeData))
                return exeData;

            // ② デバッグ時(exe の 1つ上の階層に[data]フォルダーが位置する)
            // PCalen - [bin] - [debug  ] - PCalen.exe
            //        - [bin] - [release] - PCalen.exe
            //        - [data]
            string devData = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..", @"..","data")
            );

            if (Directory.Exists(devData))
                return devData;

            // ③ どちらにも無ければエラー
            throw new DirectoryNotFoundException("data フォルダが見つかりません。");
        }

        public string fMemoY = Path.Combine(GetDataPath(), "memoY.ini");
        public string fTextMemo = Path.Combine(GetDataPath(), "textMemo.txt");
        public string fTextHoliday = Path.Combine(GetDataPath(), "holiday", "textHoliday");


        // エンコーディングの指定
        public Encoding utf8 = Encoding.GetEncoding("UTF-8");
        public Encoding sjis = Encoding.GetEncoding("Shift_JIS");

        /*-------*/
        /* memoY */
        /*-------*/
        // ファイルデータ数
        public int numMemoY;
        // ファイルデータ格納配列
        public string[] strMemoYValue;
        // タイムスタンプ格納配列
        public long[] lArrMemoY_TimeStamp;
        // 表示月のデータ格納配列
        public string[] strArrTargetMonthMemoYID = new string[Comm.iSumTargetDay];

        /*----------*/
        /* textMemo */
        /*----------*/
        // ファイルデータ数
        public int numTextMemo;
        // ファイルデータ格納配列
        public string[] strTextMemoValue;
        // タイムスタンプ格納配列
        public long[] lArrTextMemo_TimeStamp;
        // 表示月のデータ格納配列
        public string[] strArrTargetTextMemoID = new string[Comm.iSumTargetDay];

        /*-------------*/
        /* textHoliday */
        /*-------------*/
        // セクション番号格納配列 1: この年だけの1回限りの祝日、2: 毎年の祝日だが、この年だけイレギュラー
        public int[] iSectionNum;
        // 祝日番号格納配列
        public int[] iHolidayIndex;
        // ファイルデータ数
        public int numTextHoliday;
        // ファイルデータ格納配列
        public string[] strTextHolidayValue;
        // タイムスタンプ格納配列
        public long[] lArrTextHoliday_TimeStamp;

        public void fileReadMemoY(string strYear, string strMonth)
        {
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);

            List<string> list = new List<string>();          // 一時的なListを作成
            // ファイルmemoYを開いて、各行をlistに格納
            list = m_fileIO.ReadFileList(fMemoY, utf8);
            numMemoY = list.Count();
            lArrMemoY_TimeStamp = new long[numMemoY];
            strMemoYValue = new string[numMemoY];
            for (int i = 0; i < numMemoY; i++) {
                string[] value;
                //int num = list[i].Split(',').Count();   // ","で区切られた行内の項目数
                value = list[i].Split(',');
                int iFrom = Int32.Parse(value[3]);
                int iTo;
                if (value[4] != "") {
                    iTo = Int32.Parse(value[4]);
                }
                else {
                    iTo = Comm.iMaxYear;
                }
                int iMon = Int32.Parse(value[1]);
                int iDay = Int32.Parse(value[2]);
                if (iYear >= iFrom && iYear <= iTo) {
                    lArrMemoY_TimeStamp[i] = m_uTimeIO.GetUnixTime(iYear, iMon, iDay, 0, 0, 0);
                    // 経過回数表示あり
                    if (Int32.Parse(value[0]) == 1) {
                        strMemoYValue[i] = (iYear - iFrom).ToString() + "'s " + value[5];   // 現在、初回を0でカウント
                    }
                    // 経過回数表示なし
                    else {
                        strMemoYValue[i] = value[5];
                    }
                }
            }
            list.Clear();                                   // listのクリア
        }

        public void fileReadTextMemo(string strYear, string strMonth)
        {
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);

            List<string> list = new List<string>();          // 一時的なListを作成
            // ファイルtestMemoを開いて、各行をlistに格納
            list = m_fileIO.ReadFileList(fTextMemo, utf8);
            numTextMemo = list.Count();
            lArrTextMemo_TimeStamp = new long[numTextMemo];
            strTextMemoValue = new string[numTextMemo];
            for (int i = 0; i < numTextMemo; i++)
            {
                string[] value;
                //int num = list[i].Split(',').Count();   // ","で区切られた行内の項目数
                value = list[i].Split(',');
                int iY = Int32.Parse(value[0]);
                int iM = Int32.Parse(value[1]);
                int iD = Int32.Parse(value[2]);
                if (iY == iYear && (iM >= iMonth - 1 && iM <= iMonth + 1))
                {
                    lArrTextMemo_TimeStamp[i] = m_uTimeIO.GetUnixTime(iY, iM, iD, 0, 0, 0);
                    strTextMemoValue[i] = value[3];
                }
            }
            list.Clear();                                   // listのクリア
        }

        public void fileReadHoliday(string strYear, string strMonth)
        {
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);

            List<string> list = new List<string>();          // 一時的なListを作成
            // ファイルtestHolidayを開いて、各行をlistに格納
            list = m_fileIO.ReadFileList2(fTextHoliday, utf8);
            numTextHoliday = list.Count();
            iSectionNum = new int[numTextHoliday];
            iHolidayIndex = new int[numTextHoliday];
            lArrTextHoliday_TimeStamp = new long[numTextHoliday];
            strTextHolidayValue = new string[numTextHoliday];
            for (int i = 0; i < numTextHoliday; i++)
            {
                string[] value;
                //int num = list[i].Split(',').Count();   // ","で区切られた行内の項目数
                value = list[i].Split(',');
                int iY = Int32.Parse(value[3]);
                int iM = Int32.Parse(value[4]);
                int iD = Int32.Parse(value[5]);
                if (iY == iYear && (iM >= iMonth - 1 && iM <= iMonth + 1))
                {
                    iSectionNum[i] = Int32.Parse(value[0]);
                    iHolidayIndex[i] = Int32.Parse(value[1]);
                    lArrTextHoliday_TimeStamp[i] = m_uTimeIO.GetUnixTime(iY, iM, iD, 0, 0, 0);
                    strTextHolidayValue[i] = value[2];
                }
            }
            list.Clear();                                   // listのクリア
        }

    }
}
