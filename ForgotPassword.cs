using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;

namespace Nhom02_CircleK_DA01
{
	public partial class FormForgotPassword : Form
	{
		public FormForgotPassword()
		{
			InitializeComponent();
			this.FormBorderStyle = FormBorderStyle.None;
		}

		private void ForgotPassword_Load(object sender, EventArgs e)
		{

		}

		private void btnReset_Click(object sender, EventArgs e)
		{
			string name = txtNameFGPW.Text.Trim();
			string phone = txtPhoneNumberFGPW.Text.Trim();
			string newPassword = txtNewPasswordFGPW.Text;
			string confirmPassword = txtConfirmPasswordFGPW.Text;

			if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone) ||
				string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
			{
				MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (newPassword != confirmPassword)
			{
				MessageBox.Show("Mật khẩu xác nhận không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string connStr = "Server=DESKTOP-G3T8RP4\\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();

				// Kiểm tra thông tin người dùng
				string checkQuery = "SELECT COUNT(*) FROM NhanVien WHERE TenNhanVien = @name AND SoDienThoai = @phone";
				using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
				{
					cmd.Parameters.AddWithValue("@name", name);
					cmd.Parameters.AddWithValue("@phone", phone);

					int userExists = (int)cmd.ExecuteScalar();

					if (userExists == 0)
					{
						MessageBox.Show("Không tìm thấy người dùng với thông tin đã nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}
				}

				// Cập nhật mật khẩu mới
				string updateQuery = "UPDATE NhanVien SET Password = @newPass WHERE TenNhanVien = @name AND SoDienThoai = @phone";
				using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
				{
					cmd.Parameters.AddWithValue("@newPass", newPassword); // Nếu có mã hóa, hãy hash trước khi lưu
					cmd.Parameters.AddWithValue("@name", name);
					cmd.Parameters.AddWithValue("@phone", phone);

					cmd.ExecuteNonQuery();
					MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}

			// Quay lại form đăng nhập
			FormLogin loginForm = new FormLogin();
			loginForm.Show();
			this.Hide();
		}

		private void btnExitFGPW_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
