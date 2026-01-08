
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
    public partial class InfoForm : Form
    {
        public int iPriDispWidth { get; set; }       // Primary Display width
        public int iPriDispHeight { get; set; }      // Primary Display height
        public int iPCalenFormWidth { get; set; }    // PCalen width
        public int iPCalenFormHeight { get; set; }   // PCalen height       // 20221208 現在未使用
        public int iPCalenFormPosX { get; set; }     // PCalen position x
        public int iPCalenFormPosY { get; set; }     // PCalen position y   // 20221208 現在未使用

        // PCalenとのマージン
        private static int iFormMrgnX = -20;

        public InfoForm()
        {
            InitializeComponent();
        }

        private void InfoForm_Load(object sender, EventArgs e)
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
            if (w > iPriDispWidth)
            {
                iFormMrgnX = iPriDispWidth - w;
            }
            //            MessageBox.Show(iFormMrgnX.ToString());   // for test
            this.Location = new Point(iPCalenFormPosX + iPCalenFormWidth + iFormMrgnX,
                                      (iPriDispHeight - this.Size.Height) / 2);

            // バージョン名（AssemblyInformationalVersion属性）を取得
            string appVersion = Application.ProductVersion;

            //AssemblyProductの取得(asmprd.Product)
            System.Reflection.AssemblyProductAttribute asmprd =
                (System.Reflection.AssemblyProductAttribute)
                Attribute.GetCustomAttribute(
                System.Reflection.Assembly.GetExecutingAssembly(),
                typeof(System.Reflection.AssemblyProductAttribute));

            //AssemblyDescriptionの取得(asmdc.Description)
            System.Reflection.AssemblyDescriptionAttribute asmdc =
                (System.Reflection.AssemblyDescriptionAttribute)
                Attribute.GetCustomAttribute(
                System.Reflection.Assembly.GetExecutingAssembly(),
                typeof(System.Reflection.AssemblyDescriptionAttribute));

            //AssemblyCopyrightの取得(asmcpy.Copyright)
            System.Reflection.AssemblyCopyrightAttribute asmcpy =
                (System.Reflection.AssemblyCopyrightAttribute)
                Attribute.GetCustomAttribute(
                System.Reflection.Assembly.GetExecutingAssembly(),
                typeof(System.Reflection.AssemblyCopyrightAttribute));

            lbAppli.Text = asmprd.Product;
            lbVer.Text   = appVersion;
            lbGai.Text   = asmdc.Description;
            lbKen.Text   = asmcpy.Copyright;
        }

        private void bt_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
