namespace WinFormExportEXCEL
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            button1 = new Button();
            textBox1 = new TextBox();
            button2 = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            txtSearch = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.ButtonFace;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.GridColor = SystemColors.Window;
            dataGridView1.Location = new Point(0, 177);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(1213, 362);
            dataGridView1.TabIndex = 0;
            dataGridView1.RowPostPaint += dataGridView1_RowPostPaint;
            // 
            // button1
            // 
            button1.Location = new Point(836, 119);
            button1.Name = "button1";
            button1.Size = new Size(253, 56);
            button1.TabIndex = 1;
            button1.Text = "导出excel";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Left;
            textBox1.Font = new Font("Microsoft YaHei UI", 13F);
            textBox1.Location = new Point(0, 0);
            textBox1.MaxLength = 4000000;
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(707, 177);
            textBox1.TabIndex = 2;
            textBox1.Text = "SELECT * FROM portal_emr.EMR_BL_BLXG t where blbh=11005172;";
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.System;
            button2.Location = new Point(708, 119);
            button2.Name = "button2";
            button2.Size = new Size(126, 56);
            button2.TabIndex = 3;
            button2.Text = "刷新";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "GB2312", "UTF-8" });
            comboBox1.Location = new Point(786, 0);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 25);
            comboBox1.TabIndex = 4;
            comboBox1.Text = "GB2312";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(715, 5);
            label1.Name = "label1";
            label1.Size = new Size(68, 17);
            label1.TabIndex = 5;
            label1.Text = "字符集编码";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(708, 49);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(493, 64);
            textBox2.TabIndex = 6;
            textBox2.Text = "Data Source=192.168.101.203/GMRMYY;Password=bsoft;User ID=portal_emr;";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(713, 29);
            label2.Name = "label2";
            label2.Size = new Size(104, 17);
            label2.TabIndex = 7;
            label2.Text = "数据库连接字符串";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(786, 181);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(233, 23);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += textBox3_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(727, 184);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 9;
            label3.Text = "关键字";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1213, 539);
            Controls.Add(label3);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "导出excel";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private TextBox textBox1;
        private Button button2;
        private ComboBox comboBox1;
        private Label label1;
        private TextBox textBox2;
        private Label label2;
        private TextBox txtSearch;
        private Label label3;
    }
}
