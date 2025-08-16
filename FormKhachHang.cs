using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ASM22
{
	public partial class FormKhachHang : Form
	{
		string connectionString = @"Server=DESKTOP-G3T8RP4\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

		public FormKhachHang()
		{
			InitializeComponent();
		}

		private void LoadKhachHang()
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string query = "SELECT * FROM KhachHang";
				SqlDataAdapter da = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				da.Fill(dt);

				DataTable displayTable = new DataTable();
				displayTable.Columns.Add("STT", typeof(int));
				displayTable.Columns.Add("MaKhachHang", typeof(int));
				displayTable.Columns.Add("TenKhachHang", typeof(string));
				displayTable.Columns.Add("SoDienThoai", typeof(string));
				displayTable.Columns.Add("DiaChi", typeof(string));
				displayTable.Columns.Add("NgaySinh", typeof(DateTime));

				int index = 1;
				foreach (DataRow row in dt.Rows)
				{
					displayTable.Rows.Add(index++, row["MaKhachHang"], row["TenKhachHang"], row["SoDienThoai"], row["DiaChi"], row["NgaySinh"]);
				}

				dgv_KhachHang.DataSource = displayTable;
			}
		}

		private void button_Them_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txt_TenKhachHang.Text) ||
				string.IsNullOrWhiteSpace(txt_SDT.Text) ||
				string.IsNullOrWhiteSpace(txt_DiaChi.Text) ||
				dateTimePicker2.Value > DateTime.Now)
			{
				MessageBox.Show("Vui lòng nhập đủ thông tin!", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string insertQuery = "INSERT INTO KhachHang (TenKhachHang, SoDienThoai, DiaChi, NgaySinh) VALUES (@Ten, @SDT, @DiaChi, @NgaySinh)";
				SqlCommand cmd = new SqlCommand(insertQuery, conn);
				cmd.Parameters.AddWithValue("@Ten", txt_TenKhachHang.Text.Trim());
				cmd.Parameters.AddWithValue("@SDT", txt_SDT.Text.Trim());
				cmd.Parameters.AddWithValue("@DiaChi", txt_DiaChi.Text.Trim());
				cmd.Parameters.AddWithValue("@NgaySinh", dateTimePicker2.Value);

				cmd.ExecuteNonQuery();
				MessageBox.Show("Thêm Thành Công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadKhachHang();
			}
		}

		private void button_Sua_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txt_MaKhachHang.Text))
			{
				MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string updateQuery = "UPDATE KhachHang SET TenKhachHang=@Ten, SoDienThoai=@SDT, DiaChi=@DiaChi, NgaySinh=@NgaySinh WHERE MaKhachHang=@MaKH";
				SqlCommand cmd = new SqlCommand(updateQuery, conn);
				cmd.Parameters.AddWithValue("@Ten", txt_TenKhachHang.Text.Trim());
				cmd.Parameters.AddWithValue("@SDT", txt_SDT.Text.Trim());
				cmd.Parameters.AddWithValue("@DiaChi", txt_DiaChi.Text.Trim());
				cmd.Parameters.AddWithValue("@NgaySinh", dateTimePicker2.Value);
				cmd.Parameters.AddWithValue("@MaKH", Convert.ToInt32(txt_MaKhachHang.Text));

				cmd.ExecuteNonQuery();
				MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadKhachHang();
			}
		}

		private void button_Xoa_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txt_MaKhachHang.Text))
			{
				MessageBox.Show("Vui lòng chọn khách hàng để xoá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa thông tin khách hàng này không?",
												  "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					conn.Open();
					string deleteQuery = "DELETE FROM KhachHang WHERE MaKhachHang=@MaKH";
					SqlCommand cmd = new SqlCommand(deleteQuery, conn);
					cmd.Parameters.AddWithValue("@MaKH", Convert.ToInt32(txt_MaKhachHang.Text));

					cmd.ExecuteNonQuery();
					MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadKhachHang();
				}
			}
		}

		private void button_TimKiem_Click(object sender, EventArgs e)
		{
			string keyword = TimKiem.Text.Trim().ToLower();

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string searchQuery = "SELECT * FROM KhachHang WHERE LOWER(TenKhachHang) LIKE @keyword OR MaKhachHang LIKE @keyword";
				SqlCommand cmd = new SqlCommand(searchQuery, conn);
				cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				DataTable displayTable = new DataTable();
				displayTable.Columns.Add("STT", typeof(int));
				displayTable.Columns.Add("MaKhachHang", typeof(int));
				displayTable.Columns.Add("TenKhachHang", typeof(string));
				displayTable.Columns.Add("SoDienThoai", typeof(string));
				displayTable.Columns.Add("DiaChi", typeof(string));
				displayTable.Columns.Add("NgaySinh", typeof(DateTime));

				int index = 1;
				foreach (DataRow row in dt.Rows)
				{
					displayTable.Rows.Add(index++, row["MaKhachHang"], row["TenKhachHang"], row["SoDienThoai"], row["DiaChi"], row["NgaySinh"]);
				}

				if (displayTable.Rows.Count == 0)
				{
					MessageBox.Show("Không tìm thấy kết quả", "Kết Quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}

				dgv_KhachHang.DataSource = displayTable;
			}
		}

		private void dgv_KhachHang_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgv_KhachHang.Rows[e.RowIndex];
				txt_MaKhachHang.Text = row.Cells["MaKhachHang"].Value.ToString();
				txt_TenKhachHang.Text = row.Cells["TenKhachHang"].Value.ToString();
				txt_SDT.Text = row.Cells["SoDienThoai"].Value.ToString();
				txt_DiaChi.Text = row.Cells["DiaChi"].Value.ToString();
				dateTimePicker2.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
			}
			dgv_KhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv_KhachHang.RowHeadersVisible = false;
			dgv_KhachHang.ReadOnly = true; // Không cho sửa trực tiếp
			dgv_KhachHang.AllowUserToAddRows = false;
		}

		private void FormKhachHang_Load(object sender, EventArgs e)
		{
			LoadKhachHang();
		}
	}
}
