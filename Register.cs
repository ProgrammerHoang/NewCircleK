using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace Nhom02_CircleK_DA01
{
	public partial class FormRegister : Form
	{
		public FormRegister()
		{
			InitializeComponent();
			this.FormBorderStyle = FormBorderStyle.None;
		}

		private void btnRegister_Click(object sender, EventArgs e)
		{
			string name = txtNameRegister.Text.Trim();
			DateTime dob = dtpRegister.Value;
			string phone = txtPhoneRegister_KeyPress.Text.Trim();
			string address = txtAddressRegister.Text.Trim();
			string password = txtPasswordRegister.Text;

			// Kiểm tra xem số điện thoại có chứa ký tự không phải số không
			if (!phone.All(char.IsDigit))
			{
				MessageBox.Show("Số điện thoại chỉ được phép chứa các chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (string.IsNullOrWhiteSpace(txtNameRegister.Text) ||
				string.IsNullOrWhiteSpace(txtPhoneRegister_KeyPress.Text) ||
				string.IsNullOrWhiteSpace(txtAddressRegister.Text) ||
				//string.IsNullOrWhiteSpace(txtPasswordRegister.Text) ||
				!chkAgree.Checked)
			{
				MessageBox.Show("Vui lòng điền đầy đủ thông tin và đồng ý với điều khoản!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string passwordHash = HashPassword(password); // Mã hóa mật khẩu

			SaveToDatabase(name, dob, phone, address, passwordHash);

			FormLogin formLogin = new FormLogin();
			formLogin.Show();
			this.Hide();
		}

		private string HashPassword(string password)
		{
			using (SHA256 sha256 = SHA256.Create())
			{
				byte[] bytes = Encoding.UTF8.GetBytes(password);
				byte[] hash = sha256.ComputeHash(bytes);
				return Convert.ToBase64String(hash);
			}
		}

		private void SaveToDatabase(string name, DateTime dob, string phone, string address, string passwordHash)
		{
			string connStr = "Server=DESKTOP-G3T8RP4\\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				string query = "INSERT INTO NhanVien (TenNhanVien, NgaySinh, SoDienThoai, DiaChi, Password) VALUES (@name, @dob, @phone, @address, @pass)";
				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@name", name);
					cmd.Parameters.AddWithValue("@dob", dob);
					cmd.Parameters.AddWithValue("@phone", phone);
					cmd.Parameters.AddWithValue("@address", address);
					cmd.Parameters.AddWithValue("@pass", passwordHash);

					cmd.ExecuteNonQuery();
					MessageBox.Show("Register successfully!");
				}
			}
			this.Hide();
		}

		private void lbCombackRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			FormLogin formLogin = new FormLogin();
			formLogin.Show();
			this.Hide();
		}

	}
}
