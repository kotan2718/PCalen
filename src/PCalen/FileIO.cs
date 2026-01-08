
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
using System.IO;

namespace PCalen
{
    class FileIO
    {
        // ファイルロード
        public List<string> ReadFileList(string filePath, Encoding enc)
        {
            List<string> list = new List<string>();                 // 空のListを作成する

            try
            {
                // StreamReader の新しいインスタンスを生成する
                StreamReader cReader = new StreamReader(filePath, enc);

                string strBuff = "";

                while ((strBuff = cReader.ReadLine()) != null)
                {    // 1行読み込み
                    list.Add(strBuff);                              // listに追加
                }
                cReader.Close();
            }
            catch
            {
                list.Clear();
            }
            return list;
        }

        public List<string> ReadFileList2(string filePath, Encoding enc)    // 空行とremで始まる行は読み飛ばす
        {
            List<string> list = new List<string>();                 // 空のListを作成する

            try
            {
                // StreamReader の新しいインスタンスを生成する
                StreamReader cReader = new StreamReader(filePath, enc);

                string strBuff = "";

                while ((strBuff = cReader.ReadLine()) != null)
                {
                    if (strBuff != "" && strBuff.IndexOf("rem") < 0)
                    {    // 1行読み込み
                        list.Add(strBuff);                              // listに追加
                    }
                }
                cReader.Close();
            }
            catch
            {
                list.Clear();
            }
            return list;
        }

        // ファイルセーブ
        public bool WriteFileList(string filePath, ref List<string> list, Encoding enc)
        {
            try {
                // StreamWriter の新しいインスタンスを生成する
                StreamWriter cWriter = new StreamWriter(filePath, false, enc);

                foreach (string str in list) {
                    cWriter.WriteLine(str);                         // リストを1行ずつfilePathに書き込む
                }
                cWriter.Close();
            }
            catch {
                return false;
            }
            return true;
        }

        // ファイル書き込み(追加)
        public bool WriteFile(string filePath, string data, Encoding enc)
        {
            try {
                // StreamWriter の新しいインスタンスを生成する
                StreamWriter cWriter = new StreamWriter(filePath, true, enc);
                cWriter.WriteLine(data);
                cWriter.Close();
            }
            catch {
                return false;
            }
            return true;
        }

        // ファイルリネーム
        public bool fileRename(string orgFilePath, string newFilePath)
        {
            try {
                File.Move(orgFilePath, newFilePath);
            }
            catch {
                return false;
            }
            return true;
        }

        // ファイルコピー
        public bool fileCopy(string orgFilePath, string newFilePath)
        {
            try {
                File.Copy(orgFilePath, newFilePath, true);  // 上書きコピー
            }
            catch {
                return false;
            }
            return true;
        }

        // ファイル削除
        public bool fileDelete(string FilePath)
        {
            try {
                File.Delete(FilePath);
            }
            catch {
                return false;
            }
            return true;
        }

        // Directory以下のファイルを削除
        public bool folderDelete(string FilePath)
        {
            try {
                Directory.Delete(FilePath, true);
            }
            catch {
                return false;
            }
            return true;
        }


        // LoadOptionsでPreserveWhitespaceを指定すると、追加した要素が改行されず1行に収まってしまうので、
        // 要素毎に改行コードを挿入する
        // これを指定しないと、lens.xmlのコメントで使用されている「#...」以降のtree構造が維持できないため

        public bool ReadWriteFileList(string filePath, Encoding enc)
        {
            try {
                // StreamReader の新しいインスタンスを生成する
                StreamReader cReader = (
                    new StreamReader(filePath, enc)
                );
                // 1行の文字列を格納
                string strBuff = "";

                // 空のListを作成
                List<string> list = new List<string>();

                // 分割した文字列を格納する配列
                string[] aryBuffParts;

                // 検索文字列の指定
                string[] stringSeparators = new string[] { "><" };

                while ((strBuff = cReader.ReadLine()) != null) {    // 1行読み込み

                    if (strBuff.Contains("><")) {                   // 分割が必要な行の検索

                        // 見つかったら行を分割してaryBuffPartsに代入
                        // Ex.1
                        // <product id="VDS160_10" price="35000" colorgroup="7">ｳﾞｨｼﾞｵDS 1.60 (10mm)+RC</product><product id="test" price="35000" colorgroup="7">test</product>
                        // j = 0: <product id="VDS160_10" price="35000" colorgroup="7">ｳﾞｨｼﾞｵDS 1.60 (10mm)+RC</product
                        // j = 1: product id="test" price="35000" colorgroup="7">test</product>
                        // Ex.2
                        // <coat id="test" price="2000">RC-BR</coat><coat id="test" price="4000">SDC</coat><coat id="test" price="8000">SRC</coat><coat id="test" price="10000">SRC-BR</coat><coat id="VDS160_10" price="2000">RC-BR</coat>
                        // j = 0: <coat id="test" price="2000">RC-BR</coat
                        // j = 1: coat id="test" price="4000">SDC</coat
                        // j = 2: coat id="test" price="8000">SRC</coat
                        // j = 3: coat id="test" price="10000">SRC-BR</coat
                        // j = 4: coat id="VDS160_10" price="2000">RC-BR</coat>
                        aryBuffParts = strBuff.Split(stringSeparators, StringSplitOptions.None);

                        // インデントの量を調べる: 分割文字列2つめ以降で必要
                        string strIndent = strBuff.Substring(0, strBuff.IndexOf("<") + 1);

                        // 分割したデータのフォーマット
                        for (int j = 0; j < aryBuffParts.Count(); j++) {
                            if (j == 0) {
                                aryBuffParts[j] = aryBuffParts[j] + ">";
                            }
                            else if (j == aryBuffParts.Count() - 1) {
                                aryBuffParts[j] = strIndent + aryBuffParts[j];
                            }
                            else {
                                aryBuffParts[j] = strIndent + aryBuffParts[j] + ">";
                            }
                            list.Add(aryBuffParts[j]);
                        }
                    }
                    else {
                        list.Add(strBuff);                              // listに追加
                    }
                }
                cReader.Close();

                // StreamWriter の新しいインスタンスを生成する
                StreamWriter cWriter = (
                    new StreamWriter(filePath, false, enc)
                    );

                foreach (string str in list) {
                    cWriter.WriteLine(str);                         // リストを1行ずつfilePathに書き込む
                }
                cWriter.Close();
                // リストの削除
                list.Clear();
            }
            catch {
                return false;
            }
            return true;
        }

    }
}
