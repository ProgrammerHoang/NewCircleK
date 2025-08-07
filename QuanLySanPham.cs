using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace DuAn1_CuaHangTienLoiCircleK
{
	public partial class FormQuanLySanPham : Form
	{
		private string connectionString = @"Data Source=DESKTOP-G3T8RP4\HOANGNV;Initial Catalog=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True;";

		public FormQuanLySanPham()
		{
			InitializeComponent();
		}

		private void QuanLySanPham_Load(object sender, EventArgs e)
		{
			LoadSanPham();
			LoadComboBoxKhuyenMai();
		}

		private void LoadSanPham()
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = @"SELECT sp.IdSanPham, sp.TenSanPham, sp.GiaBan, km.TenKhuyenMai 
                                 FROM SanPham sp
                                 LEFT JOIN KhuyenMai km ON sp.ID_KhuyenMai = km.ID_KhuyenMai";

				SqlDataAdapter da = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				dgvSP.DataSource = dt;
			}
		}

		private void LoadComboBoxKhuyenMai()
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT ID_KhuyenMai, TenKhuyenMai FROM KhuyenMai";
				SqlDataAdapter da = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				comboBoxKMSP.DataSource = dt;
				comboBoxKMSP.DisplayMember = "TenKhuyenMai";
				comboBoxKMSP.ValueMember = "ID_KhuyenMai";
			}
		}


		private void dgvSP_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvSP.Rows[e.RowIndex];
				textBoxIDSP.Text = row.Cells["IdSanPham"].Value.ToString();
				textBoxTenSP.Text = row.Cells["TenSanPham"].Value.ToString();
				textBoxGiaSP.Text = row.Cells["GiaBan"].Value.ToString();

				comboBoxKMSP.Text = row.Cells["TenKhuyenMai"].Value.ToString();
				LoadChiTietSanPham(Convert.ToInt32(textBoxIDSP.Text));
			}
		}

		private void LoadChiTietSanPham(int idSanPham)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = @"SELECT ct.HanSuDung, ct.SoLuong, ct.DonViTinh, ct.MoTa
                                 FROM SanPhamChiTiet ct
                                 WHERE ct.IdSanPham = @id";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@id", idSanPham);

				conn.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				if (reader.Read())
				{
					textBoxHSD.Text = reader["HanSuDung"].ToString();
					textBoxSL.Text = reader["SoLuong"].ToString();
					textBoxDVT.Text = reader["DonViTinh"].ToString();
					textBoxMT.Text = reader["MoTa"].ToString();
				}
				else
				{
					textBoxHSD.Clear();
					textBoxSL.Clear();
					textBoxDVT.Clear();
					textBoxMT.Clear();
				}
				conn.Close();
			}
		}

		private void buttonThem_Click(object sender, EventArgs e)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				SqlTransaction transaction = conn.BeginTransaction();

				try
				{
					string querySP = "INSERT INTO SanPham (TenSanPham, GiaBan, ID_KhuyenMai) VALUES (@ten, @gia, @km); SELECT SCOPE_IDENTITY();";
					SqlCommand cmdSP = new SqlCommand(querySP, conn, transaction);
					cmdSP.Parameters.AddWithValue("@ten", textBoxTenSP.Text);
					cmdSP.Parameters.AddWithValue("@gia", decimal.Parse(textBoxGiaSP.Text));
					cmdSP.Parameters.AddWithValue("@km", comboBoxKMSP.SelectedValue);

					int idSanPham = Convert.ToInt32(cmdSP.ExecuteScalar());

					string queryCT = @"INSERT INTO SanPhamChiTiet (IdSanPham, HanSuDung, SoLuong, DonViTinh, MoTa)
                                       VALUES (@id, @hsd, @sl, @dvt, @mota)";
					SqlCommand cmdCT = new SqlCommand(queryCT, conn, transaction);
					cmdCT.Parameters.AddWithValue("@id", idSanPham);
					cmdCT.Parameters.AddWithValue("@hsd", textBoxHSD.Text);
					cmdCT.Parameters.AddWithValue("@sl", int.Parse(textBoxSL.Text));
					cmdCT.Parameters.AddWithValue("@dvt", textBoxDVT.Text);
					cmdCT.Parameters.AddWithValue("@mota", textBoxMT.Text);
					cmdCT.ExecuteNonQuery();

					transaction.Commit();

					LoadSanPham();
					MessageBox.Show("Thêm sản phẩm thành công");
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					MessageBox.Show("Lỗi: " + ex.Message);
				}
			}
		}

		private void buttonSua_Click(object sender, EventArgs e)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				SqlTransaction transaction = conn.BeginTransaction();

				try
				{
					string querySP = @"UPDATE SanPham SET TenSanPham=@ten, GiaBan=@gia, ID_KhuyenMai=@km WHERE IdSanPham=@id";
					SqlCommand cmdSP = new SqlCommand(querySP, conn, transaction);
					cmdSP.Parameters.AddWithValue("@ten", textBoxTenSP.Text);
					cmdSP.Parameters.AddWithValue("@gia", decimal.Parse(textBoxGiaSP.Text));
					cmdSP.Parameters.AddWithValue("@km", comboBoxKMSP.SelectedValue);
					cmdSP.Parameters.AddWithValue("@id", int.Parse(textBoxIDSP.Text));
					cmdSP.ExecuteNonQuery();

					string queryCT = @"UPDATE SanPhamChiTiet SET HanSuDung=@hsd, SoLuong=@sl, DonViTinh=@dvt, MoTa=@mota
                                       WHERE IdSanPham=@id";
					SqlCommand cmdCT = new SqlCommand(queryCT, conn, transaction);
					cmdCT.Parameters.AddWithValue("@hsd", textBoxHSD.Text);
					cmdCT.Parameters.AddWithValue("@sl", int.Parse(textBoxSL.Text));
					cmdCT.Parameters.AddWithValue("@dvt", textBoxDVT.Text);
					cmdCT.Parameters.AddWithValue("@mota", textBoxMT.Text);
					cmdCT.Parameters.AddWithValue("@id", int.Parse(textBoxIDSP.Text));
					cmdCT.ExecuteNonQuery();

					transaction.Commit();

					LoadSanPham();
					MessageBox.Show("Sửa sản phẩm thành công");
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					MessageBox.Show("Lỗi: " + ex.Message);
				}
			}
		}

		private void buttonXoa_Click(object sender, EventArgs e)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				SqlTransaction transaction = conn.BeginTransaction();

				try
				{
					string queryCT = "DELETE FROM SanPhamChiTiet WHERE IdSanPham = @id";
					SqlCommand cmdCT = new SqlCommand(queryCT, conn, transaction);
					cmdCT.Parameters.AddWithValue("@id", int.Parse(textBoxIDSP.Text));
					cmdCT.ExecuteNonQuery();

					string querySP = "DELETE FROM SanPham WHERE IdSanPham = @id";
					SqlCommand cmdSP = new SqlCommand(querySP, conn, transaction);
					cmdSP.Parameters.AddWithValue("@id", int.Parse(textBoxIDSP.Text));
					cmdSP.ExecuteNonQuery();

					transaction.Commit();
					LoadSanPham();
					MessageBox.Show("Xóa sản phẩm thành công");
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					MessageBox.Show("Lỗi: " + ex.Message);
				}
			}
		}

		private void buttonLM_Click(object sender, EventArgs e)
		{
			textBoxIDSP.Clear();
			textBoxTenSP.Clear();
			textBoxGiaSP.Clear();
			textBoxHSD.Clear();
			textBoxSL.Clear();
			textBoxDVT.Clear();
			textBoxMT.Clear();
			comboBoxKMSP.SelectedIndex = 0;
			LoadSanPham();
		}
	}
}
