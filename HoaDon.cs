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
    public partial class FormHoaDon : Form
    {
        int opt = -1;
		CuaHangTienLoiCircleKContext db = new CuaHangTienLoiCircleKContext();

        public FormHoaDon()
        {
            InitializeComponent();
        }
        public void HoaDon()
        {
           
            dgHoaDon.DataSource = db.HoaDons.ToList();
            dgHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        }

		private void LoadDataGridView()
		{
			string connectionString = "Server=DESKTOP-G3T8RP4\\HOANGNV;Database=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";
			string query = "SELECT * FROM HoaDon"; // Thay bằng tên bảng của bạn

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				try
				{
					conn.Open();
					SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dgHoaDon.DataSource = dt; // Gán dữ liệu cho DataGridView
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi load dữ liệu: " + ex.Message);
				}
			}
		}

		private void Form1_Load(object sender, EventArgs e)
        {
			LoadDataGridView();
		}

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            txtMaHoaDon.Clear();
            txtMaKhachHang.Clear();
            txt_IDNhanVien.Clear();
            txt_IDHTTT.Clear();
            txtTrangThai.Clear();
            txtMaHoaDon.Focus();
            opt = 1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                int maHD = Convert.ToInt32(txtMaHoaDon.Text);
                var hoaDon = db.HoaDons.FirstOrDefault(h => h.MaHoaDon == maHD);

                if (hoaDon == null)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn cần sửa.");
                    return;
                }
                hoaDon.MaKhachHang = string.IsNullOrEmpty(txtMaKhachHang.Text) ? (int?)null : Convert.ToInt32(txtMaKhachHang.Text);
                hoaDon.IdNhanVien = string.IsNullOrEmpty(txt_IDNhanVien.Text) ? (int?)null : Convert.ToInt32(txt_IDNhanVien.Text);
                hoaDon.IdHinhThucThanhToan = string.IsNullOrEmpty(txt_IDHTTT.Text) ? (int?)null : Convert.ToInt32(txt_IDHTTT.Text);
				hoaDon.NgayBan = DateOnly.FromDateTime(dtpNgayBan.Value);
				hoaDon.TrangThai = txtTrangThai.Text;

                db.SaveChanges();
                MessageBox.Show("Cập nhật hóa đơn thành công!");
                HoaDon(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa hóa đơn: " + ex.Message);
            }
        }


		private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgHoaDon.CurrentRow != null)
                {
                    int maHD = Convert.ToInt32(dgHoaDon.CurrentRow.Cells[0].Value); 

                    var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa Hóa đơn {maHD} không?",
                                                  "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        var dsCT = db.HoaDonChiTiets.Where(x => x.MaHoaDon == maHD).ToList();
                        foreach (var ct in dsCT)
                        {
                            db.HoaDonChiTiets.Remove(ct);
                        }

                       
                        var hd = db.HoaDons.FirstOrDefault(x => x.MaHoaDon == maHD);
                        if (hd != null)
                        {
                            db.HoaDons.Remove(hd);
                            db.SaveChanges();
                            MessageBox.Show("Xóa hóa đơn thành công!");

                            
                            HoaDon();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy hóa đơn.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn hóa đơn cần xóa.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                HoaDon hd = new HoaDon();

                if (!int.TryParse(txtMaKhachHang.Text.Trim(), out int maKH))
                {
                    MessageBox.Show("Mã khách hàng phải là số nguyên.");
                    return;
                }
                hd.MaKhachHang = maKH;

                
                if (!int.TryParse(txt_IDNhanVien.Text.Trim(), out int maNV))
                {
                    MessageBox.Show("Mã nhân viên phải là số nguyên.");
                    return;
                }
                hd.IdNhanVien = maNV;

                
                if (!int.TryParse(txt_IDHTTT.Text.Trim(), out int maTT))
                {
                    MessageBox.Show("Mã thanh toán phải là số nguyên.");
                    return;
                }
                hd.IdHinhThucThanhToan = maTT;


				hd.NgayBan = DateOnly.FromDateTime(dtpNgayBan.Value);


				hd.TrangThai = txtTrangThai.Text.Trim();

                db.HoaDons.Add(hd);
                db.SaveChanges();

                MessageBox.Show("Thêm hóa đơn thành công!");
                HoaDon(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message);
            }
        }

        private void txtMaHoaDon_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgHoaDon.Rows[e.RowIndex];

                txtMaHoaDon.Text = row.Cells["MaHoaDon"].Value.ToString();
                txtMaKhachHang.Text = row.Cells["MaKhachHang"].Value.ToString();
                txt_IDNhanVien.Text = row.Cells["ID_NhanVien"].Value.ToString();
                txt_IDHTTT.Text = row.Cells["ID_HinhThucThanhToan"].Value.ToString();
                txtTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
				if (row.Cells["NgayBan"].Value != DBNull.Value)
				{
					DateTime ngayBanDateTime = (DateTime)row.Cells["NgayBan"].Value;
					DateOnly dateOnly = DateOnly.FromDateTime(ngayBanDateTime);
					dtpNgayBan.Value = dateOnly.ToDateTime(TimeOnly.MinValue);
				}
				else
				{
					// Gán giá trị mặc định hoặc xử lý theo yêu cầu
					dtpNgayBan.Value = DateTime.Now; // hoặc để trống tùy mục đích
				}
			}
			dgHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgHoaDon.RowHeadersVisible = false;
			dgHoaDon.ReadOnly = true; // Không cho sửa trực tiếp
			dgHoaDon.AllowUserToAddRows = false;
		}

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
