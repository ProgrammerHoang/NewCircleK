using DEMOCC01;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DEMOCC01
{
	public partial class FormQLChamCong : Form
	{
		string connectionString = "Data Source=DESKTOP-G3T8RP4\\HOANGNV;Initial Catalog=CuaHangTienLoi_CircleK;Integrated Security=True;TrustServerCertificate=true";
		public FormQLChamCong()
		{
			InitializeComponent();
			btnload.Click += btnload_Click;
		}


		private void btnload_Click(object sender, EventArgs e)
		{
			LoadChamCong();
		}

		private async void LoadChamCong()
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT MaChamCong , MaNhanVien, NgayLamViec, GioVaoCa, GioRaCa, GhiChu FROM ChamCong";

				SqlDataAdapter da = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				da.Fill(dt);

				dataGridView1.DataSource = dt;
			}
		}

		private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return; // bỏ qua header region

			var row = dataGridView1.Rows[e.RowIndex];

			txtmcc.Text = row.Cells["MaChamCong"].Value?.ToString() ?? "";
			txtmnv.Text = row.Cells["MaNhanVien"].Value?.ToString() ?? "";
			var ngayLam = row.Cells["NgayLamViec"].Value;
			if (ngayLam != null && DateOnly.TryParse(ngayLam.ToString(), out var d))
				dtime.Value = d.ToDateTime(TimeOnly.MinValue);
			else
				dtime.Value = DateTime.Today;

			var gioVao = row.Cells["GioVaoCa"].Value;
			if (gioVao != null && TimeOnly.TryParse(gioVao.ToString(), out var tIn))
				txtgvc.Text = tIn.ToString("HH:mm");
			else
				txtgvc.Text = "";

			var gioRa = row.Cells["GioRaCa"].Value;
			if (gioRa != null && TimeOnly.TryParse(gioRa.ToString(), out var tOut))
				txtgrc.Text = tOut.ToString("HH:mm");
			else
				txtgrc.Text = "";

			txtgc.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";

			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView1.RowHeadersVisible = false;
			dataGridView1.ReadOnly = true; // Không cho sửa trực tiếp
			dataGridView1.AllowUserToAddRows = false;
		}

		private async void btnThem_Click(object sender, EventArgs e)
		{

			int maNhanVien;
			if (!int.TryParse(txtmnv.Text.Trim(), out maNhanVien))
			{
				MessageBox.Show("Mã nhân viên không hợp lệ.", "Lỗi",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}



			DateOnly ngayLamViec = DateOnly.FromDateTime(dtime.Value);

			// ✅ Kiểm tra chỉ cho phép hôm nay
			if (ngayLamViec != DateOnly.FromDateTime(DateTime.Today))
			{
				MessageBox.Show("Chỉ được phép thêm ngày chấm công là hôm nay.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}



			// Parse giờ vào ca (txtgvc) và giờ ra ca (txtgrc) theo định dạng HH:mm
			TimeOnly gioVaoCa;
			if (!TimeOnly.TryParseExact(txtgvc.Text.Trim(), "HH:mm", null, System.Globalization.DateTimeStyles.None, out gioVaoCa))
			{
				MessageBox.Show("Giờ vào ca không hợp lệ. Vui lòng nhập theo định dạng HH:mm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			TimeOnly gioRaCa;
			if (!TimeOnly.TryParseExact(txtgrc.Text.Trim(), "HH:mm", null, System.Globalization.DateTimeStyles.None, out gioRaCa))
			{
				MessageBox.Show("Giờ ra ca không hợp lệ. Vui lòng nhập theo định dạng HH:mm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				conn.Open();

				//  Kiểm tra xem đã chấm công hôm nay chưa
				string checkToday = @"SELECT COUNT(*) FROM ChamCong 
                           WHERE MaNhanVien = @MaNV AND NgayLamViec = @Ngay";
				using (SqlCommand cmdCheckToday = new SqlCommand(checkToday, conn))
				{
					cmdCheckToday.Parameters.AddWithValue("@MaNV", maNhanVien);
					cmdCheckToday.Parameters.AddWithValue("@Ngay", DateTime.Today);

					int existsToday = (int)cmdCheckToday.ExecuteScalar();

					if (existsToday > 0)
					{
						MessageBox.Show("Nhân viên này đã chấm công hôm nay, không thể chấm công thêm.",
							"Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
				}
				string insertSQL = @"INSERT INTO ChamCong (MaNhanVien, NgayLamViec, GioVaoCa, GioRaCa, GhiChu)
                         VALUES (@MaNV, @NgayLamViec, @GioVao, @GioRa, @GhiChu)";
				using (SqlCommand cmdInsert = new SqlCommand(insertSQL, conn))
				{
					cmdInsert.Parameters.AddWithValue("@MaNV", int.Parse(txtmnv.Text));
					cmdInsert.Parameters.AddWithValue("@NgayLamViec", dtime.Value.Date);
					cmdInsert.Parameters.AddWithValue("@GioVao", TimeSpan.Parse(txtgvc.Text));
					cmdInsert.Parameters.AddWithValue("@GioRa", TimeSpan.Parse(txtgrc.Text));
					cmdInsert.Parameters.AddWithValue("@GhiChu", txtgc.Text.Trim());

					cmdInsert.ExecuteNonQuery();
				}

				MessageBox.Show("Thêm thành công!");
				LoadChamCong();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi thêm:\n" + ex.Message);
			}

		}

		private async void btnSua_Click(object sender, EventArgs e)
		{
			// Lấy mã chấm công từ textbox (đảm bảo đúng định dạng)
			if (!int.TryParse(txtmcc.Text.Trim(), out int maChamCong))
			{
				MessageBox.Show("Mã chấm công không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Lấy mã nhân viên mới và kiểm tra tồn tại trong bảng nhân viên
			if (!int.TryParse(txtmnv.Text.Trim(), out int maNhanVien))
			{
				MessageBox.Show("Mã nhân viên không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Lấy các dữ liệu còn lại từ giao diện
			DateOnly ngayLamViec = DateOnly.FromDateTime(dtime.Value);

			//  Kiểm tra không được sửa ngày làm việc sau hôm nay
			if (ngayLamViec > DateOnly.FromDateTime(DateTime.Today))
			{
				MessageBox.Show("Không được sửa ngày làm việc sau hôm nay.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}


			if (!TimeOnly.TryParseExact(txtgvc.Text.Trim(), "HH:mm", null, System.Globalization.DateTimeStyles.None, out TimeOnly gioVaoCa))
			{
				MessageBox.Show("Giờ vào ca không hợp lệ. Vui lòng nhập theo định dạng HH:mm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!TimeOnly.TryParseExact(txtgrc.Text.Trim(), "HH:mm", null, System.Globalization.DateTimeStyles.None, out TimeOnly gioRaCa))
			{
				MessageBox.Show("Giờ ra ca không hợp lệ. Vui lòng nhập theo định dạng HH:mm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				conn.Open();
				// Kiểm tra xem cùng ngày có nhân viên đó chưa (ngoại trừ bản ghi đang sửa)
				string checkDuplicate = @"
                SELECT COUNT(*) 
                FROM ChamCong 
                WHERE MaNhanVien = @MaNV 
                AND NgayLamViec = @Ngay
                AND MaChamCong <> @MaCC";
				using (SqlCommand cmdCheck = new SqlCommand(checkDuplicate, conn))
				{
					cmdCheck.Parameters.AddWithValue("@MaNV", maNhanVien);
					cmdCheck.Parameters.AddWithValue("@Ngay", ngayLamViec.ToDateTime(TimeOnly.MinValue));
					cmdCheck.Parameters.AddWithValue("@MaCC", maChamCong);

					int exists = (int)cmdCheck.ExecuteScalar();
					if (exists > 0)
					{
						MessageBox.Show("Nhân viên này đã có chấm công trong ngày đó. Không thể sửa trùng!",
							"Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
				}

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



		private async void btnXoa_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

			if (!int.TryParse(txtmcc.Text.Trim(), out int maCC))
			{
				MessageBox.Show("Mã chấm công không hợp lệ hoặc chưa chọn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using SqlConnection conn = new SqlConnection(connectionString);
				conn.Open();

				string checkQuery = "SELECT COUNT(*) FROM ChamCong WHERE MaChamCong = @MaCC";
				using (SqlCommand cmdCheck = new SqlCommand(checkQuery, conn))
				{
					cmdCheck.Parameters.AddWithValue("@MaCC", maCC);
					int exists = (int)cmdCheck.ExecuteScalar();

					if (exists == 0)
					{
						MessageBox.Show("Mã chấm công không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}
				}

				//  Lệnh xóa
				string deleteQuery = "DELETE FROM ChamCong WHERE MaChamCong = @MaCC";
				using (SqlCommand cmdDelete = new SqlCommand(deleteQuery, conn))
				{
					cmdDelete.Parameters.AddWithValue("@MaCC", maCC);
					cmdDelete.ExecuteNonQuery();
				}

				MessageBox.Show("Xóa thành công!");
				LoadChamCong();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xóa:\n" + ex.Message);
			}
		}

		private async void btntim_Click(object sender, EventArgs e)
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

				dataGridView1.DataSource = dt;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tìm:\n" + ex.Message);
			}
		}

		private void FormQLChamCong_Load(object sender, EventArgs e)
		{

		}
	}
}
