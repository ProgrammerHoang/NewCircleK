using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace DEMO04
{
	public partial class FormKhuyenMai : Form
	{
		private string connectionString = "Server=DESKTOP-G3T8RP4\\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

		public FormKhuyenMai()
		{
			InitializeComponent();
		}

		private void btnload_Click(object sender, EventArgs e)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					string query = "SELECT * FROM KhuyenMai";
					SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
					DataTable dt = new DataTable();
					adapter.Fill(dt);
					datagridviewKM.DataSource = dt;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
			}
		}

		private void datagridviewKM_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = datagridviewKM.Rows[e.RowIndex];

				txtmkm.Text = row.Cells["ID_KhuyenMai"].Value?.ToString();
				txttkm.Text = row.Cells["TenKhuyenMai"].Value?.ToString();
				txtptkm.Text = row.Cells["PhanTramKhuyenMai"].Value?.ToString();
				txtdkad.Text = row.Cells["DieuKienApDung"].Value?.ToString();

				if (DateTime.TryParse(row.Cells["NgayBatDau"].Value?.ToString(), out DateTime nbd))
				{
					dtnbd.Value = nbd;
				}

				if (DateTime.TryParse(row.Cells["NgayKetThuc"].Value?.ToString(), out DateTime nkt))
				{
					dtnkt.Value = nkt;
				}
			}
			datagridviewKM.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			datagridviewKM.RowHeadersVisible = false;
			datagridviewKM.ReadOnly = true; // Không cho sửa trực tiếp
			datagridviewKM.AllowUserToAddRows = false;
		}

		private void btnthem_Click(object sender, EventArgs e)
		{
			if (!decimal.TryParse(txtptkm.Text, out decimal pt) || pt <= 0 || pt > 100)
			{
				MessageBox.Show("Phần trăm khuyến mãi không hợp lệ.");
				return;
			}

			if (dtnkt.Value <= dtnbd.Value)
			{
				MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu.");
				return;
			}

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					string query = @"INSERT INTO KhuyenMai (TenKhuyenMai, PhanTramKhuyenMai, NgayBatDau, NgayKetThuc, DieuKienApDung)
                                     VALUES (@Ten, @PhanTram, @NgayBD, @NgayKT, @DieuKien)";
					SqlCommand cmd = new SqlCommand(query, conn);
					cmd.Parameters.AddWithValue("@Ten", txttkm.Text.Trim());
					cmd.Parameters.AddWithValue("@PhanTram", pt);
					cmd.Parameters.AddWithValue("@NgayBD", dtnbd.Value.Date);
					cmd.Parameters.AddWithValue("@NgayKT", dtnkt.Value.Date);
					cmd.Parameters.AddWithValue("@DieuKien", txtdkad.Text.Trim());

					conn.Open();
					cmd.ExecuteNonQuery();
					conn.Close();
					MessageBox.Show("Thêm khuyến mãi thành công.");
					btnload.PerformClick();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thêm: " + ex.Message);
			}
		}

		private void btnsua_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(txtmkm.Text, out int id))
			{
				MessageBox.Show("ID không hợp lệ.");
				return;
			}

			if (!decimal.TryParse(txtptkm.Text, out decimal pt) || pt <= 0 || pt > 100)
			{
				MessageBox.Show("Phần trăm khuyến mãi không hợp lệ.");
				return;
			}

			if (dtnkt.Value <= dtnbd.Value)
			{
				MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu.");
				return;
			}

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					string query = @"UPDATE KhuyenMai
                                     SET TenKhuyenMai = @Ten, PhanTramKhuyenMai = @PhanTram, 
                                         NgayBatDau = @NgayBD, NgayKetThuc = @NgayKT, DieuKienApDung = @DieuKien
                                     WHERE ID_KhuyenMai = @Id";
					SqlCommand cmd = new SqlCommand(query, conn);
					cmd.Parameters.AddWithValue("@Id", id);
					cmd.Parameters.AddWithValue("@Ten", txttkm.Text.Trim());
					cmd.Parameters.AddWithValue("@PhanTram", pt);
					cmd.Parameters.AddWithValue("@NgayBD", dtnbd.Value.Date);
					cmd.Parameters.AddWithValue("@NgayKT", dtnkt.Value.Date);
					cmd.Parameters.AddWithValue("@DieuKien", txtdkad.Text.Trim());

					conn.Open();
					cmd.ExecuteNonQuery();
					conn.Close();
					MessageBox.Show("Sửa thành công.");
					btnload.PerformClick();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi sửa: " + ex.Message);
			}
		}

		private void btnxoa_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(txtmkm.Text, out int id))
			{
				MessageBox.Show("ID không hợp lệ.");
				return;
			}

			var confirm = MessageBox.Show("Bạn có chắc muốn xoá?", "Xác nhận", MessageBoxButtons.YesNo);
			if (confirm != DialogResult.Yes) return;

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					string query = "DELETE FROM KhuyenMai WHERE ID_KhuyenMai = @Id";
					SqlCommand cmd = new SqlCommand(query, conn);
					cmd.Parameters.AddWithValue("@Id", id);
					conn.Open();
					cmd.ExecuteNonQuery();
					conn.Close();
					MessageBox.Show("Xoá thành công.");
					btnload.PerformClick();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi xoá: " + ex.Message);
			}
		}
	}
}
