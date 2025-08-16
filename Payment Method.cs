using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QRCoder;

namespace Nhom02_CircleK_DA01
{
	public partial class FormPaymentMethod : Form
	{
		private DataTable selectedProducts = new DataTable();

		public FormPaymentMethod()
		{
			InitializeComponent();
			InitializeSelectedProductsTable();
		}

		private void FormPaymentMethod_Load(object sender, EventArgs e)
		{
			LoadProducts();
			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView1.RowHeadersVisible = false;
			dataGridView1.ReadOnly = true; // Không cho sửa trực tiếp
			dataGridView1.AllowUserToAddRows = false;
		}

		private void LoadProducts()
		{
			string connectionString = "Data Source=DESKTOP-G3T8RP4\\HOANGNV;Initial Catalog=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True";

			using (SqlConnection con = new SqlConnection(connectionString))
			{
				string query = "SELECT TenSanPham FROM SanPham";
				SqlCommand cmd = new SqlCommand(query, con);
				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				cbFullFood.DataSource = dt;
				cbFullFood.DisplayMember = "TenSanPham";
			}
		}

		private void InitializeSelectedProductsTable()
		{
			selectedProducts.Columns.Add("ID_SanPham", typeof(int));
			selectedProducts.Columns.Add("TenSanPham", typeof(string));
			selectedProducts.Columns.Add("GiaBan", typeof(decimal));
			selectedProducts.Columns.Add("ID_KhuyenMai", typeof(int));
			selectedProducts.Columns.Add("SoLuong", typeof(int));            // Tồn kho từ SanPhamChiTiet
			selectedProducts.Columns.Add("SoLuongDaChon", typeof(int));      // Người dùng đã chọn

			dataGridView1.DataSource = selectedProducts;
		}

		private void cbFullFood_SelectionChangeCommitted(object sender, EventArgs e)
		{
			string tenSanPham = cbFullFood.Text;
			AddProductToGrid(tenSanPham);
		}

		private void AddProductToGrid(string tenSanPham)
		{

			string connectionString = "Data Source=DESKTOP-G3T8RP4\\HOANGNV;Initial Catalog=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True";

			using (SqlConnection con = new SqlConnection(connectionString))
			{
				string query = @"
				SELECT sp.ID_SanPham, sp.TenSanPham, sp.GiaBan, sp.ID_KhuyenMai, ct.SoLuong
				FROM SanPham sp
				JOIN SanPhamChiTiet ct ON sp.ID_SanPham = ct.ID_SanPham
				WHERE sp.TenSanPham = @TenSanPham";

				SqlCommand cmd = new SqlCommand(query, con);
				cmd.Parameters.AddWithValue("@TenSanPham", tenSanPham);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				if (dt.Rows.Count == 0)
				{
					MessageBox.Show("Không tìm thấy sản phẩm trong cơ sở dữ liệu.");
					return;
				}

				DataRow rowFromDB = dt.Rows[0];
				int id = Convert.ToInt32(rowFromDB["ID_SanPham"]);
				int soLuongTonKho = Convert.ToInt32(rowFromDB["SoLuong"]);

				// Kiểm tra sản phẩm đã có trong DataTable
				foreach (DataRow selectedRow in selectedProducts.Rows)
				{
					if ((int)selectedRow["ID_SanPham"] == id)
					{
						int daChon = (int)selectedRow["SoLuongDaChon"];

						if (daChon < soLuongTonKho)
						{
							selectedRow["SoLuongDaChon"] = daChon + 1;
						}
						else
						{
							MessageBox.Show("Sản phẩm đã hết hàng, vui lòng chọn sản phẩm khác.");
						}
						return;
					}
				}

				// Nếu chưa có sản phẩm, thêm mới
				DataRow newRow = selectedProducts.NewRow();
				newRow["ID_SanPham"] = rowFromDB["ID_SanPham"];
				newRow["TenSanPham"] = rowFromDB["TenSanPham"];
				newRow["GiaBan"] = rowFromDB["GiaBan"];
				newRow["ID_KhuyenMai"] = rowFromDB["ID_KhuyenMai"];
				newRow["SoLuong"] = soLuongTonKho;           // Tồn kho
				newRow["SoLuongDaChon"] = 1;                 // Mặc định chọn 1
				UpdateTotalAmount();
				selectedProducts.Rows.Add(newRow);
				UpdateTotalAmount();
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			string selectedPaymentMethod = "";
			// Đã có biến toàn cục: selectedPaymentMethod = ""
			if (string.IsNullOrEmpty(selectedPaymentMethod))
			{
				MessageBox.Show("Vui lòng chọn hình thức thanh toán!");
				return;
			}

			string connectionString = "Data Source=DESKTOP-G3T8RP4\\HOANGNV;Initial Catalog=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True";

			using (SqlConnection con = new SqlConnection(connectionString))
			{
				con.Open();
				SqlTransaction transaction = con.BeginTransaction();

				try
				{
					foreach (DataRow row in selectedProducts.Rows)
					{
						int idSanPham = (int)row["ID_SanPham"];
						int soLuongDaChon = (int)row["SoLuongDaChon"];
						int soLuongTonKho = (int)row["SoLuong"];

						if (soLuongDaChon > soLuongTonKho)
						{
							MessageBox.Show($"Sản phẩm {row["TenSanPham"]} không đủ tồn kho để bán.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
							transaction.Rollback();
							return;
						}

						string updateQuery = @"
					UPDATE SanPhamChiTiet
					SET SoLuong = SoLuong - @SoLuongDaChon
					WHERE ID_SanPham = @ID_SanPham";

						SqlCommand cmdUpdate = new SqlCommand(updateQuery, con, transaction);
						cmdUpdate.Parameters.AddWithValue("@SoLuongDaChon", soLuongDaChon);
						cmdUpdate.Parameters.AddWithValue("@ID_SanPham", idSanPham);

						int rowsAffected = cmdUpdate.ExecuteNonQuery();

						if (rowsAffected == 0)
						{
							MessageBox.Show($"Cập nhật tồn kho cho sản phẩm {row["TenSanPham"]} thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
							transaction.Rollback();
							return;
						}
					}

					transaction.Commit();

					MessageBox.Show($"Thanh toán thành công bằng {selectedPaymentMethod}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Xóa danh sách chọn sau khi thanh toán
					selectedProducts.Clear();
					UpdateTotalAmount();
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					MessageBox.Show("Lỗi trong quá trình thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow != null)
			{
				int index = dataGridView1.CurrentRow.Index;
				var row = selectedProducts.Rows[index];

				int soLuongTonKho = Convert.ToInt32(row["SoLuong"]);
				int daChon = Convert.ToInt32(row["SoLuongDaChon"]);

				if (daChon < soLuongTonKho)
				{
					row["SoLuongDaChon"] = daChon + 1;
					UpdateTotalAmount();
				}
				else
				{
					MessageBox.Show("Sản phẩm đã hết hàng, vui lòng chọn sản phẩm khác.", "Thông báo");
				}
			}
		}

		private void btnDel_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow != null)
			{
				DialogResult result = MessageBox.Show(
					"Bạn có chắc chắn muốn xóa sản phẩm này?",
					"Xác nhận",
					MessageBoxButtons.OKCancel,
					MessageBoxIcon.Warning);

				if (result == DialogResult.OK)
				{
					int index = dataGridView1.CurrentRow.Index;
					selectedProducts.Rows.RemoveAt(index);
					UpdateTotalAmount();
				}
			}
		}

		private void btnDelAll_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show(
				"Bạn có chắc chắn muốn xóa toàn bộ sản phẩm?",
				"Xác nhận",
				MessageBoxButtons.OKCancel,
				MessageBoxIcon.Warning);

			if (result == DialogResult.OK)
			{
				selectedProducts.Clear();
				UpdateTotalAmount();
			}
		}

		private string selectedPaymentMethod = "";
		private void button6_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Thanh toán thành công bằng Tiền mặt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

			// Xóa danh sách chọn sau khi thanh toán
			selectedProducts.Clear();
			UpdateTotalAmount();
		}

		private void button14_Click(object sender, EventArgs e)
		{
			selectedPaymentMethod = "Chuyển khoản";
		}

		private void UpdateTotalAmount()
		{
			decimal total = 0;

			foreach (DataRow row in selectedProducts.Rows)
			{
				if (row["GiaBan"] != DBNull.Value && row["SoLuongDaChon"] != DBNull.Value)
				{
					decimal giaBan = Convert.ToDecimal(row["GiaBan"]);
					int soLuong = Convert.ToInt32(row["SoLuongDaChon"]);
					total += giaBan * soLuong;
				}
			}

			lblTongTien.Text = "Tổng cộng: " + total.ToString("N0") + " VND";
		}

		private void button11_Click(object sender, EventArgs e)
		{
			if (selectedProducts.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm trước khi thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			selectedPaymentMethod = "Momo";
			decimal totalAmount = TinhTongTien(); // viết hàm này nếu chưa có

			FormQR qrForm = new FormQR(totalAmount, selectedPaymentMethod);
			DialogResult result = qrForm.ShowDialog();
			if (result == DialogResult.OK)
			{
				MessageBox.Show("Hệ thống ghi nhận: Thanh toán hoàn tất qua QR.", "Thông báo");
				selectedProducts.Clear();
				UpdateTotalAmount();
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			if (selectedProducts.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm trước khi thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			selectedPaymentMethod = "VNPay";
			decimal totalAmount = TinhTongTien(); // viết hàm này nếu chưa có

			FormQR qrForm = new FormQR(totalAmount, selectedPaymentMethod);
			DialogResult result = qrForm.ShowDialog();
			if (result == DialogResult.OK)
			{
				MessageBox.Show("Hệ thống ghi nhận: Thanh toán hoàn tất qua QR.", "Thông báo");
				selectedProducts.Clear();
				UpdateTotalAmount();
			}
		}

		private decimal TinhTongTien()
		{
			decimal total = 0;

			foreach (DataRow row in selectedProducts.Rows)
			{
				if (row["GiaBan"] != DBNull.Value && row["SoLuongDaChon"] != DBNull.Value)
				{
					decimal giaBan = Convert.ToDecimal(row["GiaBan"]);
					int soLuong = Convert.ToInt32(row["SoLuongDaChon"]);
					total += giaBan * soLuong;
				}
			}

			return total;
		}

		private void button15_Click(object sender, EventArgs e)
		{
			if (selectedProducts.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm trước khi thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			selectedPaymentMethod = "InternetBanking";
			decimal totalAmount = TinhTongTien(); // viết hàm này nếu chưa có

			FormQR qrForm = new FormQR(totalAmount, selectedPaymentMethod);
			DialogResult result = qrForm.ShowDialog();
			if (result == DialogResult.OK)
			{
				MessageBox.Show("Hệ thống ghi nhận: Thanh toán hoàn tất qua QR.", "Thông báo");
				selectedProducts.Clear();
				UpdateTotalAmount();
			}
		}

		private void button9_Click(object sender, EventArgs e)
		{
			if (selectedProducts.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm trước khi thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			selectedPaymentMethod = "ViKhac";
			decimal totalAmount = TinhTongTien(); // viết hàm này nếu chưa có

			FormQR qrForm = new FormQR(totalAmount, selectedPaymentMethod);
			DialogResult result = qrForm.ShowDialog();
			if (result == DialogResult.OK)
			{
				MessageBox.Show("Hệ thống ghi nhận: Thanh toán hoàn tất qua QR.", "Thông báo");
				selectedProducts.Clear();
				UpdateTotalAmount();
			}
		}

		private void button10_Click(object sender, EventArgs e)
		{
			if (selectedProducts.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm trước khi thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			selectedPaymentMethod = "ZaloPay";
			decimal totalAmount = TinhTongTien(); // viết hàm này nếu chưa có

			FormQR qrForm = new FormQR(totalAmount, selectedPaymentMethod);
			DialogResult result = qrForm.ShowDialog();
			if (result == DialogResult.OK)
			{
				MessageBox.Show("Hệ thống ghi nhận: Thanh toán hoàn tất qua QR.", "Thông báo");
				selectedProducts.Clear();
				UpdateTotalAmount();
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			if (selectedProducts.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm trước khi thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			selectedPaymentMethod = "ShopeePay";
			decimal totalAmount = TinhTongTien(); // viết hàm này nếu chưa có

			FormQR qrForm = new FormQR(totalAmount, selectedPaymentMethod);
			DialogResult result = qrForm.ShowDialog();
			if (result == DialogResult.OK)
			{
				MessageBox.Show("Hệ thống ghi nhận: Thanh toán hoàn tất qua QR.", "Thông báo");
				selectedProducts.Clear();
				UpdateTotalAmount();
			}
		}

		private void button16_Click(object sender, EventArgs e)
		{
			string tenSanPham = txtSearch.Text.Trim();

			if (string.IsNullOrEmpty(tenSanPham))
			{
				MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string connectionString = "Data Source=DESKTOP-G3T8RP4\\HOANGNV;Initial Catalog=CuaHangTienLoi_CircleK;Trusted_Connection=True;TrustServerCertificate=True";

			using (SqlConnection con = new SqlConnection(connectionString))
			{
				string query = @"
            SELECT sp.ID_SanPham, sp.TenSanPham, sp.GiaBan, sp.ID_KhuyenMai, ct.SoLuong
            FROM SanPham sp
            JOIN SanPhamChiTiet ct ON sp.ID_SanPham = ct.ID_SanPham
            WHERE sp.TenSanPham = @TenSanPham";

				SqlCommand cmd = new SqlCommand(query, con);
				cmd.Parameters.AddWithValue("@TenSanPham", tenSanPham);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				if (dt.Rows.Count == 0)
				{
					MessageBox.Show("Sản phẩm không tồn tại. Vui lòng nhập sản phẩm hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				DataRow rowFromDB = dt.Rows[0];
				int id = Convert.ToInt32(rowFromDB["ID_SanPham"]);
				int soLuongTonKho = Convert.ToInt32(rowFromDB["SoLuong"]);

				foreach (DataRow selectedRow in selectedProducts.Rows)
				{
					if ((int)selectedRow["ID_SanPham"] == id)
					{
						int daChon = (int)selectedRow["SoLuongDaChon"];
						if (daChon < soLuongTonKho)
						{
							selectedRow["SoLuongDaChon"] = daChon + 1;
							UpdateTotalAmount();
						}
						else
						{
							MessageBox.Show("Sản phẩm đã hết hàng.", "Thông báo");
						}
						return;
					}
				}

				// Thêm mới
				DataRow newRow = selectedProducts.NewRow();
				newRow["ID_SanPham"] = rowFromDB["ID_SanPham"];
				newRow["TenSanPham"] = rowFromDB["TenSanPham"];
				newRow["GiaBan"] = rowFromDB["GiaBan"];
				newRow["ID_KhuyenMai"] = rowFromDB["ID_KhuyenMai"];
				newRow["SoLuong"] = soLuongTonKho;
				newRow["SoLuongDaChon"] = 1;
				selectedProducts.Rows.Add(newRow);
				UpdateTotalAmount();
			}

			txtSearch.Clear();
		}

		private void button17_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow != null)
			{
				int index = dataGridView1.CurrentRow.Index;
				DataRow row = selectedProducts.Rows[index];

				int currentQty = Convert.ToInt32(row["SoLuongDaChon"]);
				if (currentQty > 1)
				{
					row["SoLuongDaChon"] = currentQty - 1;
				}
				else
				{
					DialogResult result = MessageBox.Show("Số lượng chỉ còn 1. Bạn có muốn xóa sản phẩm khỏi danh sách?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
					if (result == DialogResult.Yes)
					{
						selectedProducts.Rows.RemoveAt(index);
					}
				}

				UpdateTotalAmount();
			}
		}
	}
}
