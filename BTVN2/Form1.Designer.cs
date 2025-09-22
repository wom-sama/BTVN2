namespace BTVN2
{
    partial class Form1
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
            this.DonDatHang = new System.Windows.Forms.RichTextBox();
            this.DS_SanPham = new System.Windows.Forms.ListBox();
            this.TuaDe = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.NhomDS = new System.Windows.Forms.GroupBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.NutAn = new System.Windows.Forms.Button();
            this.NhomDS.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DonDatHang
            // 
            this.DonDatHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DonDatHang.Location = new System.Drawing.Point(404, 119);
            this.DonDatHang.Name = "DonDatHang";
            this.DonDatHang.ReadOnly = true;
            this.DonDatHang.Size = new System.Drawing.Size(363, 268);
            this.DonDatHang.TabIndex = 1;
            this.DonDatHang.Text = "Sau Khi Xác Nhận đơn hàng của bạn sẽ hiện ở đây";
            this.DonDatHang.TextChanged += new System.EventHandler(this.richTextBox2_TextChanged);
            // 
            // DS_SanPham
            // 
            this.DS_SanPham.FormattingEnabled = true;
            this.DS_SanPham.ItemHeight = 16;
            this.DS_SanPham.Items.AddRange(new object[] {
            "Doraemon",
            "Kính Vạn Hoa",
            "HarryPotter",
            "7 viên ngọc rồng",
            "dr.stone",
            "e",
            "ư",
            "ưq",
            "q",
            "ưq",
            "qư"});
            this.DS_SanPham.Location = new System.Drawing.Point(36, 21);
            this.DS_SanPham.Name = "DS_SanPham";
            this.DS_SanPham.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.DS_SanPham.Size = new System.Drawing.Size(120, 84);
            this.DS_SanPham.TabIndex = 2;
            // 
            // TuaDe
            // 
            this.TuaDe.AutoSize = true;
            this.TuaDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TuaDe.Location = new System.Drawing.Point(41, 9);
            this.TuaDe.Name = "TuaDe";
            this.TuaDe.Size = new System.Drawing.Size(241, 38);
            this.TuaDe.TabIndex = 4;
            this.TuaDe.Text = "Form đặt hàng";
            this.TuaDe.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(42, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Khách Hàng";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(42, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Số điện thoại";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(148, 80);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(157, 22);
            this.textBox1.TabIndex = 7;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(148, 119);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(157, 22);
            this.textBox2.TabIndex = 8;
            this.textBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox2_KeyDown);
            this.textBox2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
            this.textBox2.Leave += new System.EventHandler(this.textBox2_Leave);
            // 
            // NhomDS
            // 
            this.NhomDS.Controls.Add(this.DS_SanPham);
            this.NhomDS.Location = new System.Drawing.Point(45, 179);
            this.NhomDS.Name = "NhomDS";
            this.NhomDS.Size = new System.Drawing.Size(200, 114);
            this.NhomDS.TabIndex = 9;
            this.NhomDS.TabStop = false;
            this.NhomDS.Text = "Danh sách sản phẩm";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Location = new System.Drawing.Point(45, 301);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(136, 47);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Phương thức thanh toán";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "ATM",
            "Momo",
            "COD",
            "Thẻ tín dụng/Thẻ ghi nợ"});
            this.comboBox1.Location = new System.Drawing.Point(6, 17);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(45, 375);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(266, 23);
            this.button1.TabIndex = 11;
            this.button1.Text = "Xác nhận đặt hàng";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.button1_MouseClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(399, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 29);
            this.label1.TabIndex = 12;
            this.label1.Text = "Thông tin đơn hàng";
            // 
            // NutAn
            // 
            this.NutAn.AutoSize = true;
            this.NutAn.Enabled = false;
            this.NutAn.Location = new System.Drawing.Point(45, 404);
            this.NutAn.Name = "NutAn";
            this.NutAn.Size = new System.Drawing.Size(266, 26);
            this.NutAn.TabIndex = 13;
            this.NutAn.Text = "Chỉnh Sửa đơn Hàng";
            this.NutAn.UseVisualStyleBackColor = true;
            this.NutAn.Visible = false;
            this.NutAn.MouseClick += new System.Windows.Forms.MouseEventHandler(this.NutAn_MouseClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(791, 450);
            this.Controls.Add(this.NutAn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.NhomDS);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TuaDe);
            this.Controls.Add(this.DonDatHang);
            this.Name = "Form1";
            this.Text = "Chương trình đặt hàng";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.NhomDS.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox DonDatHang;
        private System.Windows.Forms.ListBox DS_SanPham;
        private System.Windows.Forms.Label TuaDe;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.GroupBox NhomDS;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button NutAn;
    }
}

