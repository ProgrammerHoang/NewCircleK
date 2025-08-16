namespace Nhom02_CircleK_DA01
{
	partial class FormHelloGuests
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHelloGuests));
			panel1 = new Panel();
			pictureBox1 = new PictureBox();
			label2 = new Label();
			label1 = new Label();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			panel1.BackColor = Color.Red;
			panel1.BorderStyle = BorderStyle.Fixed3D;
			panel1.Controls.Add(pictureBox1);
			panel1.Controls.Add(label2);
			panel1.Controls.Add(label1);
			panel1.Location = new Point(-1, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(979, 668);
			panel1.TabIndex = 0;
			// 
			// pictureBox1
			// 
			pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
			pictureBox1.Location = new Point(-2, -2);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(979, 535);
			pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			pictureBox1.TabIndex = 2;
			pictureBox1.TabStop = false;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.BackColor = Color.Red;
			label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.Transparent;
			label2.Location = new Point(203, 593);
			label2.Name = "label2";
			label2.Size = new Size(595, 46);
			label2.TabIndex = 1;
			label2.Text = "Chúc quý khách mua sắm vui vẻ ^_^";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.BackColor = Color.Red;
			label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.Transparent;
			label1.Location = new Point(189, 536);
			label1.Name = "label1";
			label1.Size = new Size(628, 46);
			label1.TabIndex = 0;
			label1.Text = "Chào mừng đến với Cửa Hàng Circle K";
			// 
			// FormHelloGuests
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.LightSkyBlue;
			ClientSize = new Size(977, 667);
			Controls.Add(panel1);
			Name = "FormHelloGuests";
			Text = "Chào khách";
			Load += FormHelloGuests_Load;
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel1;
		private Label label2;
		private Label label1;
		private PictureBox pictureBox1;
	}
}