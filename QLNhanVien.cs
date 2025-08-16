using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace ASM22
{
	public partial class FormNhanVien : Form
	{
		string connectionString = @"Data Source=DESKTOP-G3T8RP4\HOANGNV;Initial Catalog=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

		public FormNhanVien()
		{
			InitializeComponent();
		}

		private void LoadNhanVien()
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string query = "SELECT * FROM NhanVien";
				SqlDataAdapter da = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				da.Fill(dt);

				DataTable displayTable = new DataTable();
				displayTable.Columns.Add("STT", typeof(int));
				displayTable.Columns.Add("ID_NhanVien", typeof(int));
				displayTable.Columns.Add("TenNhanVien", typeof(string));
				displayTable.Columns.Add("NgaySinh", typeof(DateTime));
				displayTable.Columns.Add("SoDienThoai", typeof(string));
				displayTable.Columns.Add("DiaChi", typeof(string));

				int index = 1;
				foreach (DataRow row in dt.Rows)
				{
					displayTable.Rows.Add(index++, row["ID_NhanVien"], row["TenNhanVien"], row["NgaySinh"], row["SoDienThoai"], row["DiaChi"]);
				}

				dgv_NhanVien.DataSource = displayTable;
			}
		}

		private void btn_TimKiem_Click(object sender, EventArgs e)
		{
			string keyword = txt_TimKiem.Text.Trim().ToLower();
			if (string.IsNullOrEmpty(keyword))
			{
				MessageBox.Show("Vui lòng nhập từ khóa để tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string query = "SELECT * FROM NhanVien WHERE LOWER(TenNhanVien) LIKE @kw OR CAST(ID_NhanVien AS NVARCHAR) LIKE @kw";
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				DataTable displayTable = new DataTable();
				displayTable.Columns.Add("STT", typeof(int));
				displayTable.Columns.Add("ID_NhanVien", typeof(int));
				displayTable.Columns.Add("TenNhanVien", typeof(string));
				displayTable.Columns.Add("NgaySinh", typeof(DateTime));
				displayTable.Columns.Add("SoDienThoai", typeof(string));
				displayTable.Columns.Add("DiaChi", typeof(string));

				int index = 1;
				foreach (DataRow row in dt.Rows)
				{
					displayTable.Rows.Add(index++, row["ID_NhanVien"], row["TenNhanVien"], row["NgaySinh"], row["SoDienThoai"], row["DiaChi"]);
				}

				if (displayTable.Rows.Count == 0)
					MessageBox.Show("Không tìm thấy kết quả", "Kết Quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);

				dgv_NhanVien.DataSource = displayTable;
			}
		}

		private void btn_Them_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txt_TenNhanVien.Text) ||
				string.IsNullOrWhiteSpace(txt_SoDienThoai.Text) ||
				string.IsNullOrWhiteSpace(txt_DiaChi.Text) ||
				dateTimePicker1.Value > DateTime.Now)
			{
				MessageBox.Show("Vui lòng nhập đủ thông tin!", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string insertQuery = "INSERT INTO NhanVien (TenNhanVien, NgaySinh, SoDienThoai, DiaChi) VALUES (@Ten, @NgaySinh, @SDT, @DiaChi)";
				SqlCommand cmd = new SqlCommand(insertQuery, conn);
				cmd.Parameters.AddWithValue("@Ten", txt_TenNhanVien.Text.Trim());
				cmd.Parameters.AddWithValue("@NgaySinh", dateTimePicker1.Value);
				cmd.Parameters.AddWithValue("@SDT", txt_SoDienThoai.Text.Trim());
				cmd.Parameters.AddWithValue("@DiaChi", txt_DiaChi.Text.Trim());
				cmd.ExecuteNonQuery();

				MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadNhanVien();
			}
		}

		private void btn_Sua_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txt_MaNhanVien.Text))
			{
				MessageBox.Show("Vui lòng chọn nhân viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				string updateQuery = "UPDATE NhanVien SET TenNhanVien=@Ten, NgaySinh=@NgaySinh, SoDienThoai=@SDT, DiaChi=@DiaChi WHERE IdNhanVien=@Id";
				SqlCommand cmd = new SqlCommand(updateQuery, conn);
				cmd.Parameters.AddWithValue("@Ten", txt_TenNhanVien.Text.Trim());
				cmd.Parameters.AddWithValue("@NgaySinh", dateTimePicker1.Value);
				cmd.Parameters.AddWithValue("@SDT", txt_SoDienThoai.Text.Trim());
				cmd.Parameters.AddWithValue("@DiaChi", txt_DiaChi.Text.Trim());
				cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txt_MaNhanVien.Text));
				cmd.ExecuteNonQuery();

				MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadNhanVien();
			}
		}

		private void btn_Xoa_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txt_MaNhanVien.Text))
			{
				MessageBox.Show("Vui lòng chọn nhân viên để xoá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					conn.Open();
					string deleteQuery = "DELETE FROM NhanVien WHERE ID_NhanVien=@Id";
					SqlCommand cmd = new SqlCommand(deleteQuery, conn);
					cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txt_MaNhanVien.Text));
					cmd.ExecuteNonQuery();

					MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadNhanVien();
				}
			}
		}

		private void QuanLy_Load(object sender, EventArgs e)
		{
			LoadNhanVien();
		}

		private void btn_QuanLy_Click(object sender, EventArgs e)
		{
			this.Hide();
			FormKhachHang formKH = new FormKhachHang();
			formKH.FormClosed += (s, args) => this.Show();
			formKH.Show();
		}

		private void dgv_NhanVien_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgv_NhanVien.Rows[e.RowIndex];
				txt_MaNhanVien.Text = row.Cells["ID_NhanVien"].Value.ToString();
				txt_TenNhanVien.Text = row.Cells["TenNhanVien"].Value.ToString();
				txt_SoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();
				txt_DiaChi.Text = row.Cells["DiaChi"].Value.ToString();
				dateTimePicker1.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
			}
			dgv_NhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv_NhanVien.RowHeadersVisible = false;
			dgv_NhanVien.ReadOnly = true; // Không cho sửa trực tiếp
			dgv_NhanVien.AllowUserToAddRows = false;
		}
	}
}
