using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Nhom02_CircleK_DA01
{
	public partial class FormGoodsReceipt : Form
	{
		string connStr = @"Server=DESKTOP-G3T8RP4\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

		public FormGoodsReceipt()
		{
			InitializeComponent();
			LoadPhieuNhap();
			LoadComboBox();
		}

		private void LoadPhieuNhap()
		{
			string query = @"
            SELECT pn.MaNhapHang, pn.ID_SanPham, pn.ID_NhanVien, sp.TenSanPham, nv.TenNhanVien, 
                   pn.NgayNhap, pn.SoLuong, pn.GiaBan
            FROM PhieuNhapHang pn
            JOIN SanPham sp ON pn.ID_SanPham = sp.ID_SanPham
            JOIN NhanVien nv ON pn.ID_NhanVien = nv.ID_NhanVien";

			using (SqlConnection conn = new SqlConnection(connStr))
			{
				SqlDataAdapter da = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				dgvPhieuNhap.DataSource = dt;
			}
		}

		private void LoadComboBox()
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();

				SqlCommand cmdSP = new SqlCommand("SELECT ID_SanPham, TenSanPham FROM SanPham", conn);
				SqlDataAdapter daSP = new SqlDataAdapter(cmdSP);
				DataTable dtSP = new DataTable();
				daSP.Fill(dtSP);
				cbSanPham.DataSource = dtSP;
				cbSanPham.DisplayMember = "TenSanPham";
				cbSanPham.ValueMember = "ID_SanPham";

				SqlCommand cmdNV = new SqlCommand("SELECT ID_NhanVien, TenNhanVien FROM NhanVien", conn);
				SqlDataAdapter daNV = new SqlDataAdapter(cmdNV);
				DataTable dtNV = new DataTable();
				daNV.Fill(dtNV);
				cbNhanVien.DataSource = dtNV;
				cbNhanVien.DisplayMember = "TenNhanVien";
				cbNhanVien.ValueMember = "ID_NhanVien";
			}
		}

		private void dgvPhieuNhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvPhieuNhap.Rows[e.RowIndex];
				txtMaNhap.Text = row.Cells["MaNhapHang"].Value.ToString();
				cbSanPham.Text = row.Cells["TenSanPham"].Value.ToString();
				cbNhanVien.Text = row.Cells["TenNhanVien"].Value.ToString();
				dtNgayNhap.Value = Convert.ToDateTime(row.Cells["NgayNhap"].Value);
				txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
				txtGiaBan.Text = row.Cells["GiaBan"].Value.ToString();
			}
			dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvPhieuNhap.RowHeadersVisible = false;
			dgvPhieuNhap.ReadOnly = true; // Không cho sửa trực tiếp
			dgvPhieuNhap.AllowUserToAddRows = false;
		}

		private void btnDeleteReceipt_Click(object sender, EventArgs e)
		{
			try
			{
				if (!int.TryParse(txtMaNhap.Text, out int ma))
				{
					MessageBox.Show("Vui lòng chọn phiếu cần xoá!");
					return;
				}

				var result = MessageBox.Show("Bạn có chắc chắn xoá không?", "Xoá", MessageBoxButtons.YesNo);
				if (result == DialogResult.Yes)
				{
					string query = "DELETE FROM PhieuNhapHang WHERE MaNhapHang=@ma";
					using (SqlConnection conn = new SqlConnection(connStr))
					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@ma", ma);
						conn.Open();
						cmd.ExecuteNonQuery();
					}

					LoadPhieuNhap();
					MessageBox.Show("Xoá phiếu nhập thành công!");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi xoá phiếu nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnEditReceipt_Click(object sender, EventArgs e)
		{
			try
			{
				if (!int.TryParse(txtMaNhap.Text, out int ma))
				{
					MessageBox.Show("Mã nhập hàng không hợp lệ!");
					return;
				}

				if (!ValidateInputs(out int soLuong, out decimal giaBan)) return;

				string query = @"UPDATE PhieuNhapHang 
                         SET ID_SanPham=@idSP, ID_NhanVien=@idNV, TenSanPham=@tenSP, 
                             NgayNhap=@ngay, SoLuong=@sl, GiaBan=@gia 
                         WHERE MaNhapHang=@ma";

				using (SqlConnection conn = new SqlConnection(connStr))
				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@ma", ma);
					cmd.Parameters.AddWithValue("@idSP", cbSanPham.SelectedValue);
					cmd.Parameters.AddWithValue("@idNV", cbNhanVien.SelectedValue);
					cmd.Parameters.AddWithValue("@tenSP", cbSanPham.Text);
					cmd.Parameters.AddWithValue("@ngay", dtNgayNhap.Value);
					cmd.Parameters.AddWithValue("@sl", soLuong);
					cmd.Parameters.AddWithValue("@gia", giaBan);

					conn.Open();
					cmd.ExecuteNonQuery();
				}

				LoadPhieuNhap();
				MessageBox.Show("Sửa phiếu nhập thành công!");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi sửa phiếu nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}



		private void btnAdd_Click(object sender, EventArgs e)
		{
			try
			{
				if (!ValidateInputs(out int soLuong, out decimal giaBan)) return;

				// Kiểm tra sự tồn tại của sản phẩm và nhân viên
				if (cbSanPham.SelectedValue == null || cbNhanVien.SelectedValue == null)
				{
					MessageBox.Show("Vui lòng chọn sản phẩm và nhân viên hợp lệ!");
					return;
				}

				string query = @"INSERT INTO PhieuNhapHang 
                         (ID_SanPham, ID_NhanVien, TenSanPham, NgayNhap, SoLuong, GiaBan)
                         VALUES (@idSP, @idNV, @tenSP, @ngay, @sl, @gia)";

				using (SqlConnection conn = new SqlConnection(connStr))
				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@idSP", cbSanPham.SelectedValue);
					cmd.Parameters.AddWithValue("@idNV", cbNhanVien.SelectedValue);
					cmd.Parameters.AddWithValue("@tenSP", cbSanPham.Text);
					cmd.Parameters.AddWithValue("@ngay", dtNgayNhap.Value);
					cmd.Parameters.AddWithValue("@sl", soLuong);
					cmd.Parameters.AddWithValue("@gia", giaBan);

					conn.Open();
					cmd.ExecuteNonQuery();
				}

				LoadPhieuNhap();
				MessageBox.Show("Thêm phiếu nhập thành công!");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thêm phiếu nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}




		private bool ValidateInputs(out int soLuong, out decimal giaBan)
		{
			soLuong = 0;
			giaBan = 0;

			if (string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtGiaBan.Text))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ số lượng và giá bán!");
				return false;
			}

			if (!int.TryParse(txtSoLuong.Text, out soLuong))
			{
				MessageBox.Show("Số lượng phải là số nguyên!");
				return false;
			}

			if (!decimal.TryParse(txtGiaBan.Text, out giaBan))
			{
				MessageBox.Show("Giá bán phải là số hợp lệ!");
				return false;
			}

			return true;
		}

		private bool CheckMaNhapDaTonTai(out int maMoi)
		{
			// Lấy mã từ ô textbox hoặc tạo mới tự động
			if (!int.TryParse(txtMaNhap.Text, out maMoi))
			{
				MessageBox.Show("Vui lòng nhập mã phiếu hợp lệ (số nguyên)!");
				return true;
			}

			string query = "SELECT COUNT(*) FROM PhieuNhapHang WHERE MaNhapHang = @ma";
			using (SqlConnection conn = new SqlConnection(connStr))
			using (SqlCommand cmd = new SqlCommand(query, conn))
			{
				cmd.Parameters.AddWithValue("@ma", maMoi);
				conn.Open();
				int count = (int)cmd.ExecuteScalar();
				return count > 0;
			}
		}
	}
}
