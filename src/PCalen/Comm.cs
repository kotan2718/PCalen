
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
    // 共通で使用する定数・変数・関数
    public static class Comm
    {
        // 曜日毎の各コントロールのサイズ設定
//        public const int iDefW = 80;
        public const int iDefW = 83;
        public const int iDefH = 15;
//        public const int iDefH = 10;
        //枠だけは別に設定する 20221206 720px対応 20221207 680px OK
        public const int iDefF = 90;

        // 日付設定
        public const int iDateH = 12;
        public const int iTxtMemoH = 30;

        // 指定年月 上下限
        public const int iMinYear = 1902;
        public const int iMaxYear = 2076;

        // 指定月の処理
        //-------------
        // 祝日の数( 国民の休日を含めると最大で17、)
        // 当月処理に必要な日数: 当月はmax31日とすると，配列は最大で37個必要になるが、
        // 実際にカレンダーを表示させるときのために42日分求めておく
        public const int iSumTargetDay = 42;

        // 特例的に1度だけ適用された祝日(天皇即位の日など)の開始番号
        public const int iReigaiStrt = 30;


        // memoY.iniの項目数
        public const int iMomoY = 6;

        // 日付・祝日名称・memoY・txtMemoの文字色
        // 日付・祝日名称
        public const string cRed       = "#ff0000"; //         当月         Red
        public const string cBlu       = "#0000ff"; //         当月         Blue
        public const string cPnk       = "#ffc0cb"; //         前・翌月     Pink
        public const string cLSB       = "#87cefa"; //         前・翌月     Light Sky Blue
        // memoY・txtMemo
        public const string cMemoY     = "#008000"; // memoY   当月         Green
        public const string cTxtMemo   = "#ff00ff"; // txtMemo 当月         Majenta
        public const string cMemoYBA   = "#90cc90"; // memoY   前・翌月     薄いGreen
        public const string cTxtMemoBA = "#ffaaff"; // txtMemo 前・翌月     薄いMajenta

        // Form: PCalen Position
        public const int iPCalenPosX = 100;
        public const int iPCalenPosY = 100;         // 20221208 現在未使用
        /// <summary>
        /// 文字列の指定した位置から指定した長さを取得する
        /// </summary>
        /// <param name="str">文字列</param>
        /// <param name="start">開始位置</param>
        /// <param name="len">長さ</param>
        /// <returns>取得した文字列</returns>
        public static string vbMid(string str, int start, int len)
        {
            if (start <= 0) {
                throw new ArgumentException("引数'start'は1以上でなければなりません。");
            }
            if (len < 0) {
                throw new ArgumentException("引数'len'は0以上でなければなりません。");
            }
            if (str == null || str.Length < start) {
                return "";
            }
            if (str.Length < (start + len)) {
                return str.Substring(start - 1);
            }
            return str.Substring(start - 1, len);
        }

        /// <summary>
        /// 文字列の指定した位置から末尾までを取得する
        /// </summary>
        /// <param name="str">文字列</param>
        /// <param name="start">開始位置</param>
        /// <returns>取得した文字列</returns>
        public static string vbMid(string str, int start)
        {
            return vbMid(str, start, str.Length);
        }

        /// <summary>
        /// 文字列の先頭から指定した長さの文字列を取得する
        /// </summary>
        /// <param name="str">文字列</param>
        /// <param name="len">長さ</param>
        /// <returns>取得した文字列</returns>
        public static string vbLeft(string str, int len)
        {
            if (len < 0) {
                throw new ArgumentException("引数'len'は0以上でなければなりません。");
            }
            if (str == null) {
                return "";
            }
            if (str.Length <= len) {
                return str;
            }
            return str.Substring(0, len);
        }

        /// <summary>
        /// 文字列の末尾から指定した長さの文字列を取得する
        /// </summary>
        /// <param name="str">文字列</param>
        /// <param name="len">長さ</param>
        /// <returns>取得した文字列</returns>
        public static string vbRight(string str, int len)
        {
            if (len < 0) {
                throw new ArgumentException("引数'len'は0以上でなければなりません。");
            }
            if (str == null) {
                return "";
            }
            if (str.Length <= len) {
                return str;
            }
            return str.Substring(str.Length - len, len);
        }

    }
}
