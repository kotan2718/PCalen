
//* Copyright (c) 2026 Kazuo Kawamura
//*
//* 本ソースコードは MIT License に基づき配布されています。
//*
//* 詳細については LICENSE ファイルを参照してください。


namespace PCalen
{
    partial class MemoEditFormM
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
            if (disposing && (components != null)) {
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
            this.rbModeAdd = new System.Windows.Forms.RadioButton();
            this.rbModeEdit = new System.Windows.Forms.RadioButton();
            this.rbModeDel = new System.Windows.Forms.RadioButton();
            this.gbMode = new System.Windows.Forms.GroupBox();
            this.cbList = new System.Windows.Forms.ComboBox();
            this.tbMemo = new System.Windows.Forms.TextBox();
            this.chbKeika = new System.Windows.Forms.CheckBox();
            this.nudSetMonth = new System.Windows.Forms.NumericUpDown();
            this.lbSetMonth = new System.Windows.Forms.Label();
            this.nudStartYear = new System.Windows.Forms.NumericUpDown();
            this.chbEndYear = new System.Windows.Forms.CheckBox();
            this.nudEndYear = new System.Windows.Forms.NumericUpDown();
            this.lbMemo = new System.Windows.Forms.Label();
            this.btUpdate = new System.Windows.Forms.Button();
            this.lbSetDay = new System.Windows.Forms.Label();
            this.nudSetDay = new System.Windows.Forms.NumericUpDown();
            this.btCansel = new System.Windows.Forms.Button();
            this.btClose = new System.Windows.Forms.Button();
            this.lbStartYear = new System.Windows.Forms.Label();
            this.lbEndYear = new System.Windows.Forms.Label();
            this.lbEndMonth = new System.Windows.Forms.Label();
            this.nudEndMonth = new System.Windows.Forms.NumericUpDown();
            this.chbEndMonth = new System.Windows.Forms.CheckBox();
            this.btEnter = new System.Windows.Forms.Button();
            this.gbMode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSetMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEndYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSetDay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEndMonth)).BeginInit();
            this.SuspendLayout();
            //
            // rbModeAdd
            //
            this.rbModeAdd.AutoSize = true;
            this.rbModeAdd.Location = new System.Drawing.Point(7, 25);
            this.rbModeAdd.Name = "rbModeAdd";
            this.rbModeAdd.Size = new System.Drawing.Size(49, 19);
            this.rbModeAdd.TabIndex = 0;
            this.rbModeAdd.TabStop = true;
            this.rbModeAdd.Text = "追加";
            this.rbModeAdd.UseVisualStyleBackColor = true;
            this.rbModeAdd.CheckedChanged += new System.EventHandler(this.rbModeAdd_CheckedChanged);
            //
            // rbModeEdit
            //
            this.rbModeEdit.AutoSize = true;
            this.rbModeEdit.Location = new System.Drawing.Point(69, 25);
            this.rbModeEdit.Name = "rbModeEdit";
            this.rbModeEdit.Size = new System.Drawing.Size(49, 19);
            this.rbModeEdit.TabIndex = 1;
            this.rbModeEdit.TabStop = true;
            this.rbModeEdit.Text = "変更";
            this.rbModeEdit.UseVisualStyleBackColor = true;
            this.rbModeEdit.CheckedChanged += new System.EventHandler(this.rbModeEdit_CheckedChanged);
            //
            // rbModeDel
            //
            this.rbModeDel.AutoSize = true;
            this.rbModeDel.Location = new System.Drawing.Point(131, 25);
            this.rbModeDel.Name = "rbModeDel";
            this.rbModeDel.Size = new System.Drawing.Size(49, 19);
            this.rbModeDel.TabIndex = 2;
            this.rbModeDel.TabStop = true;
            this.rbModeDel.Text = "削除";
            this.rbModeDel.UseVisualStyleBackColor = true;
            this.rbModeDel.CheckedChanged += new System.EventHandler(this.rbModeDel_CheckedChanged);
            //
            // gbMode
            //
            this.gbMode.Controls.Add(this.rbModeDel);
            this.gbMode.Controls.Add(this.rbModeEdit);
            this.gbMode.Controls.Add(this.rbModeAdd);
            this.gbMode.Location = new System.Drawing.Point(24, 15);
            this.gbMode.Name = "gbMode";
            this.gbMode.Size = new System.Drawing.Size(204, 53);
            this.gbMode.TabIndex = 3;
            this.gbMode.TabStop = false;
            this.gbMode.Text = "編集モード";
            //
            // cbList
            //
            this.cbList.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbList.FormattingEnabled = true;
            this.cbList.Location = new System.Drawing.Point(29, 92);
            this.cbList.Name = "cbList";
            this.cbList.Size = new System.Drawing.Size(444, 23);
            this.cbList.TabIndex = 4;
            this.cbList.SelectedIndexChanged += new System.EventHandler(this.cbList_SelectedIndexChanged);
            //
            // tbMemo
            //
            this.tbMemo.Location = new System.Drawing.Point(70, 381);
            this.tbMemo.Name = "tbMemo";
            this.tbMemo.Size = new System.Drawing.Size(110, 23);
            this.tbMemo.TabIndex = 5;
            //
            // chbKeika
            //
            this.chbKeika.AutoSize = true;
            this.chbKeika.Location = new System.Drawing.Point(34, 138);
            this.chbKeika.Name = "chbKeika";
            this.chbKeika.Size = new System.Drawing.Size(98, 19);
            this.chbKeika.TabIndex = 6;
            this.chbKeika.Text = "経過回数表示";
            this.chbKeika.UseVisualStyleBackColor = true;
            //
            // nudSetMonth
            //
            this.nudSetMonth.Location = new System.Drawing.Point(71, 186);
            this.nudSetMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudSetMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSetMonth.Name = "nudSetMonth";
            this.nudSetMonth.Size = new System.Drawing.Size(51, 23);
            this.nudSetMonth.TabIndex = 7;
            this.nudSetMonth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // lbSetMonth
            //
            this.lbSetMonth.AutoSize = true;
            this.lbSetMonth.Location = new System.Drawing.Point(22, 189);
            this.lbSetMonth.Name = "lbSetMonth";
            this.lbSetMonth.Size = new System.Drawing.Size(43, 15);
            this.lbSetMonth.TabIndex = 8;
            this.lbSetMonth.Text = "開始月";
            //
            // nudStartYear
            //
            this.nudStartYear.Location = new System.Drawing.Point(190, 230);
            this.nudStartYear.Maximum = new decimal(new int[] {
            2037,
            0,
            0,
            0});
            this.nudStartYear.Minimum = new decimal(new int[] {
            1902,
            0,
            0,
            0});
            this.nudStartYear.Name = "nudStartYear";
            this.nudStartYear.Size = new System.Drawing.Size(51, 23);
            this.nudStartYear.TabIndex = 10;
            this.nudStartYear.Value = new decimal(new int[] {
            1902,
            0,
            0,
            0});
            //
            // chbEndYear
            //
            this.chbEndYear.AutoSize = true;
            this.chbEndYear.Location = new System.Drawing.Point(155, 275);
            this.chbEndYear.Name = "chbEndYear";
            this.chbEndYear.Size = new System.Drawing.Size(15, 14);
            this.chbEndYear.TabIndex = 11;
            this.chbEndYear.UseVisualStyleBackColor = true;
            this.chbEndYear.CheckedChanged += new System.EventHandler(this.chbEndYear_CheckedChanged);
            //
            // nudEndYear
            //
            this.nudEndYear.Location = new System.Drawing.Point(190, 271);
            this.nudEndYear.Maximum = new decimal(new int[] {
            2037,
            0,
            0,
            0});
            this.nudEndYear.Minimum = new decimal(new int[] {
            1902,
            0,
            0,
            0});
            this.nudEndYear.Name = "nudEndYear";
            this.nudEndYear.Size = new System.Drawing.Size(51, 23);
            this.nudEndYear.TabIndex = 13;
            this.nudEndYear.Value = new decimal(new int[] {
            1902,
            0,
            0,
            0});
            //
            // lbMemo
            //
            this.lbMemo.AutoSize = true;
            this.lbMemo.Location = new System.Drawing.Point(21, 385);
            this.lbMemo.Name = "lbMemo";
            this.lbMemo.Size = new System.Drawing.Size(24, 15);
            this.lbMemo.TabIndex = 14;
            this.lbMemo.Text = "メモ";
            //
            // btUpdate
            //
            this.btUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btUpdate.Location = new System.Drawing.Point(210, 380);
            this.btUpdate.Name = "btUpdate";
            this.btUpdate.Size = new System.Drawing.Size(75, 23);
            this.btUpdate.TabIndex = 15;
            this.btUpdate.Text = "更新";
            this.btUpdate.UseVisualStyleBackColor = true;
            this.btUpdate.Click += new System.EventHandler(this.btUpdate_Click);
            //
            // lbSetDay
            //
            this.lbSetDay.AutoSize = true;
            this.lbSetDay.Location = new System.Drawing.Point(141, 188);
            this.lbSetDay.Name = "lbSetDay";
            this.lbSetDay.Size = new System.Drawing.Size(43, 15);
            this.lbSetDay.TabIndex = 17;
            this.lbSetDay.Text = "指定日";
            //
            // nudSetDay
            //
            this.nudSetDay.Location = new System.Drawing.Point(190, 186);
            this.nudSetDay.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.nudSetDay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSetDay.Name = "nudSetDay";
            this.nudSetDay.Size = new System.Drawing.Size(51, 23);
            this.nudSetDay.TabIndex = 16;
            this.nudSetDay.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btCansel
            //
            this.btCansel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btCansel.Location = new System.Drawing.Point(305, 380);
            this.btCansel.Name = "btCansel";
            this.btCansel.Size = new System.Drawing.Size(75, 23);
            this.btCansel.TabIndex = 18;
            this.btCansel.Text = "キャンセル";
            this.btCansel.UseVisualStyleBackColor = true;
            this.btCansel.Click += new System.EventHandler(this.btCansel_Click);
            //
            // btClose
            //
            this.btClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btClose.Location = new System.Drawing.Point(398, 380);
            this.btClose.Name = "btClose";
            this.btClose.Size = new System.Drawing.Size(75, 23);
            this.btClose.TabIndex = 19;
            this.btClose.Text = "終了";
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btClose_Click);
            //
            // lbStartYear
            //
            this.lbStartYear.AutoSize = true;
            this.lbStartYear.Location = new System.Drawing.Point(21, 232);
            this.lbStartYear.Name = "lbStartYear";
            this.lbStartYear.Size = new System.Drawing.Size(67, 15);
            this.lbStartYear.TabIndex = 20;
            this.lbStartYear.Text = "表示開始年";
            //
            // lbEndYear
            //
            this.lbEndYear.AutoSize = true;
            this.lbEndYear.Location = new System.Drawing.Point(22, 275);
            this.lbEndYear.Name = "lbEndYear";
            this.lbEndYear.Size = new System.Drawing.Size(67, 15);
            this.lbEndYear.TabIndex = 21;
            this.lbEndYear.Text = "表示終了年";
            //
            // lbEndMonth
            //
            this.lbEndMonth.AutoSize = true;
            this.lbEndMonth.Location = new System.Drawing.Point(21, 317);
            this.lbEndMonth.Name = "lbEndMonth";
            this.lbEndMonth.Size = new System.Drawing.Size(67, 15);
            this.lbEndMonth.TabIndex = 24;
            this.lbEndMonth.Text = "表示終了月";
            //
            // nudEndMonth
            //
            this.nudEndMonth.Location = new System.Drawing.Point(189, 313);
            this.nudEndMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudEndMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudEndMonth.Name = "nudEndMonth";
            this.nudEndMonth.Size = new System.Drawing.Size(51, 23);
            this.nudEndMonth.TabIndex = 23;
            this.nudEndMonth.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            //
            // chbEndMonth
            //
            this.chbEndMonth.AutoSize = true;
            this.chbEndMonth.Location = new System.Drawing.Point(154, 317);
            this.chbEndMonth.Name = "chbEndMonth";
            this.chbEndMonth.Size = new System.Drawing.Size(15, 14);
            this.chbEndMonth.TabIndex = 22;
            this.chbEndMonth.UseVisualStyleBackColor = true;
            //
            // btEnter
            //
            this.btEnter.Location = new System.Drawing.Point(432, 33);
            this.btEnter.Name = "btEnter";
            this.btEnter.Size = new System.Drawing.Size(41, 26);
            this.btEnter.TabIndex = 25;
            this.btEnter.UseVisualStyleBackColor = true;
            this.btEnter.Visible = false;
            //
            // MemoEditFormM
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 423);
            this.Controls.Add(this.btEnter);
            this.Controls.Add(this.lbEndMonth);
            this.Controls.Add(this.nudEndMonth);
            this.Controls.Add(this.chbEndMonth);
            this.Controls.Add(this.lbEndYear);
            this.Controls.Add(this.lbStartYear);
            this.Controls.Add(this.btClose);
            this.Controls.Add(this.btCansel);
            this.Controls.Add(this.lbSetDay);
            this.Controls.Add(this.nudSetDay);
            this.Controls.Add(this.btUpdate);
            this.Controls.Add(this.lbMemo);
            this.Controls.Add(this.nudEndYear);
            this.Controls.Add(this.chbEndYear);
            this.Controls.Add(this.nudStartYear);
            this.Controls.Add(this.lbSetMonth);
            this.Controls.Add(this.nudSetMonth);
            this.Controls.Add(this.chbKeika);
            this.Controls.Add(this.tbMemo);
            this.Controls.Add(this.cbList);
            this.Controls.Add(this.gbMode);
            this.Font = new System.Drawing.Font("Meiryo UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Name = "MemoEditFormM";
            this.Text = "月単位メモ";
            this.Load += new System.EventHandler(this.MemoEditForm_Load);
            this.gbMode.ResumeLayout(false);
            this.gbMode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSetMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEndYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSetDay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEndMonth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbModeAdd;
        private System.Windows.Forms.RadioButton rbModeEdit;
        private System.Windows.Forms.RadioButton rbModeDel;
        private System.Windows.Forms.GroupBox gbMode;
        private System.Windows.Forms.ComboBox cbList;
        private System.Windows.Forms.TextBox tbMemo;
        private System.Windows.Forms.CheckBox chbKeika;
        private System.Windows.Forms.NumericUpDown nudSetMonth;
        private System.Windows.Forms.Label lbSetMonth;
        private System.Windows.Forms.NumericUpDown nudStartYear;
        private System.Windows.Forms.CheckBox chbEndYear;
        private System.Windows.Forms.NumericUpDown nudEndYear;
        private System.Windows.Forms.Label lbMemo;
        private System.Windows.Forms.Button btUpdate;
        private System.Windows.Forms.Label lbSetDay;
        private System.Windows.Forms.NumericUpDown nudSetDay;
        private System.Windows.Forms.Button btCansel;
        private System.Windows.Forms.Button btClose;
        private System.Windows.Forms.Label lbStartYear;
        private System.Windows.Forms.Label lbEndYear;
        private System.Windows.Forms.Label lbEndMonth;
        private System.Windows.Forms.NumericUpDown nudEndMonth;
        private System.Windows.Forms.CheckBox chbEndMonth;
        private System.Windows.Forms.Button btEnter;
    }
}