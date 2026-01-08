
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
    class UTimeIO
    {
        // UNIXエポックを表すDateTimeオブジェクトを取得
        private static DateTime UNIX_EPOCH =
          new DateTime(1970, 1, 1, 0, 0, 0, 0);

        // 指定された日付情報をUNIX時間に変換する
        public long GetUnixTime(int year, int month, int day, int hour, int minit, int second)
        {
            string strTime = year + "/" + month + "/" + day + " " + hour + ":" + minit + ":" + second;
            DateTime dt = DateTime.Parse(strTime);

            // UTC時間に変換
            dt = dt.ToUniversalTime();

            // UNIXエポックからの経過時間を取得
            TimeSpan elapsedTime = dt - UNIX_EPOCH;

            // 経過秒数に変換
            return (long)elapsedTime.TotalSeconds;  // 時差の考慮は？
        }

        // UnixTimeから日付型への変換
        public DateTime FromUnixTime(long unixTime)
        {
            // UNIXエポックからの経過秒数で得られるローカル日付
            DateTime dt = UNIX_EPOCH.AddSeconds(unixTime).ToLocalTime();
            return dt;
        }

    }
}
