using Nhom02_CircleK_DA01.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dua1C_
{


	public partial class FormHoaDonChiTiet : Form
	{

		CuaHangTienLoiCircleKContext db = new CuaHangTienLoiCircleKContext();
		public FormHoaDonChiTiet()
		{
			InitializeComponent();
		}
		private void LoadHoaDonChiTiet()
		{
			string connectionString = "Server=DESKTOP-G3T8RP4\\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";
			string query = "SELECT * FROM HoaDonChiTiet"; // Hoặc bạn có thể chọn cột cụ thể thay vì *

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				try
				{
					conn.Open();
					SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dgHDCT.DataSource = dt;

					// Xóa các cột thừa sau khi đã gán DataSource
					string[] columnsToRemove = { "IdSanPhamChiT", "MaHoaDonNavig" }; // Thay bằng tên cột thừa đúng của bạn
					foreach (string colName in columnsToRemove)
					{
						if (dgHDCT.Columns.Contains(colName))
						{
							dgHDCT.Columns.Remove(colName);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi load dữ liệu: " + ex.Message);
				}
			}
		}


		private void HDCT()
		{
			try
			{
				dgHDCT.DataSource = db.HoaDonChiTiets.ToList();
				dgHDCT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tải dữ liệu HDCT: " + ex.Message);
			}
		}


		private void btnThemCT_Click(object sender, EventArgs e)
		{
			try
			{


				if (string.IsNullOrWhiteSpace(txtMaHDCT.Text) ||
					string.IsNullOrWhiteSpace(txt_IDSanPham.Text) ||
					string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
					string.IsNullOrWhiteSpace(txtGiaBan.Text))
				{
					MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
					return;
				}


				int maHD = int.Parse(txtMaHDCT.Text.Trim());
				int idSP = int.Parse(txt_IDSanPham.Text.Trim());
				int soLuong = int.Parse(txtSoLuong.Text.Trim());
				decimal giaBan = decimal.Parse(txtGiaBan.Text.Trim());

				var tonTai = db.HoaDonChiTiets
			.FirstOrDefault(x => x.MaHoaDon == maHD && x.IdSanPhamChiTiet == idSP);

				if (tonTai != null)
				{
					MessageBox.Show("Chi tiết hóa đơn này đã tồn tại!");
					return;
				}

				HoaDonChiTiet hdct = new HoaDonChiTiet
				{
					MaHoaDon = maHD,
					IdSanPhamChiTiet = idSP,
					SoLuong = soLuong,
					GiaBan = giaBan
				};

				db.HoaDonChiTiets.Add(hdct);
				db.SaveChanges();

				HDCT();

				MessageBox.Show("Thêm hóa đơn chi tiết thành công!");
			}
			catch (FormatException)
			{
				MessageBox.Show("Số lượng và giá bán phải là số!");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thêm HDCT: " + ex.Message);
			}
		}

		private void btnMoi_Click(object sender, EventArgs e)
		{
			txtMaHDCT.Clear();
			txtSoLuong.Clear();
			txtGiaBan.Clear();
			txt_IDSanPham.Clear();
			txtMaHDCT.Focus();
		}

		private void Form2_Load(object sender, EventArgs e)
		{
			LoadHoaDonChiTiet();
		}

		private void btnSuaCT_Click(object sender, EventArgs e)
		{
			try
			{

				if (string.IsNullOrWhiteSpace(txtMaHDCT.Text) ||
					string.IsNullOrWhiteSpace(txt_IDSanPham.Text))
				{
					MessageBox.Show("Vui lòng chọn HĐCT cần sửa từ bảng.");
					return;
				}


				int maHD = int.Parse(txtMaHDCT.Text.Trim());
				int idSP = int.Parse(txt_IDSanPham.Text.Trim());
				int soLuong = int.Parse(txtSoLuong.Text.Trim());
				decimal giaBan = decimal.Parse(txtGiaBan.Text.Trim());


				HoaDonChiTiet hdct = db.HoaDonChiTiets.FirstOrDefault(
					h => h.MaHoaDon == maHD && h.IdSanPhamChiTiet == idSP);

				if (hdct != null)
				{

					hdct.SoLuong = soLuong;
					hdct.GiaBan = giaBan;

					db.SaveChanges();
					HDCT();

					MessageBox.Show("Sửa thành công!");
				}
				else
				{
					MessageBox.Show("Không tìm thấy hóa đơn chi tiết cần sửa.");
				}
			}
			catch (FormatException)
			{
				MessageBox.Show("Số lượng và giá bán phải là số.");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi sửa: " + ex.Message);
			}
		}
		private void btnXoaCT_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(txtMaHDCT.Text) ||
					string.IsNullOrWhiteSpace(txt_IDSanPham.Text))
				{
					MessageBox.Show("Vui lòng chọn dòng cần xóa từ bảng.");
					return;
				}
				int maHD = int.Parse(txtMaHDCT.Text.Trim());
				int idSP = int.Parse(txt_IDSanPham.Text.Trim());

				var hdct = db.HoaDonChiTiets.FirstOrDefault(h => h.MaHoaDon == maHD && h.IdSanPhamChiTiet == idSP);

				if (hdct != null)
				{
					DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo);
					if (result == DialogResult.Yes)
					{
						db.HoaDonChiTiets.Remove(hdct);
						db.SaveChanges();
						HDCT();
						MessageBox.Show("Xóa thành công!");
					}
				}
				else
				{
					MessageBox.Show("Không tìm thấy hóa đơn chi tiết để xóa.");
				}
			}
			catch (FormatException)
			{
				MessageBox.Show("Dữ liệu không hợp lệ.");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi xóa: " + ex.Message);
			}
		}

		private void dgHDCT_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void txtMaHDCT_TextChanged(object sender, EventArgs e)
		{

		}

		private void btnThemCT_MouseCaptureChanged(object sender, EventArgs e)
		{

		}

		private void dgHDCT_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgHDCT.Rows[e.RowIndex];

				txtMaHDCT.Text = row.Cells["MaHoaDon"].Value.ToString();
				txt_IDSanPham.Text = row.Cells["ID_SanPhamChiTiet"].Value.ToString();
				txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
				txtGiaBan.Text = row.Cells["GiaBan"].Value.ToString();
			}
			dgHDCT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgHDCT.RowHeadersVisible = false;
			dgHDCT.ReadOnly = true; // Không cho sửa trực tiếp
			dgHDCT.AllowUserToAddRows = false;
		}

	}
}
