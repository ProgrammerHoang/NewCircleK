namespace Nhom02_CircleK_DA01
{
	partial class FormGoodsReceipt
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
			label7 = new Label();
			btnDeleteReceipt = new Button();
			btnEditReceipt = new Button();
			btnAdd = new Button();
			label6 = new Label();
			label5 = new Label();
			label4 = new Label();
			dtNgayNhap = new DateTimePicker();
			cbNhanVien = new ComboBox();
			cbSanPham = new ComboBox();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			txtSoLuong = new TextBox();
			txtGiaBan = new TextBox();
			txtMaNhap = new TextBox();
			dgvPhieuNhap = new DataGridView();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			panel1.BackColor = Color.LightSkyBlue;
			panel1.BorderStyle = BorderStyle.Fixed3D;
			panel1.Controls.Add(label7);
			panel1.Controls.Add(btnDeleteReceipt);
			panel1.Controls.Add(btnEditReceipt);
			panel1.Controls.Add(btnAdd);
			panel1.Controls.Add(label6);
			panel1.Controls.Add(label5);
			panel1.Controls.Add(label4);
			panel1.Controls.Add(dtNgayNhap);
			panel1.Controls.Add(cbNhanVien);
			panel1.Controls.Add(cbSanPham);
			panel1.Controls.Add(label3);
			panel1.Controls.Add(label2);
			panel1.Controls.Add(label1);
			panel1.Controls.Add(txtSoLuong);
			panel1.Controls.Add(txtGiaBan);
			panel1.Controls.Add(txtMaNhap);
			panel1.Controls.Add(dgvPhieuNhap);
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(1042, 680);
			panel1.TabIndex = 0;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label7.Location = new Point(409, 28);
			label7.Name = "label7";
			label7.Size = new Size(123, 41);
			label7.TabIndex = 23;
			label7.Text = "Receipt";
			// 
			// btnDeleteReceipt
			// 
			btnDeleteReceipt.BackColor = Color.Red;
			btnDeleteReceipt.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnDeleteReceipt.ForeColor = Color.Transparent;
			btnDeleteReceipt.Location = new Point(679, 321);
			btnDeleteReceipt.Name = "btnDeleteReceipt";
			btnDeleteReceipt.Size = new Size(137, 46);
			btnDeleteReceipt.TabIndex = 22;
			btnDeleteReceipt.Text = "Delete Receipt";
			btnDeleteReceipt.UseVisualStyleBackColor = false;
			btnDeleteReceipt.Click += btnDeleteReceipt_Click;
			// 
			// btnEditReceipt
			// 
			btnEditReceipt.BackColor = Color.Gold;
			btnEditReceipt.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnEditReceipt.ForeColor = Color.Transparent;
			btnEditReceipt.Location = new Point(419, 321);
			btnEditReceipt.Name = "btnEditReceipt";
			btnEditReceipt.Size = new Size(137, 46);
			btnEditReceipt.TabIndex = 21;
			btnEditReceipt.Text = "Edit Receipt";
			btnEditReceipt.UseVisualStyleBackColor = false;
			btnEditReceipt.Click += btnEditReceipt_Click;
			// 
			// btnAdd
			// 
			btnAdd.BackColor = Color.Lime;
			btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnAdd.ForeColor = Color.Transparent;
			btnAdd.Location = new Point(173, 321);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(137, 46);
			btnAdd.TabIndex = 20;
			btnAdd.Text = "Add Receipt";
			btnAdd.UseVisualStyleBackColor = false;
			btnAdd.Click += btnAdd_Click;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label6.Location = new Point(481, 262);
			label6.Name = "label6";
			label6.Size = new Size(97, 23);
			label6.TabIndex = 19;
			label6.Text = "Ngày nhập";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label5.Location = new Point(481, 192);
			label5.Name = "label5";
			label5.Size = new Size(90, 23);
			label5.TabIndex = 18;
			label5.Text = "Nhân viên";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label4.Location = new Point(481, 114);
			label4.Name = "label4";
			label4.Size = new Size(90, 23);
			label4.TabIndex = 17;
			label4.Text = "Sản phẩm";
			// 
			// dtNgayNhap
			// 
			dtNgayNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			dtNgayNhap.Location = new Point(582, 259);
			dtNgayNhap.Name = "dtNgayNhap";
			dtNgayNhap.Size = new Size(366, 30);
			dtNgayNhap.TabIndex = 16;
			// 
			// cbNhanVien
			// 
			cbNhanVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			cbNhanVien.FormattingEnabled = true;
			cbNhanVien.Location = new Point(582, 189);
			cbNhanVien.Name = "cbNhanVien";
			cbNhanVien.Size = new Size(366, 31);
			cbNhanVien.TabIndex = 15;
			// 
			// cbSanPham
			// 
			cbSanPham.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			cbSanPham.FormattingEnabled = true;
			cbSanPham.Location = new Point(582, 111);
			cbSanPham.Name = "cbSanPham";
			cbSanPham.Size = new Size(366, 31);
			cbSanPham.TabIndex = 14;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label3.Location = new Point(32, 262);
			label3.Name = "label3";
			label3.Size = new Size(71, 23);
			label3.TabIndex = 13;
			label3.Text = "Giá bán";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label2.Location = new Point(32, 192);
			label2.Name = "label2";
			label2.Size = new Size(83, 23);
			label2.TabIndex = 12;
			label2.Text = "Số lượng";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label1.Location = new Point(32, 114);
			label1.Name = "label1";
			label1.Size = new Size(80, 23);
			label1.TabIndex = 11;
			label1.Text = "Mã nhập";
			// 
			// txtSoLuong
			// 
			txtSoLuong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txtSoLuong.Location = new Point(131, 189);
			txtSoLuong.Name = "txtSoLuong";
			txtSoLuong.PlaceholderText = "Số lượng";
			txtSoLuong.Size = new Size(314, 30);
			txtSoLuong.TabIndex = 10;
			// 
			// txtGiaBan
			// 
			txtGiaBan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txtGiaBan.Location = new Point(131, 259);
			txtGiaBan.Name = "txtGiaBan";
			txtGiaBan.PlaceholderText = "Giá bán";
			txtGiaBan.Size = new Size(314, 30);
			txtGiaBan.TabIndex = 9;
			// 
			// txtMaNhap
			// 
			txtMaNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txtMaNhap.Location = new Point(131, 111);
			txtMaNhap.Name = "txtMaNhap";
			txtMaNhap.PlaceholderText = "Nhập mã";
			txtMaNhap.Size = new Size(314, 30);
			txtMaNhap.TabIndex = 8;
			// 
			// dgvPhieuNhap
			// 
			dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvPhieuNhap.Location = new Point(-2, 389);
			dgvPhieuNhap.Name = "dgvPhieuNhap";
			dgvPhieuNhap.RowHeadersWidth = 51;
			dgvPhieuNhap.Size = new Size(1037, 289);
			dgvPhieuNhap.TabIndex = 7;
			dgvPhieuNhap.CellContentClick += dgvPhieuNhap_CellContentClick;
			// 
			// FormGoodsReceipt
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1042, 680);
			Controls.Add(panel1);
			Name = "FormGoodsReceipt";
			Text = "Goods_Receipt";
			TopMost = true;
			WindowState = FormWindowState.Maximized;
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel1;
		private ComboBox cbNhanVien;
		private ComboBox cbSanPham;
		private Label label3;
		private Label label2;
		private Label label1;
		private TextBox txtSoLuong;
		private TextBox txtGiaBan;
		private TextBox txtMaNhap;
		private DataGridView dgvPhieuNhap;
		private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
		private Label label6;
		private Label label5;
		private Label label4;
		private DateTimePicker dtNgayNhap;
		private Button btnAdd;
		private Label label7;
		private Button btnDeleteReceipt;
		private Button btnEditReceipt;
	}
}