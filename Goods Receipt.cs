using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

				// Load Sản phẩm
				SqlCommand cmdSP = new SqlCommand("SELECT ID_SanPham, TenSanPham FROM SanPham", conn);
				SqlDataAdapter daSP = new SqlDataAdapter(cmdSP);
				DataTable dtSP = new DataTable();
				daSP.Fill(dtSP);
				cbSanPham.DataSource = dtSP;
				cbSanPham.DisplayMember = "TenSanPham";
				cbSanPham.ValueMember = "ID_SanPham";

				// Load Nhân viên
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
		}

		private void btnDeleteReceipt_Click(object sender, EventArgs e)
		{
			int ma = int.Parse(txtMaNhap.Text);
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
			}
		}

		private void btnEditReceipt_Click(object sender, EventArgs e)
		{
			int ma = int.Parse(txtMaNhap.Text);
			string query = "UPDATE PhieuNhapHang SET ID_SanPham=@idSP, ID_NhanVien=@idNV, TenSanPham=@tenSP, " +
						   "NgayNhap=@ngay, SoLuong=@sl, GiaBan=@gia WHERE MaNhapHang=@ma";
			using (SqlConnection conn = new SqlConnection(connStr))
			using (SqlCommand cmd = new SqlCommand(query, conn))
			{
				cmd.Parameters.AddWithValue("@ma", ma);
				cmd.Parameters.AddWithValue("@idSP", cbSanPham.SelectedValue);
				cmd.Parameters.AddWithValue("@idNV", cbNhanVien.SelectedValue);
				cmd.Parameters.AddWithValue("@tenSP", cbSanPham.Text);
				cmd.Parameters.AddWithValue("@ngay", dtNgayNhap.Value);
				cmd.Parameters.AddWithValue("@sl", int.Parse(txtSoLuong.Text));
				cmd.Parameters.AddWithValue("@gia", decimal.Parse(txtGiaBan.Text));

				conn.Open();
				cmd.ExecuteNonQuery();
			}

			LoadPhieuNhap();
			MessageBox.Show("Đã sửa phiếu nhập!");
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			string query = "INSERT INTO PhieuNhapHang (ID_SanPham, ID_NhanVien, TenSanPham, NgayNhap, SoLuong, GiaBan) " +
					   "VALUES (@idSP, @idNV, @tenSP, @ngay, @sl, @gia)";
			using (SqlConnection conn = new SqlConnection(connStr))
			using (SqlCommand cmd = new SqlCommand(query, conn))
			{
				cmd.Parameters.AddWithValue("@idSP", cbSanPham.SelectedValue);
				cmd.Parameters.AddWithValue("@idNV", cbNhanVien.SelectedValue);
				cmd.Parameters.AddWithValue("@tenSP", cbSanPham.Text);
				cmd.Parameters.AddWithValue("@ngay", dtNgayNhap.Value);
				cmd.Parameters.AddWithValue("@sl", int.Parse(txtSoLuong.Text));
				cmd.Parameters.AddWithValue("@gia", decimal.Parse(txtGiaBan.Text));

				conn.Open();
				cmd.ExecuteNonQuery();
			}

			LoadPhieuNhap();
			MessageBox.Show("Đã thêm phiếu nhập!");
		}
	}
}
