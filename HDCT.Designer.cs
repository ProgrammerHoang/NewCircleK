namespace dua1C_
{
    partial class FormHoaDonChiTiet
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
			panel1 = new Panel();
			dgHDCT = new DataGridView();
			btnMoi = new Button();
			btnXoaCT = new Button();
			btnSuaCT = new Button();
			btnThemCT = new Button();
			txtGiaBan = new TextBox();
			txtSoLuong = new TextBox();
			txt_IDSanPham = new TextBox();
			txtMaHDCT = new TextBox();
			label11 = new Label();
			label1 = new Label();
			label10 = new Label();
			label9 = new Label();
			label8 = new Label();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgHDCT).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.BackColor = Color.LightSkyBlue;
			panel1.Controls.Add(dgHDCT);
			panel1.Controls.Add(btnMoi);
			panel1.Controls.Add(btnXoaCT);
			panel1.Controls.Add(btnSuaCT);
			panel1.Controls.Add(btnThemCT);
			panel1.Controls.Add(txtGiaBan);
			panel1.Controls.Add(txtSoLuong);
			panel1.Controls.Add(txt_IDSanPham);
			panel1.Controls.Add(txtMaHDCT);
			panel1.Controls.Add(label11);
			panel1.Controls.Add(label1);
			panel1.Controls.Add(label10);
			panel1.Controls.Add(label9);
			panel1.Controls.Add(label8);
			panel1.Location = new Point(57, 15);
			panel1.Margin = new Padding(3, 4, 3, 4);
			panel1.Name = "panel1";
			panel1.Size = new Size(834, 664);
			panel1.TabIndex = 0;
			// 
			// dgHDCT
			// 
			dgHDCT.AllowUserToAddRows = false;
			dgHDCT.AllowUserToDeleteRows = false;
			dgHDCT.AllowUserToResizeColumns = false;
			dgHDCT.AllowUserToResizeRows = false;
			dgHDCT.BackgroundColor = SystemColors.ButtonFace;
			dgHDCT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgHDCT.Location = new Point(110, 344);
			dgHDCT.Margin = new Padding(3, 4, 3, 4);
			dgHDCT.Name = "dgHDCT";
			dgHDCT.ReadOnly = true;
			dgHDCT.RowHeadersWidth = 51;
			dgHDCT.RowTemplate.Height = 24;
			dgHDCT.Size = new Size(617, 194);
			dgHDCT.TabIndex = 17;
			dgHDCT.CellClick += dgHDCT_CellClick;
			dgHDCT.CellContentClick += dgHDCT_CellContentClick;
			// 
			// btnMoi
			// 
			btnMoi.BackColor = SystemColors.MenuHighlight;
			btnMoi.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnMoi.ForeColor = SystemColors.ButtonHighlight;
			btnMoi.Location = new Point(96, 558);
			btnMoi.Margin = new Padding(3, 4, 3, 4);
			btnMoi.Name = "btnMoi";
			btnMoi.Size = new Size(90, 72);
			btnMoi.TabIndex = 13;
			btnMoi.Text = "Mới";
			btnMoi.UseVisualStyleBackColor = false;
			btnMoi.Click += btnMoi_Click;
			// 
			// btnXoaCT
			// 
			btnXoaCT.BackColor = SystemColors.MenuHighlight;
			btnXoaCT.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnXoaCT.ForeColor = SystemColors.ButtonHighlight;
			btnXoaCT.Location = new Point(623, 558);
			btnXoaCT.Margin = new Padding(3, 4, 3, 4);
			btnXoaCT.Name = "btnXoaCT";
			btnXoaCT.Size = new Size(90, 72);
			btnXoaCT.TabIndex = 14;
			btnXoaCT.Text = "xóa";
			btnXoaCT.UseVisualStyleBackColor = false;
			btnXoaCT.Click += btnXoaCT_Click;
			// 
			// btnSuaCT
			// 
			btnSuaCT.BackColor = SystemColors.MenuHighlight;
			btnSuaCT.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnSuaCT.ForeColor = SystemColors.ButtonHighlight;
			btnSuaCT.Location = new Point(455, 558);
			btnSuaCT.Margin = new Padding(3, 4, 3, 4);
			btnSuaCT.Name = "btnSuaCT";
			btnSuaCT.Size = new Size(90, 72);
			btnSuaCT.TabIndex = 15;
			btnSuaCT.Text = "Sửa";
			btnSuaCT.UseVisualStyleBackColor = false;
			btnSuaCT.Click += btnSuaCT_Click;
			// 
			// btnThemCT
			// 
			btnThemCT.BackColor = SystemColors.MenuHighlight;
			btnThemCT.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThemCT.ForeColor = SystemColors.ButtonHighlight;
			btnThemCT.Location = new Point(274, 558);
			btnThemCT.Margin = new Padding(3, 4, 3, 4);
			btnThemCT.Name = "btnThemCT";
			btnThemCT.Size = new Size(90, 72);
			btnThemCT.TabIndex = 16;
			btnThemCT.Text = "Thêm";
			btnThemCT.UseVisualStyleBackColor = false;
			btnThemCT.Click += btnThemCT_Click;
			btnThemCT.MouseCaptureChanged += btnThemCT_MouseCaptureChanged;
			// 
			// txtGiaBan
			// 
			txtGiaBan.Location = new Point(529, 234);
			txtGiaBan.Margin = new Padding(3, 4, 3, 4);
			txtGiaBan.Name = "txtGiaBan";
			txtGiaBan.Size = new Size(184, 27);
			txtGiaBan.TabIndex = 9;
			// 
			// txtSoLuong
			// 
			txtSoLuong.Location = new Point(529, 164);
			txtSoLuong.Margin = new Padding(3, 4, 3, 4);
			txtSoLuong.Name = "txtSoLuong";
			txtSoLuong.Size = new Size(184, 27);
			txtSoLuong.TabIndex = 10;
			// 
			// txt_IDSanPham
			// 
			txt_IDSanPham.Location = new Point(198, 238);
			txt_IDSanPham.Margin = new Padding(3, 4, 3, 4);
			txt_IDSanPham.Name = "txt_IDSanPham";
			txt_IDSanPham.Size = new Size(180, 27);
			txt_IDSanPham.TabIndex = 11;
			// 
			// txtMaHDCT
			// 
			txtMaHDCT.Location = new Point(198, 166);
			txtMaHDCT.Margin = new Padding(3, 4, 3, 4);
			txtMaHDCT.Name = "txtMaHDCT";
			txtMaHDCT.Size = new Size(180, 27);
			txtMaHDCT.TabIndex = 12;
			txtMaHDCT.TextChanged += txtMaHDCT_TextChanged;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label11.ForeColor = Color.Black;
			label11.Location = new Point(426, 241);
			label11.Name = "label11";
			label11.Size = new Size(62, 16);
			label11.TabIndex = 4;
			label11.Text = "Giá Bán";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Microsoft Sans Serif", 25.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.Black;
			label1.Location = new Point(244, 25);
			label1.Name = "label1";
			label1.Size = new Size(366, 51);
			label1.TabIndex = 5;
			label1.Text = "Hóa Đơn Chi Tiết";
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label10.ForeColor = Color.Black;
			label10.Location = new Point(426, 171);
			label10.Name = "label10";
			label10.Size = new Size(68, 16);
			label10.TabIndex = 5;
			label10.Text = "Số lượng";
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label9.ForeColor = Color.Black;
			label9.Location = new Point(95, 238);
			label9.Name = "label9";
			label9.Size = new Size(93, 16);
			label9.TabIndex = 6;
			label9.Text = "ID sản phẩm";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label8.ForeColor = Color.Black;
			label8.Location = new Point(95, 166);
			label8.Name = "label8";
			label8.Size = new Size(92, 16);
			label8.TabIndex = 7;
			label8.Text = "Mã Hóa Đơn";
			// 
			// FormHoaDonChiTiet
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.GradientInactiveCaption;
			ClientSize = new Size(981, 719);
			Controls.Add(panel1);
			Margin = new Padding(3, 4, 3, 4);
			Name = "FormHoaDonChiTiet";
			Text = "Hoa Đơn Chi Tiết";
			Load += Form2_Load;
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgHDCT).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgHDCT;
        private System.Windows.Forms.Button btnMoi;
        private System.Windows.Forms.Button btnXoaCT;
        private System.Windows.Forms.Button btnSuaCT;
        private System.Windows.Forms.Button btnThemCT;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.TextBox txt_IDSanPham;
        private System.Windows.Forms.TextBox txtMaHDCT;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
    }
}