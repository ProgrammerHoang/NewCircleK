namespace Nhom02_CircleK_DA01
{
	partial class FormLogin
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
			panel1 = new Panel();
			panel2 = new Panel();
			pictureBox1 = new PictureBox();
			linkLabel3 = new LinkLabel();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			linkLabel2 = new LinkLabel();
			linkLabel1 = new LinkLabel();
			btnLogin = new Button();
			txtPasswordLogin = new TextBox();
			txtLoginName = new TextBox();
			panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
			panel1.BorderStyle = BorderStyle.Fixed3D;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(476, 616);
			panel1.TabIndex = 0;
			// 
			// panel2
			// 
			panel2.BackColor = Color.LightSkyBlue;
			panel2.BorderStyle = BorderStyle.Fixed3D;
			panel2.Controls.Add(pictureBox1);
			panel2.Controls.Add(linkLabel3);
			panel2.Controls.Add(label3);
			panel2.Controls.Add(label2);
			panel2.Controls.Add(label1);
			panel2.Controls.Add(linkLabel2);
			panel2.Controls.Add(linkLabel1);
			panel2.Controls.Add(btnLogin);
			panel2.Controls.Add(txtPasswordLogin);
			panel2.Controls.Add(txtLoginName);
			panel2.Location = new Point(473, 0);
			panel2.Name = "panel2";
			panel2.Size = new Size(983, 616);
			panel2.TabIndex = 1;
			// 
			// pictureBox1
			// 
			pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
			pictureBox1.Location = new Point(87, 74);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(359, 150);
			pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			pictureBox1.TabIndex = 10;
			pictureBox1.TabStop = false;
			// 
			// linkLabel3
			// 
			linkLabel3.AutoSize = true;
			linkLabel3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			linkLabel3.Location = new Point(205, 561);
			linkLabel3.Name = "linkLabel3";
			linkLabel3.Size = new Size(41, 20);
			linkLabel3.TabIndex = 9;
			linkLabel3.TabStop = true;
			linkLabel3.Text = "Exit";
			linkLabel3.LinkClicked += linkLabel3_LinkClicked;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label3.Location = new Point(205, 19);
			label3.Name = "label3";
			label3.Size = new Size(110, 41);
			label3.TabIndex = 8;
			label3.Text = "LOGIN";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.Location = new Point(35, 329);
			label2.Name = "label2";
			label2.Size = new Size(85, 23);
			label2.TabIndex = 7;
			label2.Text = "Password";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(35, 261);
			label1.Name = "label1";
			label1.Size = new Size(102, 23);
			label1.TabIndex = 6;
			label1.Text = "LoginName";
			// 
			// linkLabel2
			// 
			linkLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			linkLabel2.AutoSize = true;
			linkLabel2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			linkLabel2.Location = new Point(35, 521);
			linkLabel2.Name = "linkLabel2";
			linkLabel2.Size = new Size(80, 20);
			linkLabel2.TabIndex = 5;
			linkLabel2.TabStop = true;
			linkLabel2.Text = "Register";
			linkLabel2.LinkClicked += linkLabel2_LinkClicked;
			// 
			// linkLabel1
			// 
			linkLabel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			linkLabel1.AutoSize = true;
			linkLabel1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
			linkLabel1.Location = new Point(312, 521);
			linkLabel1.Name = "linkLabel1";
			linkLabel1.Size = new Size(159, 20);
			linkLabel1.TabIndex = 4;
			linkLabel1.TabStop = true;
			linkLabel1.Text = "Forgot password?";
			linkLabel1.LinkClicked += linkLabel1_LinkClicked;
			// 
			// btnLogin
			// 
			btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			btnLogin.BackColor = Color.Lime;
			btnLogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnLogin.ForeColor = Color.White;
			btnLogin.Location = new Point(35, 422);
			btnLogin.Name = "btnLogin";
			btnLogin.Size = new Size(436, 53);
			btnLogin.TabIndex = 3;
			btnLogin.Text = "Login";
			btnLogin.UseVisualStyleBackColor = false;
			btnLogin.Click += btnLogin_Click_1;
			// 
			// txtPasswordLogin
			// 
			txtPasswordLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			txtPasswordLogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtPasswordLogin.Location = new Point(35, 355);
			txtPasswordLogin.Name = "txtPasswordLogin";
			txtPasswordLogin.PasswordChar = '*';
			txtPasswordLogin.PlaceholderText = "Password";
			txtPasswordLogin.Size = new Size(436, 30);
			txtPasswordLogin.TabIndex = 2;
			txtPasswordLogin.TextChanged += textBox2_TextChanged;
			// 
			// txtLoginName
			// 
			txtLoginName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			txtLoginName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			txtLoginName.Location = new Point(35, 287);
			txtLoginName.Name = "txtLoginName";
			txtLoginName.PlaceholderText = "Login Name";
			txtLoginName.Size = new Size(436, 30);
			txtLoginName.TabIndex = 1;
			// 
			// FormLogin
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(985, 616);
			Controls.Add(panel2);
			Controls.Add(panel1);
			Name = "FormLogin";
			Text = "Form2";
			panel2.ResumeLayout(false);
			panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel1;
		private Panel panel2;
		private TextBox txtPasswordLogin;
		private TextBox txtLoginName;
		private LinkLabel linkLabel2;
		private LinkLabel linkLabel1;
		private Button btnLogin;
		private Label label2;
		private Label label1;
		private Label label3;
		private LinkLabel linkLabel3;
		private PictureBox pictureBox1;
	}
}