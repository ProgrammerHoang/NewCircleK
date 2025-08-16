namespace Nhom02_CircleK_DA01
{
	partial class FormQR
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
			ptBQRCode = new PictureBox();
			btnXacNhan = new Button();
			btnClose = new Button();
			((System.ComponentModel.ISupportInitialize)ptBQRCode).BeginInit();
			SuspendLayout();
			// 
			// ptBQRCode
			// 
			ptBQRCode.Location = new Point(130, 12);
			ptBQRCode.Name = "ptBQRCode";
			ptBQRCode.Size = new Size(286, 195);
			ptBQRCode.TabIndex = 0;
			ptBQRCode.TabStop = false;
			// 
			// btnXacNhan
			// 
			btnXacNhan.BackColor = Color.Lime;
			btnXacNhan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnXacNhan.Location = new Point(130, 226);
			btnXacNhan.Name = "btnXacNhan";
			btnXacNhan.Size = new Size(121, 50);
			btnXacNhan.TabIndex = 1;
			btnXacNhan.Text = "Xác nhận";
			btnXacNhan.UseVisualStyleBackColor = false;
			btnXacNhan.Click += btnXacNhan_Click;
			// 
			// btnClose
			// 
			btnClose.BackColor = Color.Red;
			btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnClose.Location = new Point(295, 226);
			btnClose.Name = "btnClose";
			btnClose.Size = new Size(121, 50);
			btnClose.TabIndex = 2;
			btnClose.Text = "Hủy";
			btnClose.UseVisualStyleBackColor = false;
			btnClose.Click += btnClose_Click;
			// 
			// FormQR
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.LightSkyBlue;
			ClientSize = new Size(565, 303);
			Controls.Add(btnClose);
			Controls.Add(btnXacNhan);
			Controls.Add(ptBQRCode);
			Name = "FormQR";
			Text = "FormQR";
			((System.ComponentModel.ISupportInitialize)ptBQRCode).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private PictureBox ptBQRCode;
		private Button btnXacNhan;
		private Button btnClose;
	}
}