namespace Nhom02_CircleK_DA01
{
	partial class FormAccountManagement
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAccountManagement));
			label1 = new Label();
			linkLabel1 = new LinkLabel();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			label5 = new Label();
			label6 = new Label();
			panel1 = new Panel();
			linkLabel2 = new LinkLabel();
			pictureBox1 = new PictureBox();
			txtTenDangNhap = new TextBox();
			txtDiaChi = new TextBox();
			txtSoDienThoai = new TextBox();
			txtNgaySinh = new TextBox();
			txtMaDangNhap = new TextBox();
			label7 = new Label();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			label1.Location = new Point(458, 95);
			label1.Name = "label1";
			label1.Size = new Size(126, 20);
			label1.TabIndex = 0;
			label1.Text = "Mã đăng nhập";
			// 
			// linkLabel1
			// 
			linkLabel1.AutoSize = true;
			linkLabel1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			linkLabel1.Location = new Point(826, 374);
			linkLabel1.Name = "linkLabel1";
			linkLabel1.Size = new Size(151, 20);
			linkLabel1.TabIndex = 1;
			linkLabel1.TabStop = true;
			linkLabel1.Text = "Forgot Password";
			linkLabel1.LinkClicked += linkLabel1_LinkClicked;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			label2.Location = new Point(456, 147);
			label2.Name = "label2";
			label2.Size = new Size(132, 20);
			label2.TabIndex = 2;
			label2.Text = "Tên đăng nhập";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			label3.Location = new Point(458, 195);
			label3.Name = "label3";
			label3.Size = new Size(92, 20);
			label3.TabIndex = 3;
			label3.Text = "Ngày sinh";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			label4.Location = new Point(458, 250);
			label4.Name = "label4";
			label4.Size = new Size(119, 20);
			label4.TabIndex = 4;
			label4.Text = "Số điện thoại";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			label5.Location = new Point(619, 374);
			label5.Name = "label5";
			label5.Size = new Size(201, 20);
			label5.TabIndex = 5;
			label5.Text = "Change password here";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			label6.Location = new Point(458, 304);
			label6.Name = "label6";
			label6.Size = new Size(68, 20);
			label6.TabIndex = 6;
			label6.Text = "Địa chỉ";
			// 
			// panel1
			// 
			panel1.BackColor = Color.LightSkyBlue;
			panel1.Controls.Add(linkLabel2);
			panel1.Controls.Add(pictureBox1);
			panel1.Controls.Add(txtTenDangNhap);
			panel1.Controls.Add(txtDiaChi);
			panel1.Controls.Add(txtSoDienThoai);
			panel1.Controls.Add(txtNgaySinh);
			panel1.Controls.Add(txtMaDangNhap);
			panel1.Controls.Add(label7);
			panel1.Controls.Add(label4);
			panel1.Controls.Add(label6);
			panel1.Controls.Add(label1);
			panel1.Controls.Add(label5);
			panel1.Controls.Add(linkLabel1);
			panel1.Controls.Add(label2);
			panel1.Controls.Add(label3);
			panel1.Location = new Point(12, 12);
			panel1.Name = "panel1";
			panel1.Size = new Size(1183, 418);
			panel1.TabIndex = 7;
			// 
			// linkLabel2
			// 
			linkLabel2.AutoSize = true;
			linkLabel2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			linkLabel2.LinkColor = Color.Red;
			linkLabel2.Location = new Point(1024, 371);
			linkLabel2.Name = "linkLabel2";
			linkLabel2.Size = new Size(67, 23);
			linkLabel2.TabIndex = 14;
			linkLabel2.TabStop = true;
			linkLabel2.Text = "Logout";
			linkLabel2.LinkClicked += linkLabel2_LinkClicked;
			// 
			// pictureBox1
			// 
			pictureBox1.Dock = DockStyle.Left;
			pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
			pictureBox1.Location = new Point(0, 0);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(386, 418);
			pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			pictureBox1.TabIndex = 13;
			pictureBox1.TabStop = false;
			// 
			// txtTenDangNhap
			// 
			txtTenDangNhap.Enabled = false;
			txtTenDangNhap.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			txtTenDangNhap.Location = new Point(621, 144);
			txtTenDangNhap.Name = "txtTenDangNhap";
			txtTenDangNhap.ReadOnly = true;
			txtTenDangNhap.Size = new Size(470, 27);
			txtTenDangNhap.TabIndex = 12;
			// 
			// txtDiaChi
			// 
			txtDiaChi.Enabled = false;
			txtDiaChi.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			txtDiaChi.Location = new Point(621, 301);
			txtDiaChi.Name = "txtDiaChi";
			txtDiaChi.ReadOnly = true;
			txtDiaChi.Size = new Size(470, 27);
			txtDiaChi.TabIndex = 11;
			// 
			// txtSoDienThoai
			// 
			txtSoDienThoai.Enabled = false;
			txtSoDienThoai.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			txtSoDienThoai.Location = new Point(621, 247);
			txtSoDienThoai.Name = "txtSoDienThoai";
			txtSoDienThoai.ReadOnly = true;
			txtSoDienThoai.Size = new Size(470, 27);
			txtSoDienThoai.TabIndex = 10;
			// 
			// txtNgaySinh
			// 
			txtNgaySinh.Enabled = false;
			txtNgaySinh.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			txtNgaySinh.Location = new Point(621, 192);
			txtNgaySinh.Name = "txtNgaySinh";
			txtNgaySinh.ReadOnly = true;
			txtNgaySinh.Size = new Size(470, 27);
			txtNgaySinh.TabIndex = 9;
			// 
			// txtMaDangNhap
			// 
			txtMaDangNhap.Enabled = false;
			txtMaDangNhap.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			txtMaDangNhap.Location = new Point(621, 92);
			txtMaDangNhap.Name = "txtMaDangNhap";
			txtMaDangNhap.ReadOnly = true;
			txtMaDangNhap.Size = new Size(470, 27);
			txtMaDangNhap.TabIndex = 8;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label7.ForeColor = Color.White;
			label7.Location = new Point(594, 18);
			label7.Name = "label7";
			label7.Size = new Size(383, 36);
			label7.TabIndex = 7;
			label7.Text = "ACOUNT MANAGEMENT";
			// 
			// FormAccountManagement
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.LightSkyBlue;
			ClientSize = new Size(1207, 442);
			Controls.Add(panel1);
			Name = "FormAccountManagement";
			Text = "FormAccountManagement";
			Load += FormAccountManagement_Load;
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Label label1;
		private LinkLabel linkLabel1;
		private Label label2;
		private Label label3;
		private Label label4;
		private Label label5;
		private Label label6;
		private Panel panel1;
		private Label label7;
		private TextBox txtTenDangNhap;
		private TextBox txtDiaChi;
		private TextBox txtSoDienThoai;
		private TextBox txtNgaySinh;
		private TextBox txtMaDangNhap;
		private PictureBox pictureBox1;
		private LinkLabel linkLabel2;
	}
}