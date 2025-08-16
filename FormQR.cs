using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom02_CircleK_DA01
{
	public partial class FormQR : Form
	{
		private decimal amount;
		private string paymentMethod;
		public FormQR(decimal totalAmount, string method)
		{
			InitializeComponent();
			amount = totalAmount;
			paymentMethod = method;
			GenerateQR();
		}

		private void GenerateQR()
		{
			string qrContent = $"PAYMENT|METHOD={paymentMethod}|AMOUNT={amount}";
			QRCodeGenerator qrGenerator = new QRCodeGenerator();
			QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q);
			QRCode qrCode = new QRCode(qrCodeData);
			Bitmap qrCodeImage = qrCode.GetGraphic(5);

			ptBQRCode.Image = qrCodeImage;
		}

		private void btnXacNhan_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			this.DialogResult = DialogResult.OK;  // Gửi trạng thái OK về form cha
			this.Close();
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show(
				"Bạn có chắc chắn muốn thoát không?",
				"Xác nhận hủy",
				MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question);

			if (result == DialogResult.OK)
			{
				this.DialogResult = DialogResult.Cancel;
				this.Close(); // Đóng form nếu người dùng chọn OK
			}
		}
	}
}
