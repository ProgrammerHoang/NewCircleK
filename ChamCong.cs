using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace DEMO04
{
	public partial class FormChamCong : Form
	{
		private string connectionString = "Server=DESKTOP-G3T8RP4\\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

		public FormChamCong()
		{
			InitializeComponent();
			btnload.Click += btnload_Click;
		}

		private void btnload_Click(object sender, EventArgs e)
		{
			LoadChamCong();
		}

		private void LoadChamCong()
		{
			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				string query = "SELECT * FROM ChamCong";
				SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				adapter.Fill(dt);

				datagridviewKM_CellContentClick.DataSource = dt;

				datagridviewKM_CellContentClick.Columns["NgayLamViec"].DefaultCellStyle.Format = "yyyy-MM-dd";
				datagridviewKM_CellContentClick.Columns["GioVaoCa"].DefaultCellStyle.Format = "HH:mm";
				datagridviewKM_CellContentClick.Columns["GioRaCa"].DefaultCellStyle.Format = "HH:mm";

				datagridviewKM_CellContentClick.Columns["MaChamCong"].HeaderText = "Mã Chấm Công";
				datagridviewKM_CellContentClick.Columns["MaNhanVien"].HeaderText = "Mã Nhân Viên";
				datagridviewKM_CellContentClick.Columns["NgayLamViec"].HeaderText = "Ngày Làm Việc";
				datagridviewKM_CellContentClick.Columns["GioVaoCa"].HeaderText = "Giờ Vào Ca";
				datagridviewKM_CellContentClick.Columns["GioRaCa"].HeaderText = "Giờ Ra Ca";
				datagridviewKM_CellContentClick.Columns["GhiChu"].HeaderText = "Ghi Chú";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi load dữ liệu:\n" + ex.Message);
			}
		}

		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;
			var row = datagridviewKM_CellContentClick.Rows[e.RowIndex];
			txtmcc.Text = row.Cells["MaChamCong"].Value?.ToString();
			txtmnv.Text = row.Cells["MaNhanVien"].Value?.ToString();
			dtime.Value = Convert.ToDateTime(row.Cells["NgayLamViec"].Value);
			txtgvc.Text = row.Cells["GioVaoCa"].Value?.ToString();
			txtgrc.Text = row.Cells["GioRaCa"].Value?.ToString();
			txtgc.Text = row.Cells["GhiChu"].Value?.ToString();
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				conn.Open();

				string query = @"INSERT INTO ChamCong (MaNhanVien, NgayLamViec, GioVaoCa, GioRaCa, GhiChu)
                                 VALUES (@MaNV, @NgayLamViec, @GioVao, @GioRa, @GhiChu)";

				using SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@MaNV", int.Parse(txtmnv.Text));
				cmd.Parameters.AddWithValue("@NgayLamViec", dtime.Value.Date);
				cmd.Parameters.AddWithValue("@GioVao", TimeSpan.Parse(txtgvc.Text));
				cmd.Parameters.AddWithValue("@GioRa", TimeSpan.Parse(txtgrc.Text));
				cmd.Parameters.AddWithValue("@GhiChu", txtgc.Text.Trim());

				cmd.ExecuteNonQuery();
				MessageBox.Show("Thêm thành công!");

				LoadChamCong();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi thêm:\n" + ex.Message);
			}
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				conn.Open();

				string query = @"UPDATE ChamCong
                                 SET MaNhanVien = @MaNV,
                                     NgayLamViec = @NgayLamViec,
                                     GioVaoCa = @GioVao,
                                     GioRaCa = @GioRa,
                                     GhiChu = @GhiChu
                                 WHERE MaChamCong = @MaCC";

				using SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@MaCC", int.Parse(txtmcc.Text));
				cmd.Parameters.AddWithValue("@MaNV", int.Parse(txtmnv.Text));
				cmd.Parameters.AddWithValue("@NgayLamViec", dtime.Value.Date);
				cmd.Parameters.AddWithValue("@GioVao", TimeSpan.Parse(txtgvc.Text));
				cmd.Parameters.AddWithValue("@GioRa", TimeSpan.Parse(txtgrc.Text));
				cmd.Parameters.AddWithValue("@GhiChu", txtgc.Text.Trim());

				cmd.ExecuteNonQuery();
				MessageBox.Show("Cập nhật thành công!");

				LoadChamCong();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi sửa:\n" + ex.Message);
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				conn.Open();

				string query = "DELETE FROM ChamCong WHERE MaChamCong = @MaCC";
				using SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@MaCC", int.Parse(txtmcc.Text));

				cmd.ExecuteNonQuery();
				MessageBox.Show("Xóa thành công!");

				LoadChamCong();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xóa:\n" + ex.Message);
			}
		}

		private void btntim_Click(object sender, EventArgs e)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				conn.Open();

				string query = "SELECT * FROM ChamCong WHERE MaNhanVien = @MaNV";
				using SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@MaNV", int.Parse(txttim.Text));

				SqlDataAdapter adapter = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				adapter.Fill(dt);

				if (dt.Rows.Count == 0)
					MessageBox.Show("Không tìm thấy!");

				datagridviewKM_CellContentClick.DataSource = dt;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tìm:\n" + ex.Message);
			}
		}
	}
}
