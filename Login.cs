using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using Nhom02_CircleK_DA01.Models;

namespace Nhom02_CircleK_DA01
{
	public partial class FormLogin : Form
	{
		public FormLogin()
		{
			InitializeComponent();
			this.FormBorderStyle = FormBorderStyle.None;
		}

		string connectionString = "Server=DESKTOP-G3T8RP4\\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

		private void textBox2_TextChanged(object sender, EventArgs e)
		{

		}

		private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			FormRegister registerForm = new FormRegister();
			registerForm.Show();
			FormLogin loginForm = new FormLogin();
			this.Hide();
		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			FormForgotPassword forgotPasswordForm = new FormForgotPassword();
			forgotPasswordForm.Show();
		}

		private void btnLogin_Click_1(object sender, EventArgs e)
		{
			string loginName = txtLoginName.Text.Trim();
			string password = txtPasswordLogin.Text.Trim();

			if (string.IsNullOrEmpty(loginName) || string.IsNullOrEmpty(password))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo");
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				try
				{
					conn.Open();
					string query = "SELECT COUNT(*) FROM NhanVien WHERE TenNhanVien = @LoginName AND Password = @Password";
					SqlCommand cmd = new SqlCommand(query, conn);
					cmd.Parameters.AddWithValue("@LoginName", loginName);
					cmd.Parameters.AddWithValue("@Password", password);

					int count = (int)cmd.ExecuteScalar();

					// 🔥 Lấy thông tin nhân viên nếu count == 1
					string detailQuery = "SELECT * FROM NhanVien WHERE TenNhanVien = @LoginName AND Password = @Password";
					SqlCommand detailCmd = new SqlCommand(detailQuery, conn);
					detailCmd.Parameters.AddWithValue("@LoginName", loginName);
					detailCmd.Parameters.AddWithValue("@Password", password);
					SqlDataReader reader = detailCmd.ExecuteReader();

					if (count == 1)
					{
						// 🔥 Đọc dữ liệu nhân viên
						if (reader.Read())
						{
							NhanVien nv = new NhanVien()
							{
								IdNhanVien = Convert.ToInt32(reader["ID_NhanVien"]),
								TenNhanVien = reader["TenNhanVien"].ToString(),
								NgaySinh = Convert.ToDateTime(reader["NgaySinh"]),
								SoDienThoai = reader["SoDienThoai"].ToString(),
								DiaChi = reader["DiaChi"].ToString(),
							};

							Session.CurrentNhanVien = nv; // Lưu vào Session
						}
						reader.Close();

						MessageBox.Show("Đăng nhập thành công!", "Thông báo");

						// Mở Form ChaoKhach
						FormHelloGuests chao = new FormHelloGuests();
						chao.Show();
						this.Hide();

						// Đợi 2 giây sau đó mở form Menu
						System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
						timer.Interval = 2000;
						timer.Tick += (s, args) =>
						{
							timer.Stop();
							FormHome menu = new FormHome();
							menu.Show();
							chao.Hide();
						};
						timer.Start();
					}
					else
					{
						MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi");
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi kết nối: " + ex.Message);
				}
			}

		}

		private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			DialogResult result = MessageBox.Show(
				"Bạn chắc chắn muốn thoát khỏi ứng dụng?",
				"Xác nhận thoát",
				MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question
			);

			if (result == DialogResult.OK)
			{
				Application.Exit(); // Thoát ứng dụng nếu chọn OK
			}
		}
	}
}
