using Nhom02_CircleK_DA01.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom02_CircleK_DA01
{
	public partial class FormAccountManagement : Form
	{
		public FormAccountManagement()
		{
			InitializeComponent();
		}
		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			FormForgotPassword formForgotPassword = new FormForgotPassword();
			formForgotPassword.Show();
		}

		private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			var result = MessageBox.Show("Bạn chắc chắn muốn đăng xuất không?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			// Kiểm tra kết quả chọn của người dùng
			if (result == DialogResult.Yes)
			{
				// Thực hiện đăng xuất, ví dụ: đóng form hiện tại hoặc quay về form login
				FormLogin formLogin = new FormLogin();
				formLogin.Show();
				this.Hide();  // Ẩn form đăng nhập cũ hoặc form hiện tại
			}
			else
			{
				// Nếu chọn No, không làm gì cả, người dùng vẫn ở lại trên form hiện tại
				MessageBox.Show("Bạn đã hủy đăng xuất.");
			}
		}

		private void FormAccountManagement_Load(object sender, EventArgs e)
		{
			var nv = Session.CurrentNhanVien;
			if (nv != null) 
			{
				txtMaDangNhap.Text = nv.IdNhanVien.ToString();
				txtTenDangNhap.Text = nv.TenNhanVien;
				txtNgaySinh.Text = nv.NgaySinh.ToString("dd/MM/yyyy");
				txtSoDienThoai.Text = nv.SoDienThoai;
				txtDiaChi.Text = nv.DiaChi;
			}
		}
	}
}
