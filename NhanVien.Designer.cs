namespace ASM22
{
    partial class FormNhanVien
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
			backgroundWorker3 = new System.ComponentModel.BackgroundWorker();
			dgv_NhanVien = new DataGridView();
			btn_QuanLy = new Button();
			txt_TimKiem = new TextBox();
			btn_Xoa = new Button();
			btn_Sua = new Button();
			btn_Them = new Button();
			btn_TimKiem = new Button();
			txt_SoDienThoai = new TextBox();
			txt_TenNhanVien = new TextBox();
			txt_MaNhanVien = new TextBox();
			txt_DiaChi = new TextBox();
			dateTimePicker1 = new DateTimePicker();
			label8 = new Label();
			label9 = new Label();
			label10 = new Label();
			label11 = new Label();
			label13 = new Label();
			label14 = new Label();
			((System.ComponentModel.ISupportInitialize)dgv_NhanVien).BeginInit();
			SuspendLayout();
			// 
			// dgv_NhanVien
			// 
			dgv_NhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgv_NhanVien.Location = new Point(141, 221);
			dgv_NhanVien.Name = "dgv_NhanVien";
			dgv_NhanVien.RowHeadersWidth = 51;
			dgv_NhanVien.Size = new Size(644, 261);
			dgv_NhanVien.TabIndex = 2;
			dgv_NhanVien.CellContentClick += dgv_NhanVien_CellContentClick_1;
			// 
			// btn_QuanLy
			// 
			btn_QuanLy.BackColor = Color.Lime;
			btn_QuanLy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btn_QuanLy.Location = new Point(20, 427);
			btn_QuanLy.Name = "btn_QuanLy";
			btn_QuanLy.Size = new Size(94, 55);
			btn_QuanLy.TabIndex = 17;
			btn_QuanLy.Text = "Khách Hàng";
			btn_QuanLy.UseVisualStyleBackColor = false;
			btn_QuanLy.Click += btn_QuanLy_Click;
			// 
			// txt_TimKiem
			// 
			txt_TimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txt_TimKiem.Location = new Point(540, 173);
			txt_TimKiem.Name = "txt_TimKiem";
			txt_TimKiem.Size = new Size(238, 30);
			txt_TimKiem.TabIndex = 16;
			// 
			// btn_Xoa
			// 
			btn_Xoa.BackColor = Color.Lime;
			btn_Xoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btn_Xoa.Location = new Point(20, 362);
			btn_Xoa.Name = "btn_Xoa";
			btn_Xoa.Size = new Size(94, 48);
			btn_Xoa.TabIndex = 15;
			btn_Xoa.Text = "Xóa";
			btn_Xoa.UseVisualStyleBackColor = false;
			// 
			// btn_Sua
			// 
			btn_Sua.BackColor = Color.Lime;
			btn_Sua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btn_Sua.Location = new Point(20, 287);
			btn_Sua.Name = "btn_Sua";
			btn_Sua.Size = new Size(94, 52);
			btn_Sua.TabIndex = 14;
			btn_Sua.Text = "Sửa";
			btn_Sua.UseVisualStyleBackColor = false;
			// 
			// btn_Them
			// 
			btn_Them.BackColor = Color.Lime;
			btn_Them.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btn_Them.Location = new Point(20, 221);
			btn_Them.Name = "btn_Them";
			btn_Them.Size = new Size(94, 48);
			btn_Them.TabIndex = 13;
			btn_Them.Text = "Thêm ";
			btn_Them.UseVisualStyleBackColor = false;
			// 
			// btn_TimKiem
			// 
			btn_TimKiem.BackColor = Color.Silver;
			btn_TimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btn_TimKiem.Location = new Point(396, 171);
			btn_TimKiem.Name = "btn_TimKiem";
			btn_TimKiem.Size = new Size(97, 29);
			btn_TimKiem.TabIndex = 12;
			btn_TimKiem.Text = "Tìm Kiếm ";
			btn_TimKiem.UseVisualStyleBackColor = false;
			// 
			// txt_SoDienThoai
			// 
			txt_SoDienThoai.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txt_SoDienThoai.Location = new Point(141, 168);
			txt_SoDienThoai.Name = "txt_SoDienThoai";
			txt_SoDienThoai.Size = new Size(178, 30);
			txt_SoDienThoai.TabIndex = 11;
			// 
			// txt_TenNhanVien
			// 
			txt_TenNhanVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txt_TenNhanVien.Location = new Point(141, 125);
			txt_TenNhanVien.Name = "txt_TenNhanVien";
			txt_TenNhanVien.Size = new Size(178, 30);
			txt_TenNhanVien.TabIndex = 10;
			// 
			// txt_MaNhanVien
			// 
			txt_MaNhanVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txt_MaNhanVien.Location = new Point(141, 86);
			txt_MaNhanVien.Name = "txt_MaNhanVien";
			txt_MaNhanVien.Size = new Size(178, 30);
			txt_MaNhanVien.TabIndex = 9;
			// 
			// txt_DiaChi
			// 
			txt_DiaChi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			txt_DiaChi.Location = new Point(540, 132);
			txt_DiaChi.Name = "txt_DiaChi";
			txt_DiaChi.Size = new Size(238, 30);
			txt_DiaChi.TabIndex = 8;
			// 
			// dateTimePicker1
			// 
			dateTimePicker1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			dateTimePicker1.Location = new Point(540, 95);
			dateTimePicker1.Name = "dateTimePicker1";
			dateTimePicker1.Size = new Size(238, 30);
			dateTimePicker1.TabIndex = 7;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label8.Location = new Point(396, 132);
			label8.Name = "label8";
			label8.Size = new Size(73, 23);
			label8.TabIndex = 6;
			label8.Text = "Địa Chỉ ";
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label9.Location = new Point(12, 171);
			label9.Name = "label9";
			label9.Size = new Size(121, 23);
			label9.TabIndex = 5;
			label9.Text = "Số Điện Thoại";
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label10.Location = new Point(396, 89);
			label10.Name = "label10";
			label10.Size = new Size(97, 23);
			label10.TabIndex = 4;
			label10.Text = "Ngày Sinh ";
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label11.Location = new Point(12, 89);
			label11.Name = "label11";
			label11.Size = new Size(127, 23);
			label11.TabIndex = 3;
			label11.Text = "Mã Nhân Viên ";
			// 
			// label13
			// 
			label13.AutoSize = true;
			label13.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label13.Location = new Point(12, 128);
			label13.Name = "label13";
			label13.Size = new Size(93, 23);
			label13.TabIndex = 1;
			label13.Text = "Họ và Tên ";
			// 
			// label14
			// 
			label14.AutoSize = true;
			label14.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label14.ForeColor = Color.Black;
			label14.Location = new Point(229, 9);
			label14.Name = "label14";
			label14.Size = new Size(318, 38);
			label14.TabIndex = 0;
			label14.Text = "Quản Lý Nhân Viên ";
			// 
			// FormNhanVien
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.GradientActiveCaption;
			ClientSize = new Size(790, 488);
			Controls.Add(dgv_NhanVien);
			Controls.Add(txt_TimKiem);
			Controls.Add(btn_QuanLy);
			Controls.Add(btn_TimKiem);
			Controls.Add(btn_Them);
			Controls.Add(label9);
			Controls.Add(label13);
			Controls.Add(txt_SoDienThoai);
			Controls.Add(label11);
			Controls.Add(btn_Sua);
			Controls.Add(txt_TenNhanVien);
			Controls.Add(btn_Xoa);
			Controls.Add(txt_MaNhanVien);
			Controls.Add(label8);
			Controls.Add(label14);
			Controls.Add(dateTimePicker1);
			Controls.Add(label10);
			Controls.Add(txt_DiaChi);
			Name = "FormNhanVien";
			Text = "QuanLy";
			Load += QuanLy_Load;
			((System.ComponentModel.ISupportInitialize)dgv_NhanVien).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion
		private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.ComponentModel.BackgroundWorker backgroundWorker3;
        private DataGridView dgv_NhanVien;
        private TextBox txt_TimKiem;
        private Button btn_Xoa;
        private Button btn_Sua;
        private Button btn_Them;
        private Button btn_TimKiem;
        private TextBox txt_SoDienThoai;
        private TextBox txt_TenNhanVien;
        private TextBox txt_MaNhanVien;
        private TextBox txt_DiaChi;
        private DateTimePicker dateTimePicker1;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label13;
        private Label label14;
        private Button btn_QuanLy;
    }
}