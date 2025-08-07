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
	public partial class FormHelloGuests : Form
	{
		public FormHelloGuests()
		{
			InitializeComponent();
			Label label = new Label()
			{
				Text = "Chào mừng đến với Cửa Hàng Circle K - Chúc khách hàng mua sắm vui vẻ",
				AutoSize = true,
				Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
				ForeColor = System.Drawing.Color.DarkGreen,
				Dock = DockStyle.Fill,
				TextAlign = System.Drawing.ContentAlignment.MiddleCenter
			};
			this.Controls.Add(label);
		}

		private void FormHelloGuests_Load(object sender, EventArgs e)
		{

		}
	}
}
