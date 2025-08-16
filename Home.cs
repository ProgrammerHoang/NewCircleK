using ASM22;
using DEMO04;
using DEMOCC01;
using dua1C_;
using duan1_cuahangtienloi;

namespace Nhom02_CircleK_DA01
{
	public partial class FormHome : Form
	{
		private Button currentButton;
		private Button random;
		private int tempIndex;
		public FormHome()
		{
			InitializeComponent();
			// Làm form full màn hình và không viền (nếu muốn giữ tiêu đề, bỏ dòng dưới)
			//this.FormBorderStyle = FormBorderStyle.None;
			//this.WindowState = FormWindowState.Maximized;

			// Loại bỏ mọi khoảng trắng ngoài ý muốn
			this.Padding = new Padding(0);
			panel1.Margin = new Padding(0);
			panel1.Padding = new Padding(0);
			panelBody.Margin = new Padding(0);
			panelBody.Padding = new Padding(0);
		}

		private Form currentFormChild;

		private void OpenChildForm(Form childForm)
		{
			if (currentFormChild != null)
			{
				currentFormChild.Close();
			}

			currentFormChild = childForm;
			childForm.TopLevel = false;
			childForm.FormBorderStyle = FormBorderStyle.None;
			childForm.Dock = DockStyle.Fill;
			panelBody.Controls.Add(childForm);
			panelBody.Tag = childForm;
			childForm.BringToFront();
			childForm.Show();
		}
		private void Form1_Load(object sender, EventArgs e)
		{

		}

		private void btnExitHome_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show(
				"Bạn chắc chắn muốn thoát khỏi ứng dụng?",
				"Xác nhận thoát",
				MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question
			);

			if (result == DialogResult.OK)
			{
				Application.Exit();
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormGoodsReceipt());
		}

		private void button7_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormPaymentMethod());
		}

		private void button6_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormKhuyenMai());
		}

		private void button1_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormQLChamCong());
		}

		private void button8_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormNhanVien());
		}

		private void button3_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormKhachHang());
		}

		private void btnProduct_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormQLSanPham());
		}

		private void button4_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormHoaDon());
		}

		private void button5_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormHoaDonChiTiet());
		}

		private void button9_Click(object sender, EventArgs e)
		{
			OpenChildForm(new FormAccountManagement());
		}
	}
}
