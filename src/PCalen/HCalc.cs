
//* Copyright (c) 2026 Kazuo Kawamura
//*
//* 本ソースコードは MIT License に基づき配布されています。
//*
//* 詳細については LICENSE ファイルを参照してください。


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCalen
{
    // 祝日計算クラス
    class HCalc
    {
        // class UTimeIOの初期化
        UTimeIO m_uTimeIO = new UTimeIO();

        // read-write instance property

        /*-------*/
        /* memoY */
        /*-------*/
        // ファイルデータ数
        public int numY { get; set; }
        // ファイルデータ格納配列
        public string[] strYValue { get; set; }
        // タイムスタンプ格納配列
        public long[] lY_TimeStamp { get; set; }
        // 表示月のデータ格納配列
        public string[] strYID { get; set; }

        /*----------*/
        /* textMemo */
        /*----------*/
        // ファイルデータ数
        public int numText { get; set; }
        // ファイルデータ格納配列
        public string[] strTextValue { get; set; }
        // タイムスタンプ格納配列
        public long[] lText_TimeStamp { get; set; }
        // 表示月のデータ格納配列
        public string[] strTextID { get; set; }

        /*-------------*/
        /* textHoliday */
        /*-------------*/
        // セクション番号
        public int[] iSectionHoliday { get; set; }
        // 祝日番号格納配列
        public int[] iHolidayIndex { get; set; }
        // ファイルデータ数
        public int numHoliday { get; set; }
        // ファイルデータ格納配列
        public string[] strHolidayValue { get; set; }
        // タイムスタンプ格納配列
        public long[] lHoliday_TimeStamp { get; set; }

        // 指定月の処理
        //-------------
        // 一日(ついたち)を変数に格納
        int iFirst = 1;
        // 祝日の数( 国民の休日を含めると最大で17、)
        //var iHolidayNum = 17;
        static int iHolidayNum = 100;
        // 1日の秒数
        int daySec = 86400;

        // 指定年の祝日タイムスタンプ格納配列
        long[] lArrHolidayTimeStamp = new long[iHolidayNum];
        // 指定年の祝日名格納配列
        string[] strArrHolidayID = new string[iHolidayNum];
        // 指定月の祝日情報格納配列        0: 平日  1: 祝日  2: 振休
        int[] iArrTargetMonthHoliday = new int[Comm.iSumTargetDay];
        // 一日(ついたち)と末日のタイムスタンプを格納
        long lFirstDayTimeStamp, lLastDayTimeStamp;

        // 指定月のタイムスタンプ格納配列
        public static long[] lArrTargetDay_TimeStamp = new long[Comm.iSumTargetDay];

        // 祝日情報の祝日名格納配列
        public static string[] strArrTargetMonthHolidayID = new string[Comm.iSumTargetDay];

        // 一日(ついたち)と末日の曜日番号
        public static DayOfWeek iFirstDays, iLastDays;
        // 指定月の末日
        public static int iLastDay;

        // Happy Mondayの日付のタイムスタンプを求める関数
        // 引数
        // strY     : 指定年
        // strM     : 該当するハッピーマンデーが含まれる月
        // iSequence: 第何月曜か
        private long happyMon(int iY, int iM, int iSequence)
        {
            // 指定月の1日の曜日番号を求める
            long unixTime = m_uTimeIO.GetUnixTime(iY, iM, 1, 0, 0, 0);
            DateTime dt = m_uTimeIO.FromUnixTime(unixTime);
            DayOfWeek dow = dt.DayOfWeek; // 日曜=0～土曜=6
            // 第1週に月曜が含まれる（1日が日曜か月曜）場合は，dowに7を加えることで
            // 曜日番号と第2月曜の日付をリニアーに対応させることができる
            if ((int)dow <= 1) { dow += 7; }
            /*
                変更前               変更後
                1日の曜日  第2月曜   1日の曜日  第2月曜
                   0         9          2        14
                   1         8          3        13
                   2        14          4        12
                   3        13          5        11
                   4        12          6        10
                   5        11          7 (0)     9
                   6        10          8 (1)     8
            */
            int iHappyMonday = 7 * iSequence - (int)dow + 2;
            long lTStamp = m_uTimeIO.GetUnixTime(iY, iM, iHappyMonday, 0, 0, 0);

            return lTStamp;
        }

        //###################################################################################
        // 指定年の祝日定義 Happy Holiday
        //-------------------------------
        public void happyHoliday(string strYear, string strMonth)
        {
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);

            // データタイム
            DateTime dt;
            // 曜日番号
            DayOfWeek dow;
            // 春分、秋分の日
            int iHaru;
            int iAki;

            // [0] ** 元旦 **
            lArrHolidayTimeStamp[0] = m_uTimeIO.GetUnixTime(iYear, 1, 1, 0, 0, 0);
            strArrHolidayID[0] = "元旦";
            // 前年
            lArrHolidayTimeStamp[98] = m_uTimeIO.GetUnixTime(iYear - 1, 1, 1, 0, 0, 0);
            strArrHolidayID[98] = "元旦";
            // 翌年
            lArrHolidayTimeStamp[99] = m_uTimeIO.GetUnixTime(iYear + 1, 1, 1, 0, 0, 0);
            strArrHolidayID[99] = "元旦";
            // for debug
            // strHoliday = php_date( 'Y/m/d', lArrHolidayTimeStamp[0]);
            // alert( strHoliday);

            // [1] ** 成人の日 **
            if (iYear >= 2000) {
                // happy manday 第2月曜
                lArrHolidayTimeStamp[1] = happyMon(iYear, 1, 2);
            }
            else {
                lArrHolidayTimeStamp[1] = m_uTimeIO.GetUnixTime(iYear, 1, 15, 0, 0, 0);
            }
            strArrHolidayID[1] = "成人の日";

            // [2] ** 建国記念日 ** 1949～1966 は廃止されていた
            if (iYear >= 1967)
            {
                lArrHolidayTimeStamp[2] = m_uTimeIO.GetUnixTime(iYear, 2, 11, 0, 0, 0);
                strArrHolidayID[2] = "建国記念の日";
            }
            else if (iYear < 1949)
            {
                lArrHolidayTimeStamp[2] = m_uTimeIO.GetUnixTime(iYear, 2, 11, 0, 0, 0);
                strArrHolidayID[2] = "紀元節";
            }

            // [3] ** 春分の日 **
            /*
                United States Naval Observatory (USNO) "Earth's Seasons – Equinoxes, Solstices, Apsides" (1700-2100)
                https://aa.usno.navy.mil/data/Earth_Seasons?utm_source=chatgpt.com
                Time and Date AS の "Solstices & Equinoxes for UTC (1900–1949)"
                https://www.timeanddate.com/calendar/seasons.html?n=1440&year=1900&utm_source=chatgpt.com
                AstroPixels の "Solstices and Equinoxes: 2001 to 2100"
                https://www.astropixels.com/ephemeris/soleq2001.html?utm_source=chatgpt.com
                "Equinox & Solstice Finder" (1800-2200)
                https://wutools.com/time/equinox-solstice-finder?utm_source=chatgpt.com

                http://ja.wikipedia.org/wiki/%E6%98%A5%E5%88%86
                http://koyomi.vis.ne.jp/mainindex.htm                               //* broken link
                http://oshiete.goo.ne.jp/qa/1454974.html                            //* broken link
                http://www.newscotland1398.net/equinox/vern1788.html                //* broken link
                http://www.holoscenes.com/special/seasons.html                      //* broken link
                http://www.ffortune.net/calen/higan/day.htm                         //* broken link
                http://ja.wikipedia.org/wiki/%E5%A4%A9%E3%81%AE%E8%B5%A4%E9%81%93
            */
            // 1900年より1987年まで
            // int( 21.443843 + 0.242194 * (Year - 1900) - int( (Year - 1900) / 4))
            // 1988年以降
            // int( 20.7768171 + 0.242194 * (Year - 1988) - int( (Year - 1988) / 4))
            if (iYear < 1988) {
                /*
                    1988年より前は、1900年の春分点を基準にしてみる
                    1900年の春分点は、21日01:39:08(UT)なので、日本では21日10:39:08になる( http://www.holoscenes.com/special/seasons.html)
                    時以下の部分を日に換算すると 10:39:08 -> (10 * 60 *60 + 39 * 60 + 8) / (24 * 60 * 60) より 38348 / 86400 = 0.443843
                      時以下の部分: xx:xx:xxについて24:00:00を1にするには
                            xx:xx:xxを秒に換算し、1日の秒数86400で割ればよい
                            $decimal = 4 * 3600 + 28 * 60 + 52;
                            $decimal = $decimal / 86400;
                            var_dump($decimal);
                            echo "<br>", PHP_EOL;
                    従って、春分点は 21.443843になる
                    0.242194は、1年の日数 365.242194日の小数点以下
                    毎年この端数のぶん、日数が遅れる
                    1900年の何年後に何日遅れるかは、単純に
                    日数の遅れ = 経過年数×端数 = (Y-1900)×0.24219
                    一方、暦は4年に1回ずつ1日を加えることで、この遅れを相殺している
                    ( 実際には10分程度のずれが生じている -> 公転周期と1年365日のずれは、5時間50分なので4年で23時間50分、一方、暦を4年で1日伸ばすと、24時間
                                                            100年、200年というスパンではこのずれが影響してくるので、計算が合わなくなる
                                                            簡易計算が数十年の精度なのはこのため probably)

                    19xx年の春分の日を求めるには、

                    ① 1900年の太陽の春分点通過日     21.443843

                    ② 1年ごとの春分点通過日の移動量  (Y-1900)×0.24219

                    ③ 閏年によるリセット量           int((Y-1980)/4)

                    以上から
                    INT( ① ＋ ② - ③)
                */
                iHaru = (int)(21.443843 + 0.242194 * (iYear - 1900) - (int)((iYear - 1900) / 4));
            }
            else {
                // 1988年以降は、1988年の春分点を基準にしてみる
                // 1988年の春分点 :  20日09:38:37(UT) -> 日本時間 20日18:38:37 -> 20.7768171
                iHaru = (int)(20.7768171 + 0.242194 * (iYear - 1988) - (int)((iYear - 1988) / 4));
            }
            lArrHolidayTimeStamp[3] = m_uTimeIO.GetUnixTime(iYear, 3, iHaru, 0, 0, 0);
            strArrHolidayID[3] = "春分の日";
            // for debug
            // alert( iYear + " " + strHaru);

            // [4] ** 昭和の日 **
            lArrHolidayTimeStamp[4] = m_uTimeIO.GetUnixTime(iYear, 4, 29, 0, 0, 0);
            strArrHolidayID[4] = "昭和の日";

            // [5] ** 憲法記念日 **
            lArrHolidayTimeStamp[5] = m_uTimeIO.GetUnixTime(iYear, 5, 3, 0, 0, 0);
            strArrHolidayID[5] = "憲法記念日";

            // [6] ** みどりの日 **

            // 場合分け必要
            lArrHolidayTimeStamp[6] = m_uTimeIO.GetUnixTime(iYear, 5, 4, 0, 0, 0);
            strArrHolidayID[6] = "みどりの日";
            // 国民の休日 5月4日バージョン 1986年から2006年まで
            // 5月4日の国民の休日とは祝日にはさまれた日曜日、月曜日ではない日を休日にすることで，1986年に施行された
            // 5月4日が月曜の場合、振替休日制度( 1973年施行)により、元々休日なので、国民の休日にはならない
            if (iYear >= 1986 && iYear <= 2006) {
                dt = m_uTimeIO.FromUnixTime(lArrHolidayTimeStamp[6]);
                dow = dt.DayOfWeek; // 日曜=0～土曜=6
                // この年の5月4日は日曜か月曜か？
                if ((int)dow == 0 || (int)dow == 1) {
                    strArrHolidayID[6] = "平日";
                }
                // それ以外は休日になる
                else {
                    strArrHolidayID[6] = "国民の休日";
                }
            }
            // for debug
            // alert( strArrHolidayID[6]);

            // [7] ** こどもの日 **
            lArrHolidayTimeStamp[7] = m_uTimeIO.GetUnixTime(iYear, 5, 5, 0, 0, 0);
            strArrHolidayID[7] = "こどもの日";

            // [8] ** 海の日 **
            if (iYear >= 2003) {
                // happy manday 第3月曜
                lArrHolidayTimeStamp[8] = happyMon(iYear, 7, 3);
            }
            else {
                lArrHolidayTimeStamp[8] = m_uTimeIO.GetUnixTime(iYear, 7, 20, 0, 0, 0);
            }

            strArrHolidayID[8] = "海の日";

            // [9] ** 山の日 **
            lArrHolidayTimeStamp[9] = m_uTimeIO.GetUnixTime(iYear, 8, 11, 0, 0, 0);
            strArrHolidayID[9] = "山の日";

            // [10} ** 敬老の日 **
            if (iYear >= 2003) {
                // happy manday 第3月曜
                lArrHolidayTimeStamp[10] = happyMon(iYear, 9, 3);
            }
            else {
                lArrHolidayTimeStamp[10] = m_uTimeIO.GetUnixTime(iYear, 9, 15, 0, 0, 0);
            }
            strArrHolidayID[10] = "敬老の日";

            // [12] ** 秋分の日 **
            /*
                国民の休日は，敬老の日と秋分の日の間に発生する場合があるが，
                秋分の日の日付が分からないと調べられないので，先に，秋分の日の日付を求めておく

                春分が1988年を基準年にしてOKだった(1988年から2049年まで)ので、秋分も1988で統一出来ないか？ -> 出来た！
                この簡易計算は基準年を閏年に選ばないと期待通りの結果が得られないことに注意
                理由は、閏年のタイミングで、基準年から4年後に1日を追加しないと公転周期と暦でずれが生じるため
            */

            // 1900年より1987年まで
            // int( 23.8890972 + 0.242194 * (Year - 1900) - int( (Year - 1900) / 4))
            // 1988年以降
            // int( 23.18671297 + 0.242194 * (Year - 2000) - int( (Year - 2000) / 4))
            if (iYear < 1988) {
                // 1988年より前は、1900年の秋分点を基準にしてみる( http://www.holoscenes.com/special/seasons.html)
                // 1900年の秋分点 :  23日12:20:18(UT) -> 日本時間 23日21:20:18 -> 23.8890972
                iAki = (int)(23.8890972 + 0.242194 * (iYear - 1900) - (int)((iYear - 1900) / 4));
            }
            else {
                // 1988年以降は、1988年の秋分点を基準にしてみる
                // 1988年の秋分点 :  22日19:28:52(UT) -> 日本時間 23日04:28:52 -> 23.18671297
                iAki = (int)(23.18671297 + 0.242194 * (iYear - 1988) - (int)((iYear - 1988) / 4));
            }
            lArrHolidayTimeStamp[12] = m_uTimeIO.GetUnixTime(iYear, 9, iAki, 0, 0, 0);
            strArrHolidayID[12] = "秋分の日";
            // for debug
            // alert( iYear + " " + strAki);

            // [11] ** 国民の休日 （9月バージョン）**
            /*
                そもそも「みどりの日」施行以前の5月4日を、休日扱いにするために実施された「国民の休日」であるが、
                その定義が9月に波及したものである。
                定義とは、日曜以外の曜日で、祝日が飛び石で続く場合は、その間の日が平日であれば、
                その日を「国民の休日」とするものである。
                9月には祝日が2回あり、最初は第3月曜を祝日とする「敬老の日」で、次は「秋分の日」である。
                HappyMonday施行以後で，敬老の日が20日か21日の場合があり，秋分の日が22日か23日の場合がある。
                パターンとしては  ①敬老の日:20日，秋分の日が22日ならば，21日が国民の休日になる
                                  ②敬老の日:21日，秋分の日が23日ならば，22日が国民の休日になる
                以上から秋分の日が22日で水曜ならばパターン①が確定 <- 第3月曜が秋分の日を含む週の前の週である可能性がないため
                        秋分の日が23日で水曜ならばパターン②が確定 <- 同上
                ただし、このパターンに合致する年は少ないので、
                9月の「国民の休日」は存在しない年の方が多い。
                そこで、「国民の休日」が存在する年だけ
                配列変数lArrHolidayTimeStampとstrArrHolidayIDに、データを格納することにする。
                配列は添字でも連想配列のキー扱いになるので(？)、順番から行くと9月の「国民の休日」の添字は「11」であるが、
                このキーのデータが作られていなくても、支障を来すことはない。
            */

            dt = m_uTimeIO.FromUnixTime(lArrHolidayTimeStamp[12]);
            dow = dt.DayOfWeek; // 日曜=0～土曜=6
            if ((int)dow == 3) {
                if (dt.Day == 22) {
                    lArrHolidayTimeStamp[11] = m_uTimeIO.GetUnixTime(iYear, 9, 21, 0, 0, 0);
                    strArrHolidayID[11] = "国民の休日";
                }
                if (dt.Day == 23) {
                    lArrHolidayTimeStamp[11] = m_uTimeIO.GetUnixTime(iYear, 9, 22, 0, 0, 0);
                    strArrHolidayID[11] = "国民の休日";
                }
                // for debug
                // alert( "strArrHolidayID[11]" + strYear + " " + php_date( 'd', lArrHolidayTimeStamp[11]));
            }
            // for debug
            // alert( "strArrHolidayID[11]" + strYear + " " + php_date( 'd', lArrHolidayTimeStamp[11]));

            // [13] ** 体育の日 **
            if (iYear >= 2000) {
                // happy manday 第2月曜
                lArrHolidayTimeStamp[13] = happyMon(iYear, 10, 2);
            }
            else {
                lArrHolidayTimeStamp[13] = m_uTimeIO.GetUnixTime(iYear, 10, 10, 0, 0, 0);
            }

            if (iYear >= 2020) {
                strArrHolidayID[13] = "スポーツの日";
            }
            else {
                strArrHolidayID[13] = "体育の日";
            }

            // [14] ** 文化の日 **
            lArrHolidayTimeStamp[14] = m_uTimeIO.GetUnixTime(iYear, 11, 3, 0, 0, 0);
            // 天長節(後の明治節)
            if (iYear > 1873 && iYear < 1912)
            {
                strArrHolidayID[14] = "天長節(明)";
            }
            // 明治節(後の文化の日)
            else if (iYear > 1926 && iYear < 1949)
            {
                strArrHolidayID[14] = "明治節";
            }
            else
            {
                strArrHolidayID[14] = "文化の日";
            }

            // [15] ** 勤労感謝の日 **
            lArrHolidayTimeStamp[15] = m_uTimeIO.GetUnixTime(iYear, 11, 23, 0, 0, 0);
            // 新嘗祭(後の勤労感謝の日)
            if (iYear > 1873 && iYear < 1949)
            {
                strArrHolidayID[15] = "新嘗祭";
            }
            else
            {
                strArrHolidayID[15] = "勤労感謝の日";
            }

            // [16] ** 天皇誕生日 **
            if (iYear < 2019) {
                lArrHolidayTimeStamp[16] = m_uTimeIO.GetUnixTime(iYear, 12, 23, 0, 0, 0);
                strArrHolidayID[16] = "天皇誕生日(平)";
            }
            else if (iYear > 2019)
            {
                lArrHolidayTimeStamp[16] = m_uTimeIO.GetUnixTime(iYear, 2, 23, 0, 0, 0);
                strArrHolidayID[16] = "天皇誕生日";
            }

            //// 1873年10月14日の「法律制定」から1948年の「祝日法施行」まで
            //// 紀元節は建国記念の日、天長節・明治節は文化の日、新嘗祭は勤労感謝の日セクションでまとめた
            //////////////////////////////////////////////////////////////////
            // [40] ** 元始祭
            if (iYear > 1873 && iYear < 1949)
            {
                lArrHolidayTimeStamp[40] = m_uTimeIO.GetUnixTime(iYear, 1, 3, 0, 0, 0);
                strArrHolidayID[40] = "元始祭";
            }
            // [41] ** 新年宴会
            if (iYear > 1873 && iYear < 1949)
            {
                lArrHolidayTimeStamp[41] = m_uTimeIO.GetUnixTime(iYear, 1, 5, 0, 0, 0);
                strArrHolidayID[41] = "新年宴会";
            }
            // [42] ** 孝明天皇祭(明治天皇)
            if (iYear > 1873 && iYear < 1913)
            {
                lArrHolidayTimeStamp[42] = m_uTimeIO.GetUnixTime(iYear, 1, 30, 0, 0, 0);
                strArrHolidayID[42] = "孝明天皇祭";
            }
            // [43] ** 神武天皇祭
            if (iYear > 1873 && iYear < 1949)
            {
                lArrHolidayTimeStamp[43] = m_uTimeIO.GetUnixTime(iYear, 4, 3, 0, 0, 0);
                strArrHolidayID[43] = "神武天皇祭";
            }
            // [44] ** 明治天皇祭
            if (iYear > 1912 && iYear < 1927)
            {
                lArrHolidayTimeStamp[44] = m_uTimeIO.GetUnixTime(iYear, 7, 30, 0, 0, 0);
                strArrHolidayID[44] = "明治天皇祭";
            }
            // [45] ** 天長節(大正天皇)
            if (iYear > 1912 && iYear < 1927)
            {
                lArrHolidayTimeStamp[45] = m_uTimeIO.GetUnixTime(iYear, 8, 31, 0, 0, 0);
                strArrHolidayID[45] = "天長節(大)";
            }
            // [46] ** 天長節祝日(大正天皇の誕生日は暑い時期だったので、2ヶ月後も天長節の祝日とした 休んでばっかだなぁ (^^; )
            if (iYear > 1912 && iYear < 1927)
            {
                lArrHolidayTimeStamp[46] = m_uTimeIO.GetUnixTime(iYear, 10, 31, 0, 0, 0);
                strArrHolidayID[46] = "天長節祝日";
            }
            // [47] ** 神嘗祭
            if (iYear > 1873 && iYear < 1948)
            {
                lArrHolidayTimeStamp[47] = m_uTimeIO.GetUnixTime(iYear, 10, 17, 0, 0, 0);
                strArrHolidayID[47] = "神嘗祭";
            }
            // [48] ** 大正天皇祭
            if (iYear > 1926 && iYear < 1948)
            {
                lArrHolidayTimeStamp[84] = m_uTimeIO.GetUnixTime(iYear, 12, 25, 0, 0, 0);
                strArrHolidayID[48] = "大正天皇祭";
            }
            //////////////////////////////////////////////////////////////////
            // textHoliday.txtから読み込んだ祝日
            // iSectionHoliday[i]  1: この年だけの1回限りの祝日、2: 毎年の祝日だが、この年だけイレギュラー
            // 天皇即位やオリンピック関連など
            for (int i = 0; i < numHoliday; i++ )
            {
                if (iSectionHoliday[i] != 0) {
                    lArrHolidayTimeStamp[iHolidayIndex[i]] = lHoliday_TimeStamp[i];
                    strArrHolidayID[iHolidayIndex[i]] = strHolidayValue[i];
                }
            }
        }

        //###################################################################################
        // 指定月の処理
        //-------------
        public void targetMonth(string strYear, string strMonth)
        {
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);
            int iYearTmp = iYear;

            // データタイム
            DateTime dt;
            // 指定月の一日が何曜日から始まるか調べる
            lFirstDayTimeStamp = m_uTimeIO.GetUnixTime(iYear, iMonth, iFirst, 0, 0, 0);
            // 一日の曜日をiFirstDaysに格納
            dt = m_uTimeIO.FromUnixTime(lFirstDayTimeStamp);
            iFirstDays = dt.DayOfWeek; // 日曜=0～土曜=6
            // 指定月の末日も調べておく
            long lNextMonthFirstDayTimeStamp;
            if (iMonth < 12) {
                lNextMonthFirstDayTimeStamp = m_uTimeIO.GetUnixTime(iYearTmp, iMonth + 1, iFirst, 0, 0, 0);
            }
            else {
                lNextMonthFirstDayTimeStamp = m_uTimeIO.GetUnixTime(iYearTmp + 1, 1, iFirst, 0, 0, 0);
            }
            dt = m_uTimeIO.FromUnixTime(lNextMonthFirstDayTimeStamp);
            int iNextMonth = dt.Month;
            lLastDayTimeStamp = lNextMonthFirstDayTimeStamp - daySec;
            dt = m_uTimeIO.FromUnixTime(lLastDayTimeStamp);
            iLastDays = dt.DayOfWeek;  // 日曜=0～土曜=6
            iLastDay = dt.Day;
            // 指定月の前月の末日を調べる
            long lPreMonthLastDayTimeStamp = lFirstDayTimeStamp - daySec;
            dt = m_uTimeIO.FromUnixTime(lPreMonthLastDayTimeStamp);
            int iPreMonthLastDay = dt.Day;
            int iPreMonth = dt.Month;
            // for debug
            // alert( iTargetTimeStamp);

            // 日付情報格納配列にデフォルト値をセット
            for (int i = 0; i < Comm.iSumTargetDay; i++) {
                lArrTargetDay_TimeStamp[i] = 0;
            }
            // 一日が日曜以外の場合，前月の最終日曜の日付までタイムスタンプを求めておく( この後，振休判定で必要になる)
            // 当月はmax31日とすると，配列は最大で37個必要になる( １日が日曜の場合も、とりあえず37日分求めておく)
            // 140801 実際にカレンダーを表示させるときのために42日分求めておく
            for (int i = 0; i < Comm.iSumTargetDay; i++) {
                int iToday = i - (int)iFirstDays + 1;
                int iMonthTmp = iMonth;
                iYearTmp = iYear;
                if (iToday <= 0) {
                    iMonthTmp = iPreMonth;
                    iToday += iPreMonthLastDay;
                    if (iPreMonth == 12) {
                        iYearTmp = iYear - 1;
                    }
                }
                else if (iToday > iLastDay) {
                    iMonthTmp = iNextMonth;
                    iToday -= iLastDay;
                    if (iNextMonth == 1) {
                        iYearTmp = iYear + 1;
                    }
                }
                // for debug
                // alert( $strToday);
                lArrTargetDay_TimeStamp[i] = m_uTimeIO.GetUnixTime(iYearTmp, iMonthTmp, iToday, 0, 0, 0);
                dt = m_uTimeIO.FromUnixTime(lArrTargetDay_TimeStamp[i]);
            }

            // 指定月の祝日処理
            //-----------------

            // 祝日情報格納配列と祝日名格納配列にデフォルト値をセット
            for (int i = 0; i < Comm.iSumTargetDay; i++) {
                iArrTargetMonthHoliday[i] = 0;          // 0 : 平日
                strArrTargetMonthHolidayID[i] = "";		// "": 空文字列
                strYID[i] = "";	    // "": 空文字列
                strTextID[i] = "";    // "": 空文字列
            }
            for (int i = 0; i < Comm.iSumTargetDay; i++) {
                int j = 0;
                while (j < iHolidayNum) {
                    int break_flg = 0;
                    // 「国民の休日」がセットされていない年もある( lArrHolidayTimeStamp[11]が存在しない)ので、
                    // データが格納されている配列のみ祝日処理を行うようにする
                    if (lArrHolidayTimeStamp[j] != 0) { // lArrHolidayTimeStamp[j] > 0だと1970年以前が使えなくなる
                        if (lArrTargetDay_TimeStamp[i] == lArrHolidayTimeStamp[j]) {    // 祝日が当月に存在するか
                            // とりあえず，祝日に設定する
                            iArrTargetMonthHoliday[i] = 1;
                            // 祝日制定年による場合分け( それまで，該当する祝日はなかったんだ...)
                            switch (j) {
                                // 0, 98, 99: 元旦
                                case 0:
                                case 98:
                                case 99:
                                    // 戦前は正式な休日ではなかった
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 1949)
                                    {
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 1: 成人の日
                                case 1:
                                    // 成人の日は1949からの祝日
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 1949)
                                    {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 3: 春分の日, 12: 秋分の日は昔から祝日だった
                                case 3:
                                case 12:
                                    // 祝日に該当する呼び名がなかった訳ではないと思われるので、祝日名は格納しておく
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    break;
                                // 2: 建国記念の日
                                case 2:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear > 1948 && iYear < 1967) {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 4: 昭和の日
                                case 4:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 1927)
                                    {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    else if (iYear > 1926 && iYear < 1949) {
                                        strArrTargetMonthHolidayID[i] = "天長節(昭)";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    else if (iYear > 1948 && iYear <= 1988) {
                                        strArrTargetMonthHolidayID[i] = "天皇誕生日(昭)";
                                    }
                                    else if (iYear <= 2006) {
                                        strArrTargetMonthHolidayID[i] = "みどりの日";
                                    }
                                    break_flg = 1;
                                    break;
                                // 5: 憲法記念日  7: こどもの日
                                case 5:
                                case 7:
                                    // 1949～
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 1949)
                                    {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break;
                                // 6: みどりの日
                                case 6:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear >= 1986 && iYear <= 2006) {
                                        if (strArrHolidayID[j] == "平日") {
                                            strArrTargetMonthHolidayID[i] = "";
                                            iArrTargetMonthHoliday[i] = 0;
                                        }
                                    }
                                    else if (iYear <= 1985) {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 8: 海の日
                                case 8:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 1996) {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 9: 山の日
                                case 9:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 2016) {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 10: 敬老の日  13: 体育の日
                                case 10:
                                case 13:
                                    // 1966～
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 1966)
                                    {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 11: 国民の休日
                                case 11:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    // for debug
                                    // alert( $strArrHolidayID[j] j Def.strArrTargetMonthHolidayID[i]);
                                    if (iYear < 2004) {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 14: 文化の日
                                case 14:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear > 1911 && iYear < 1927)
                                    {  // この間跳んでいる
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break;
                                // 15: 勤労感謝の日
                                case 15:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    break;
                                // 16: 天皇誕生日
                                case 16:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    if (iYear < 1989) {
                                        strArrTargetMonthHolidayID[i] = "";
                                        iArrTargetMonthHoliday[i] = 0;
                                    }
                                    break_flg = 1;
                                    break;
                                // 40: 元始祭           41: 新年宴会   42: 孝明天皇祭(明治天皇) 43: 神武天皇祭 44: 明治天皇祭,
                                // 45: 天長節(大正天皇) 46: 天長節祝日 47: 神嘗祭               48: 大正天皇祭
                                case 40:
                                case 41:
                                case 42:
                                case 43:
                                case 44:
                                case 45:
                                case 46:
                                case 47:
                                case 48:
                                    strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    break;
                            }

                            // textHoliday.txtから読み込んだ祝日
                            // iSectionHoliday[i]  1: この年だけの1回限りの祝日、2: 毎年の祝日だが、この年だけイレギュラー
                            // 天皇即位やオリンピック関連など
                            if (break_flg == 0)
                            {
                                if (j >= Comm.iReigaiStrt && j - Comm.iReigaiStrt < numHoliday)
                                {
                                    if (j == iHolidayIndex[j - Comm.iReigaiStrt])
                                    {
                                        strArrTargetMonthHolidayID[i] = strArrHolidayID[j];
                                    }
                                }
                            }
                            // for debug
                            // alert( Def.strArrTargetMonthHolidayID[i]);
                        }
                    }
                    j++;
                }
                // memoY のセット
                j = 0;
                while (j < numY) {
                    if (lY_TimeStamp[j] != 0) {         // 20221203 1969年以前は負の値になるので、｢<｣を｢!=｣に修正
                        if (lArrTargetDay_TimeStamp[i] == lY_TimeStamp[j]) {
                            strYID[i] = strYValue[j];
                        }
                    }
                    j++;
                }
                // textMemo のセット
                j = 0;
                while (j < numText) {
                    if (lText_TimeStamp[j] != 0) {      // 20221203 1969年以前は負の値になるので、｢<｣を｢!=｣に修正
                        if (lArrTargetDay_TimeStamp[i] == lText_TimeStamp[j]) {
                            strTextID[i] = strTextValue[j];
                        }
                    }
                    j++;
                }
            }
        }

        //###################################################################################
        // 振替休日処理
        //-------------
        public void subHoliday(string strYear, string strMonth)
        {
            int iYear = Int32.Parse(strYear);
            int iMonth = Int32.Parse(strMonth);
            DateTime dt;
            DayOfWeek iWeekDays;
            /*
                例)
                2015年05月
                03日 日 -> 0       憲法記念日   日 祝
                04日 月 -> 1       緑の日          祝
                05日 火 -> 2       こどもの日      祝
                06日 水 -> 3       振替休日
            */
            // 振替休日の制度が始まったのは、1973年なので、それ以降の年が指定された場合に、処理を行う
            if (iYear >= 1973) {
                for (int i = 0; i < Comm.iSumTargetDay; i++) {
                    // 37個のタイムスタンプのうち、指定月のみを処理対象とする
                    dt = m_uTimeIO.FromUnixTime(lArrTargetDay_TimeStamp[i]);
                    if (dt.Month > 0) {
                        // iは当日のタイムスタンプが格納された配列のindexのため、値を変えることは出来ないので、
                        // jにiの値を格納して処理日をさかのぼらせることにする
                        int j = i;
                        // $iDays : 当日の曜日番号を格納する整数型変数
                        dt = m_uTimeIO.FromUnixTime(lArrTargetDay_TimeStamp[j]);
                        iWeekDays = dt.DayOfWeek;
                        // for debug
                        // alert( "今日は " + parseInt(php_date( 'd', iArrTargetDay_TimeStamp[j]), 10) + "日なので " + iWeekDays + " 曜日です" );
                        // document.write( "今日は " + parseInt(php_date( 'd', iArrTargetDay_TimeStamp[j]), 10) + "日なので " + iWeekDays + " 曜日です <br>" );
                        // 当日が平日だった場合に、振休の処理に入る
                        if (iArrTargetMonthHoliday[j] == 0) {
                            /*
                                水なら日までさかのぼり火，月，日が全て祝なら水は振休
                                火なら日までさかのぼり月，日が全て祝なら火は振休
                                月なら日までさかのぼり日が祝なら月は振休
                                その間に平日が出て来た場合、または最後が「普通の」日曜ならば、振休にはならないので処理から抜ける
                            */
                            // 処理対象は月曜から水曜まで
                            while ((int)iWeekDays > 0 && (int)iWeekDays < 4) {
                                j = j - 1;					// 祝日情報格納配列から前日以前の祝日情報を呼び出す準備
                                iWeekDays = iWeekDays - 1;	// 前日以前の曜日番号をセット
                                // 前日が休日の場合、if文内の処理を行う
                                if (iArrTargetMonthHoliday[j] == 1) {
                                    iArrTargetMonthHoliday[i] = 2; // 振替休日は一般の休日とは区別する。振休の振休はないため
                                    // これを「1」に指定すると、どうなるか試してみればすぐに分かる
                                    strArrTargetMonthHolidayID[i] = "振替休日";
                                }
                                else {
                                    iArrTargetMonthHoliday[i] = 0; // 残念ながら振休にはならなかったので、平日に戻す
                                    strArrTargetMonthHolidayID[i] = "";
                                    break;
                                }
                            }
                        }
                        // for debug
                        // alert( date( 'd', iArrTargetDay_TimeStamp[i] ) + " は " + Def.strArrTargetMonthHolidayID[i] );
                        // document.write( php_date( 'd', iArrTargetDay_TimeStamp[i] ) + " は " + Def.strArrTargetMonthHolidayID[i] + " 曜日です <br>" );
                    }
                }
            }
        }

    }
}
