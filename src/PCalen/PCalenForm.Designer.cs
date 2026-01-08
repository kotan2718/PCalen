
//* Copyright (c) 2026 Kazuo Kawamura
//*
//* 本ソースコードは MIT License に基づき配布されています。
//*
//* 詳細については LICENSE ファイルを参照してください。


namespace PCalen
{
    partial class PCalenForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージ リソースが破棄される場合 true、破棄されない場合は false です。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PCalenForm));
            this.btPrevY = new System.Windows.Forms.Button();
            this.btNextY = new System.Windows.Forms.Button();
            this.btPrevM = new System.Windows.Forms.Button();
            this.btNextM = new System.Windows.Forms.Button();
            this.btReset = new System.Windows.Forms.Button();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtMonth = new System.Windows.Forms.TextBox();
            this.btOK = new System.Windows.Forms.Button();
            this.lbSubForm1 = new System.Windows.Forms.Label();
            this.lbVerInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // btPrevY
            //
            this.btPrevY.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btPrevY.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.btPrevY.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btPrevY.Font = new System.Drawing.Font("MS UI Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btPrevY.Location = new System.Drawing.Point(42, 15);
            this.btPrevY.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btPrevY.Name = "btPrevY";
            this.btPrevY.Size = new System.Drawing.Size(31, 30);
            this.btPrevY.TabIndex = 0;
            this.btPrevY.Text = "<<";
            this.btPrevY.UseVisualStyleBackColor = false;
            this.btPrevY.Click += new System.EventHandler(this.btPrevY_Click);
            //
            // btNextY
            //
            this.btNextY.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btNextY.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btNextY.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btNextY.Font = new System.Drawing.Font("MS UI Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btNextY.Location = new System.Drawing.Point(144, 15);
            this.btNextY.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btNextY.Name = "btNextY";
            this.btNextY.Size = new System.Drawing.Size(31, 30);
            this.btNextY.TabIndex = 1;
            this.btNextY.Text = ">>";
            this.btNextY.UseVisualStyleBackColor = false;
            this.btNextY.Click += new System.EventHandler(this.btNextY_Click);
            //
            // btPrevM
            //
            this.btPrevM.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btPrevM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btPrevM.Font = new System.Drawing.Font("MS UI Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btPrevM.Location = new System.Drawing.Point(199, 15);
            this.btPrevM.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btPrevM.Name = "btPrevM";
            this.btPrevM.Size = new System.Drawing.Size(31, 30);
            this.btPrevM.TabIndex = 2;
            this.btPrevM.Text = "<<";
            this.btPrevM.UseVisualStyleBackColor = false;
            this.btPrevM.Click += new System.EventHandler(this.btPrevM_Click);
            //
            // btNextM
            //
            this.btNextM.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btNextM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btNextM.Font = new System.Drawing.Font("MS UI Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btNextM.Location = new System.Drawing.Point(273, 15);
            this.btNextM.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btNextM.Name = "btNextM";
            this.btNextM.Size = new System.Drawing.Size(31, 30);
            this.btNextM.TabIndex = 3;
            this.btNextM.Text = ">>";
            this.btNextM.UseVisualStyleBackColor = false;
            this.btNextM.Click += new System.EventHandler(this.btNextM_Click);
            //
            // btReset
            //
            this.btReset.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btReset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btReset.Location = new System.Drawing.Point(337, 15);
            this.btReset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btReset.Name = "btReset";
            this.btReset.Size = new System.Drawing.Size(79, 30);
            this.btReset.TabIndex = 4;
            this.btReset.Text = "reset";
            this.btReset.UseVisualStyleBackColor = false;
            this.btReset.Click += new System.EventHandler(this.btReset_Click);
            //
            // txtYear
            //
            this.txtYear.BackColor = System.Drawing.SystemColors.Control;
            this.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtYear.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtYear.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.txtYear.Location = new System.Drawing.Point(82, 18);
            this.txtYear.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.txtYear.MaxLength = 4;
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(53, 23);
            this.txtYear.TabIndex = 5;
            this.txtYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtYear.Enter += new System.EventHandler(this.txtYear_Enter);
            this.txtYear.Leave += new System.EventHandler(this.txtYear_Leave);
            this.txtYear.MouseEnter += new System.EventHandler(this.txtYear_MouseEnter);
            this.txtYear.MouseLeave += new System.EventHandler(this.txtYear_MouseLeave);
            this.txtYear.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtYear_PreviewKeyDown);
            //
            // txtMonth
            //
            this.txtMonth.BackColor = System.Drawing.SystemColors.Control;
            this.txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMonth.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtMonth.Location = new System.Drawing.Point(238, 18);
            this.txtMonth.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMonth.MaxLength = 2;
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.Size = new System.Drawing.Size(26, 23);
            this.txtMonth.TabIndex = 6;
            this.txtMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMonth.Enter += new System.EventHandler(this.txtMonth_Enter);
            this.txtMonth.Leave += new System.EventHandler(this.txtMonth_Leave);
            this.txtMonth.MouseEnter += new System.EventHandler(this.txtMonth_MouseEnter);
            this.txtMonth.MouseLeave += new System.EventHandler(this.txtMonth_MouseLeave);
            this.txtMonth.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtMonth_PreviewKeyDown);
            //
            // btOK
            //
            this.btOK.Location = new System.Drawing.Point(739, 13);
            this.btOK.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(33, 32);
            this.btOK.TabIndex = 7;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Visible = false;
            //
            // lbSubForm1
            //
            this.lbSubForm1.AutoSize = true;
            this.lbSubForm1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbSubForm1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbSubForm1.Location = new System.Drawing.Point(531, 26);
            this.lbSubForm1.Name = "lbSubForm1";
            this.lbSubForm1.Size = new System.Drawing.Size(86, 17);
            this.lbSubForm1.TabIndex = 10;
            this.lbSubForm1.Text = "年単位メモ編集";
            this.lbSubForm1.Click += new System.EventHandler(this.lbSubForm1_Click);
            //
            // lbVerInfo
            //
            this.lbVerInfo.AutoSize = true;
            this.lbVerInfo.BackColor = System.Drawing.SystemColors.Control;
            this.lbVerInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbVerInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbVerInfo.Location = new System.Drawing.Point(660, 28);
            this.lbVerInfo.Name = "lbVerInfo";
            this.lbVerInfo.Size = new System.Drawing.Size(78, 17);
            this.lbVerInfo.TabIndex = 11;
            this.lbVerInfo.Text = "バージョン情報";
            this.lbVerInfo.Click += new System.EventHandler(this.lbVerInfo_Click);
            //
            // PCalenForm
            //
            this.AcceptButton = this.btOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(784, 641);
            this.Controls.Add(this.lbVerInfo);
            this.Controls.Add(this.lbSubForm1);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.txtMonth);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.btReset);
            this.Controls.Add(this.btNextM);
            this.Controls.Add(this.btPrevM);
            this.Controls.Add(this.btNextY);
            this.Controls.Add(this.btPrevY);
            this.Font = new System.Drawing.Font("Meiryo UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "PCalenForm";
            this.Text = "PCalen";
            this.Load += new System.EventHandler(this.PCalenForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btPrevY;
        private System.Windows.Forms.Button btNextY;
        private System.Windows.Forms.Button btPrevM;
        private System.Windows.Forms.Button btNextM;
        private System.Windows.Forms.Button btReset;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.Label lbSubForm1;
        private System.Windows.Forms.Label lbVerInfo;
    }
}

