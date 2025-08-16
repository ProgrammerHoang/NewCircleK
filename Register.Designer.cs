namespace Nhom02_CircleK_DA01
{
	partial class FormRegister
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
			panel1 = new Panel();
			lbCombackRegister = new LinkLabel();
			chkAgree = new CheckBox();
			btnRegister = new Button();
			label7 = new Label();
			txtPasswordRegister = new TextBox();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			dtpRegister = new DateTimePicker();
			txtPhoneRegister_KeyPress = new TextBox();
			txtAddressRegister = new TextBox();
			txtNameRegister = new TextBox();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.BackColor = Color.LightSkyBlue;
			panel1.BorderStyle = BorderStyle.Fixed3D;
			panel1.Controls.Add(lbCombackRegister);
			panel1.Controls.Add(chkAgree);
			panel1.Controls.Add(btnRegister);
			panel1.Controls.Add(label7);
			panel1.Controls.Add(txtPasswordRegister);
			panel1.Controls.Add(label5);
			panel1.Controls.Add(label4);
			panel1.Controls.Add(label3);
			panel1.Controls.Add(label2);
			panel1.Controls.Add(label1);
			panel1.Controls.Add(dtpRegister);
			panel1.Controls.Add(txtPhoneRegister_KeyPress);
			panel1.Controls.Add(txtAddressRegister);
			panel1.Controls.Add(txtNameRegister);
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(705, 607);
			panel1.TabIndex = 0;
			// 
			// lbCombackRegister
			// 
			lbCombackRegister.AutoSize = true;
			lbCombackRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lbCombackRegister.Location = new Point(486, 467);
			lbCombackRegister.Name = "lbCombackRegister";
			lbCombackRegister.Size = new Size(99, 23);
			lbCombackRegister.TabIndex = 16;
			lbCombackRegister.TabStop = true;
			lbCombackRegister.Text = "Come back";
			lbCombackRegister.LinkClicked += lbCombackRegister_LinkClicked;
			// 
			// chkAgree
			// 
			chkAgree.AutoSize = true;
			chkAgree.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			chkAgree.Location = new Point(114, 466);
			chkAgree.Name = "chkAgree";
			chkAgree.Size = new Size(350, 27);
			chkAgree.TabIndex = 15;
			chkAgree.Text = "I accept the Terms of Use & Privacy Policy";
			chkAgree.UseVisualStyleBackColor = true;
			// 
			// btnRegister
			// 
			btnRegister.BackColor = Color.Lime;
			btnRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnRegister.ForeColor = Color.White;
			//btnRegister.Image = Properties.Resources.Register;
			btnRegister.ImageAlign = ContentAlignment.MiddleLeft;
			btnRegister.Location = new Point(218, 499);
			btnRegister.Name = "btnRegister";
			btnRegister.Size = new Size(260, 51);
			btnRegister.TabIndex = 14;
			btnRegister.Text = "Register Now";
			btnRegister.UseVisualStyleBackColor = false;
			btnRegister.Click += btnRegister_Click;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label7.Location = new Point(114, 380);
			label7.Name = "label7";
			label7.Size = new Size(88, 23);
			label7.TabIndex = 13;
			label7.Text = "PassWord";
			// 
			// txtPasswordRegister
			// 
			txtPasswordRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtPasswordRegister.Location = new Point(114, 406);
			txtPasswordRegister.Name = "txtPasswordRegister";
			txtPasswordRegister.PasswordChar = '*';
			txtPasswordRegister.PlaceholderText = "Password";
			txtPasswordRegister.Size = new Size(471, 30);
			txtPasswordRegister.TabIndex = 12;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label5.Location = new Point(114, 302);
			label5.Name = "label5";
			label5.Size = new Size(63, 23);
			label5.TabIndex = 9;
			label5.Text = "Adress";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label4.Location = new Point(114, 229);
			label4.Name = "label4";
			label4.Size = new Size(59, 23);
			label4.TabIndex = 8;
			label4.Text = "Phone";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label3.Location = new Point(114, 157);
			label3.Name = "label3";
			label3.Size = new Size(48, 23);
			label3.TabIndex = 7;
			label3.Text = "Date";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label2.Location = new Point(114, 89);
			label2.Name = "label2";
			label2.Size = new Size(57, 23);
			label2.TabIndex = 6;
			label2.Text = "Name";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(256, 30);
			label1.Name = "label1";
			label1.Size = new Size(156, 41);
			label1.TabIndex = 5;
			label1.Text = "REGISTER";
			// 
			// dtpRegister
			// 
			dtpRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			dtpRegister.Location = new Point(114, 183);
			dtpRegister.Name = "dtpRegister";
			dtpRegister.Size = new Size(471, 30);
			dtpRegister.TabIndex = 4;
			// 
			// txtPhoneRegister_KeyPress
			// 
			txtPhoneRegister_KeyPress.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtPhoneRegister_KeyPress.Location = new Point(114, 255);
			txtPhoneRegister_KeyPress.Name = "txtPhoneRegister_KeyPress";
			txtPhoneRegister_KeyPress.PlaceholderText = "Phone Number";
			txtPhoneRegister_KeyPress.Size = new Size(471, 30);
			txtPhoneRegister_KeyPress.TabIndex = 3;
			// 
			// txtAddressRegister
			// 
			txtAddressRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtAddressRegister.Location = new Point(114, 328);
			txtAddressRegister.Name = "txtAddressRegister";
			txtAddressRegister.PlaceholderText = "Address";
			txtAddressRegister.Size = new Size(471, 30);
			txtAddressRegister.TabIndex = 2;
			// 
			// txtNameRegister
			// 
			txtNameRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtNameRegister.Location = new Point(114, 115);
			txtNameRegister.Name = "txtNameRegister";
			txtNameRegister.PlaceholderText = "Name";
			txtNameRegister.Size = new Size(471, 30);
			txtNameRegister.TabIndex = 0;
			// 
			// FormRegister
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(703, 605);
			Controls.Add(panel1);
			Name = "FormRegister";
			Text = "Register";
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel1;
		private Label label1;
		private DateTimePicker dtpRegister;
		private TextBox txtPhoneRegister_KeyPress;
		private TextBox txtAddressRegister;
		private TextBox txtNameRegister;
		private Label label5;
		private Label label4;
		private Label label3;
		private Label label2;
		private Label label7;
		private TextBox txtPasswordRegister;
		private Button btnRegister;
		private CheckBox chkAgree;
		private LinkLabel lbCombackRegister;
	}
}