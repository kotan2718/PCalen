
//* Copyright (c) 2026 Kazuo Kawamura
//*
//* 本ソースコードは MIT License に基づき配布されています。
//*
//* 詳細については LICENSE ファイルを参照してください。


namespace PCalen
{
    partial class InfoForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InfoForm));
            this.lbAppli = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbVer = new System.Windows.Forms.Label();
            this.lbGai = new System.Windows.Forms.Label();
            this.lbKen = new System.Windows.Forms.Label();
            this.bt_close = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lbAppli
            //
            this.lbAppli.AutoSize = true;
            this.lbAppli.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbAppli.Location = new System.Drawing.Point(85, 15);
            this.lbAppli.Name = "lbAppli";
            this.lbAppli.Size = new System.Drawing.Size(0, 12);
            this.lbAppli.TabIndex = 0;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "製品名";
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "バージョン";
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 3;
            this.label3.Text = "概要";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 4;
            this.label4.Text = "著作権";
            //
            // lbVer
            //
            this.lbVer.AutoSize = true;
            this.lbVer.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbVer.Location = new System.Drawing.Point(85, 36);
            this.lbVer.Name = "lbVer";
            this.lbVer.Size = new System.Drawing.Size(0, 12);
            this.lbVer.TabIndex = 5;
            //
            // lbGai
            //
            this.lbGai.AutoSize = true;
            this.lbGai.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbGai.Location = new System.Drawing.Point(85, 56);
            this.lbGai.Name = "lbGai";
            this.lbGai.Size = new System.Drawing.Size(0, 12);
            this.lbGai.TabIndex = 6;
            //
            // lbKen
            //
            this.lbKen.AutoSize = true;
            this.lbKen.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lbKen.Location = new System.Drawing.Point(85, 78);
            this.lbKen.Name = "lbKen";
            this.lbKen.Size = new System.Drawing.Size(0, 12);
            this.lbKen.TabIndex = 7;
            //
            // bt_close
            //
            this.bt_close.BackColor = System.Drawing.SystemColors.ControlLight;
            this.bt_close.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.bt_close.Location = new System.Drawing.Point(300, 78);
            this.bt_close.Name = "bt_close";
            this.bt_close.Size = new System.Drawing.Size(45, 23);
            this.bt_close.TabIndex = 8;
            this.bt_close.Text = "OK";
            this.bt_close.UseVisualStyleBackColor = false;
            this.bt_close.Click += new System.EventHandler(this.bt_close_Click);
            //
            // InfoForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(362, 116);
            this.Controls.Add(this.bt_close);
            this.Controls.Add(this.lbKen);
            this.Controls.Add(this.lbGai);
            this.Controls.Add(this.lbVer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbAppli);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "InfoForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "PCalenのバージョン情報";
            this.Load += new System.EventHandler(this.InfoForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbAppli;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbVer;
        private System.Windows.Forms.Label lbGai;
        private System.Windows.Forms.Label lbKen;
        private System.Windows.Forms.Button bt_close;
    }
}