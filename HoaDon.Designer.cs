namespace dua1C_
{
    partial class FormHoaDon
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
			backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
			tabPage1 = new TabPage();
			label7 = new Label();
			label1 = new Label();
			btnThoat = new Button();
			dtpNgayBan = new DateTimePicker();
			btnThem = new Button();
			btnThemMoi = new Button();
			btnXoa = new Button();
			btnSua = new Button();
			dgHoaDon = new DataGridView();
			txtTrangThai = new TextBox();
			txt_IDHTTT = new TextBox();
			txt_IDNhanVien = new TextBox();
			txtMaKhachHang = new TextBox();
			txtMaHoaDon = new TextBox();
			label6 = new Label();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			tabControl1 = new TabControl();
			tabPage1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgHoaDon).BeginInit();
			tabControl1.SuspendLayout();
			SuspendLayout();
			// 
			// tabPage1
			// 
			tabPage1.BackColor = Color.LightSkyBlue;
			tabPage1.Controls.Add(label7);
			tabPage1.Controls.Add(label1);
			tabPage1.Controls.Add(btnThoat);
			tabPage1.Controls.Add(dtpNgayBan);
			tabPage1.Controls.Add(btnThem);
			tabPage1.Controls.Add(btnThemMoi);
			tabPage1.Controls.Add(btnXoa);
			tabPage1.Controls.Add(btnSua);
			tabPage1.Controls.Add(dgHoaDon);
			tabPage1.Controls.Add(txtTrangThai);
			tabPage1.Controls.Add(txt_IDHTTT);
			tabPage1.Controls.Add(txt_IDNhanVien);
			tabPage1.Controls.Add(txtMaKhachHang);
			tabPage1.Controls.Add(txtMaHoaDon);
			tabPage1.Controls.Add(label6);
			tabPage1.Controls.Add(label5);
			tabPage1.Controls.Add(label4);
			tabPage1.Controls.Add(label3);
			tabPage1.Controls.Add(label2);
			tabPage1.Location = new Point(4, 29);
			tabPage1.Margin = new Padding(3, 4, 3, 4);
			tabPage1.Name = "tabPage1";
			tabPage1.Padding = new Padding(3, 4, 3, 4);
			tabPage1.Size = new Size(949, 671);
			tabPage1.TabIndex = 0;
			tabPage1.Text = "Hóa Đơn";
			tabPage1.Click += tabPage1_Click;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label7.ForeColor = Color.Black;
			label7.Location = new Point(617, 229);
			label7.Name = "label7";
			label7.Size = new Size(74, 16);
			label7.TabIndex = 9;
			label7.Text = "Ngày bán";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Microsoft Tai Le", 25.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.Black;
			label1.Location = new Point(381, 20);
			label1.Name = "label1";
			label1.Size = new Size(201, 55);
			label1.TabIndex = 8;
			label1.Text = "Hóa Đơn";
			// 
			// btnThoat
			// 
			btnThoat.BackColor = SystemColors.Highlight;
			btnThoat.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThoat.ForeColor = SystemColors.ButtonHighlight;
			btnThoat.Location = new Point(717, 539);
			btnThoat.Margin = new Padding(3, 4, 3, 4);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(81, 79);
			btnThoat.TabIndex = 7;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = false;
			btnThoat.Click += btnThoat_Click;
			// 
			// dtpNgayBan
			// 
			dtpNgayBan.CalendarTitleForeColor = Color.Transparent;
			dtpNgayBan.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			dtpNgayBan.Location = new Point(620, 252);
			dtpNgayBan.Margin = new Padding(3, 4, 3, 4);
			dtpNgayBan.Name = "dtpNgayBan";
			dtpNgayBan.Size = new Size(178, 22);
			dtpNgayBan.TabIndex = 6;
			// 
			// btnThem
			// 
			btnThem.BackColor = SystemColors.Highlight;
			btnThem.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThem.ForeColor = SystemColors.ButtonFace;
			btnThem.Location = new Point(136, 542);
			btnThem.Margin = new Padding(3, 4, 3, 4);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(81, 79);
			btnThem.TabIndex = 5;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = false;
			btnThem.Click += btnThem_Click;
			// 
			// btnThemMoi
			// 
			btnThemMoi.BackColor = SystemColors.Highlight;
			btnThemMoi.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThemMoi.ForeColor = SystemColors.ButtonHighlight;
			btnThemMoi.Location = new Point(564, 539);
			btnThemMoi.Margin = new Padding(3, 4, 3, 4);
			btnThemMoi.Name = "btnThemMoi";
			btnThemMoi.Size = new Size(81, 82);
			btnThemMoi.TabIndex = 5;
			btnThemMoi.Text = "Mới";
			btnThemMoi.UseVisualStyleBackColor = false;
			btnThemMoi.Click += btnThemMoi_Click;
			// 
			// btnXoa
			// 
			btnXoa.BackColor = SystemColors.Highlight;
			btnXoa.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnXoa.ForeColor = SystemColors.ButtonFace;
			btnXoa.Location = new Point(421, 539);
			btnXoa.Margin = new Padding(3, 4, 3, 4);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(81, 82);
			btnXoa.TabIndex = 5;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = false;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnSua
			// 
			btnSua.BackColor = SystemColors.Highlight;
			btnSua.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnSua.ForeColor = SystemColors.ButtonFace;
			btnSua.Location = new Point(278, 539);
			btnSua.Margin = new Padding(3, 4, 3, 4);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(81, 82);
			btnSua.TabIndex = 5;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = false;
			btnSua.Click += btnSua_Click;
			// 
			// dgHoaDon
			// 
			dgHoaDon.BackgroundColor = Color.Azure;
			dgHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgHoaDon.Location = new Point(136, 331);
			dgHoaDon.Margin = new Padding(3, 4, 3, 4);
			dgHoaDon.Name = "dgHoaDon";
			dgHoaDon.RowHeadersWidth = 51;
			dgHoaDon.RowTemplate.Height = 24;
			dgHoaDon.Size = new Size(662, 182);
			dgHoaDon.TabIndex = 4;
			dgHoaDon.CellClick += dgHoaDon_CellClick;
			// 
			// txtTrangThai
			// 
			txtTrangThai.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtTrangThai.Location = new Point(391, 252);
			txtTrangThai.Margin = new Padding(3, 4, 3, 4);
			txtTrangThai.Name = "txtTrangThai";
			txtTrangThai.Size = new Size(178, 22);
			txtTrangThai.TabIndex = 2;
			// 
			// txt_IDHTTT
			// 
			txt_IDHTTT.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txt_IDHTTT.Location = new Point(150, 252);
			txt_IDHTTT.Margin = new Padding(3, 4, 3, 4);
			txt_IDHTTT.Name = "txt_IDHTTT";
			txt_IDHTTT.Size = new Size(178, 22);
			txt_IDHTTT.TabIndex = 2;
			// 
			// txt_IDNhanVien
			// 
			txt_IDNhanVien.BackColor = SystemColors.HighlightText;
			txt_IDNhanVien.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txt_IDNhanVien.Location = new Point(620, 151);
			txt_IDNhanVien.Margin = new Padding(3, 4, 3, 4);
			txt_IDNhanVien.Name = "txt_IDNhanVien";
			txt_IDNhanVien.Size = new Size(178, 22);
			txt_IDNhanVien.TabIndex = 2;
			// 
			// txtMaKhachHang
			// 
			txtMaKhachHang.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtMaKhachHang.Location = new Point(391, 151);
			txtMaKhachHang.Margin = new Padding(3, 4, 3, 4);
			txtMaKhachHang.Name = "txtMaKhachHang";
			txtMaKhachHang.Size = new Size(178, 22);
			txtMaKhachHang.TabIndex = 2;
			// 
			// txtMaHoaDon
			// 
			txtMaHoaDon.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtMaHoaDon.Location = new Point(150, 151);
			txtMaHoaDon.Margin = new Padding(3, 4, 3, 4);
			txtMaHoaDon.Name = "txtMaHoaDon";
			txtMaHoaDon.Size = new Size(178, 22);
			txtMaHoaDon.TabIndex = 2;
			txtMaHoaDon.TextChanged += txtMaHoaDon_TextChanged;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label6.ForeColor = Color.Black;
			label6.Location = new Point(388, 229);
			label6.Name = "label6";
			label6.Size = new Size(83, 16);
			label6.TabIndex = 1;
			label6.Text = "Trang Thái";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label5.ForeColor = Color.Black;
			label5.Location = new Point(147, 229);
			label5.Name = "label5";
			label5.Size = new Size(182, 16);
			label5.TabIndex = 1;
			label5.Text = "ID Hình Thức Thanh Toán";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.Black;
			label4.Location = new Point(617, 128);
			label4.Name = "label4";
			label4.Size = new Size(97, 16);
			label4.TabIndex = 1;
			label4.Text = "ID Nhân Viên";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label3.ForeColor = Color.Black;
			label3.Location = new Point(388, 128);
			label3.Name = "label3";
			label3.Size = new Size(115, 16);
			label3.TabIndex = 1;
			label3.Text = "Mã Khách Hàng";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.Black;
			label2.Location = new Point(147, 128);
			label2.Name = "label2";
			label2.Size = new Size(96, 16);
			label2.TabIndex = 1;
			label2.Text = "Mã Hóa Đơn ";
			// 
			// tabControl1
			// 
			tabControl1.Controls.Add(tabPage1);
			tabControl1.Location = new Point(24, 15);
			tabControl1.Margin = new Padding(3, 4, 3, 4);
			tabControl1.Name = "tabControl1";
			tabControl1.SelectedIndex = 0;
			tabControl1.Size = new Size(957, 704);
			tabControl1.TabIndex = 0;
			// 
			// FormHoaDon
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.GradientActiveCaption;
			ClientSize = new Size(1145, 824);
			Controls.Add(tabControl1);
			Margin = new Padding(3, 4, 3, 4);
			Name = "FormHoaDon";
			Text = "Hóa Đơn";
			Load += Form1_Load;
			tabPage1.ResumeLayout(false);
			tabPage1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgHoaDon).EndInit();
			tabControl1.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion
		private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.DateTimePicker dtpNgayBan;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.DataGridView dgHoaDon;
        private System.Windows.Forms.TextBox txtTrangThai;
        private System.Windows.Forms.TextBox txt_IDHTTT;
        private System.Windows.Forms.TextBox txt_IDNhanVien;
        private System.Windows.Forms.TextBox txtMaKhachHang;
        private System.Windows.Forms.TextBox txtMaHoaDon;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
    }
}

