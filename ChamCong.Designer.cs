namespace DEMO04
{
    partial class FormChamCong
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			label5 = new Label();
			label6 = new Label();
			label7 = new Label();
			txttim = new TextBox();
			panel1 = new Panel();
			btntim = new Button();
			panel2 = new Panel();
			datagridviewKM_CellContentClick = new DataGridView();
			panel3 = new Panel();
			btnXoa = new Button();
			btnSua = new Button();
			btnThem = new Button();
			btnload = new Button();
			dtime = new DateTimePicker();
			txtmnv = new TextBox();
			txtmcc = new TextBox();
			txtgvc = new TextBox();
			txtgc = new TextBox();
			txtgrc = new TextBox();
			panel1.SuspendLayout();
			panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)datagridviewKM_CellContentClick).BeginInit();
			panel3.SuspendLayout();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label1.ForeColor = Color.FromArgb(64, 64, 64);
			label1.Location = new Point(21, 22);
			label1.Name = "label1";
			label1.RightToLeft = RightToLeft.No;
			label1.Size = new Size(133, 23);
			label1.TabIndex = 0;
			label1.Text = "Mã Chấm Công";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label2.ForeColor = Color.FromArgb(64, 64, 64);
			label2.Location = new Point(21, 78);
			label2.Name = "label2";
			label2.RightToLeft = RightToLeft.No;
			label2.Size = new Size(122, 23);
			label2.TabIndex = 1;
			label2.Text = "Mã Nhân Viên";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label3.ForeColor = Color.FromArgb(64, 64, 64);
			label3.Location = new Point(21, 135);
			label3.Name = "label3";
			label3.RightToLeft = RightToLeft.No;
			label3.Size = new Size(134, 23);
			label3.TabIndex = 2;
			label3.Text = "Ngày Làm Việc ";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label4.ForeColor = Color.FromArgb(64, 64, 64);
			label4.Location = new Point(21, 196);
			label4.Name = "label4";
			label4.RightToLeft = RightToLeft.No;
			label4.Size = new Size(97, 23);
			label4.TabIndex = 3;
			label4.Text = "Giờ Vào Ca";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label5.ForeColor = Color.FromArgb(64, 64, 64);
			label5.Location = new Point(21, 262);
			label5.Name = "label5";
			label5.RightToLeft = RightToLeft.No;
			label5.Size = new Size(88, 23);
			label5.TabIndex = 4;
			label5.Text = "Giờ Ra Ca";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label6.ForeColor = Color.FromArgb(64, 64, 64);
			label6.Location = new Point(21, 330);
			label6.Name = "label6";
			label6.RightToLeft = RightToLeft.No;
			label6.Size = new Size(73, 23);
			label6.TabIndex = 5;
			label6.Text = "Ghi Chú";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label7.ForeColor = Color.FromArgb(64, 64, 64);
			label7.Location = new Point(467, 19);
			label7.Name = "label7";
			label7.RightToLeft = RightToLeft.No;
			label7.Size = new Size(158, 23);
			label7.TabIndex = 6;
			label7.Text = "Tìm Mã Nhân Viên";
			// 
			// txttim
			// 
			txttim.Location = new Point(631, 19);
			txttim.Name = "txttim";
			txttim.Size = new Size(176, 27);
			txttim.TabIndex = 12;
			// 
			// panel1
			// 
			panel1.Controls.Add(btntim);
			panel1.Location = new Point(827, 16);
			panel1.Name = "panel1";
			panel1.Size = new Size(94, 30);
			panel1.TabIndex = 14;
			// 
			// btntim
			// 
			btntim.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
			btntim.Location = new Point(0, 1);
			btntim.Name = "btntim";
			btntim.Size = new Size(94, 29);
			btntim.TabIndex = 0;
			btntim.Text = "Tìm kiếm";
			btntim.UseVisualStyleBackColor = true;
			btntim.Click += btntim_Click;
			// 
			// panel2
			// 
			panel2.Controls.Add(datagridviewKM_CellContentClick);
			panel2.Location = new Point(430, 52);
			panel2.Name = "panel2";
			panel2.Size = new Size(629, 544);
			panel2.TabIndex = 15;
			// 
			// datagridviewKM_CellContentClick
			// 
			datagridviewKM_CellContentClick.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			datagridviewKM_CellContentClick.Location = new Point(3, 3);
			datagridviewKM_CellContentClick.Name = "datagridviewKM_CellContentClick";
			datagridviewKM_CellContentClick.RowHeadersWidth = 51;
			datagridviewKM_CellContentClick.Size = new Size(623, 529);
			datagridviewKM_CellContentClick.TabIndex = 0;
			// 
			// panel3
			// 
			panel3.Controls.Add(btnXoa);
			panel3.Controls.Add(btnSua);
			panel3.Controls.Add(btnThem);
			panel3.Controls.Add(btnload);
			panel3.Location = new Point(12, 383);
			panel3.Name = "panel3";
			panel3.Size = new Size(415, 213);
			panel3.TabIndex = 16;
			// 
			// btnXoa
			// 
			btnXoa.BackColor = SystemColors.ActiveCaption;
			btnXoa.Font = new Font("Britannic Bold", 12F);
			btnXoa.ForeColor = SystemColors.ButtonHighlight;
			btnXoa.Location = new Point(256, 131);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(156, 70);
			btnXoa.TabIndex = 7;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = false;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnSua
			// 
			btnSua.BackColor = SystemColors.ActiveCaption;
			btnSua.Font = new Font("Britannic Bold", 12F);
			btnSua.ForeColor = SystemColors.ButtonHighlight;
			btnSua.Location = new Point(9, 131);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(156, 70);
			btnSua.TabIndex = 6;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = false;
			btnSua.Click += btnSua_Click;
			// 
			// btnThem
			// 
			btnThem.BackColor = SystemColors.ActiveCaption;
			btnThem.Font = new Font("Britannic Bold", 12F);
			btnThem.ForeColor = SystemColors.ButtonHighlight;
			btnThem.Location = new Point(256, 23);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(156, 70);
			btnThem.TabIndex = 5;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = false;
			btnThem.Click += btnThem_Click;
			// 
			// btnload
			// 
			btnload.BackColor = SystemColors.ActiveCaption;
			btnload.Font = new Font("Britannic Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnload.ForeColor = SystemColors.ButtonHighlight;
			btnload.Location = new Point(8, 23);
			btnload.Name = "btnload";
			btnload.Size = new Size(156, 70);
			btnload.TabIndex = 1;
			btnload.Text = "Load";
			btnload.UseVisualStyleBackColor = false;
			btnload.Click += btnload_Click;
			// 
			// dtime
			// 
			dtime.Location = new Point(160, 135);
			dtime.Name = "dtime";
			dtime.Size = new Size(247, 27);
			dtime.TabIndex = 13;
			// 
			// txtmnv
			// 
			txtmnv.Location = new Point(160, 75);
			txtmnv.Name = "txtmnv";
			txtmnv.Size = new Size(247, 27);
			txtmnv.TabIndex = 8;
			// 
			// txtmcc
			// 
			txtmcc.Location = new Point(160, 22);
			txtmcc.Name = "txtmcc";
			txtmcc.Size = new Size(247, 27);
			txtmcc.TabIndex = 7;
			// 
			// txtgvc
			// 
			txtgvc.Location = new Point(160, 195);
			txtgvc.Name = "txtgvc";
			txtgvc.Size = new Size(247, 27);
			txtgvc.TabIndex = 9;
			// 
			// txtgc
			// 
			txtgc.Location = new Point(160, 327);
			txtgc.Name = "txtgc";
			txtgc.Size = new Size(247, 27);
			txtgc.TabIndex = 11;
			// 
			// txtgrc
			// 
			txtgrc.Location = new Point(160, 258);
			txtgrc.Name = "txtgrc";
			txtgrc.Size = new Size(247, 27);
			txtgrc.TabIndex = 10;
			// 
			// FormChamCong
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.GradientInactiveCaption;
			ClientSize = new Size(1059, 596);
			Controls.Add(txtgrc);
			Controls.Add(panel3);
			Controls.Add(panel2);
			Controls.Add(txtgc);
			Controls.Add(panel1);
			Controls.Add(txtmcc);
			Controls.Add(txtgvc);
			Controls.Add(txttim);
			Controls.Add(dtime);
			Controls.Add(label7);
			Controls.Add(txtmnv);
			Controls.Add(label6);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "FormChamCong";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Quản Lý Chấm Công";
			panel1.ResumeLayout(false);
			panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)datagridviewKM_CellContentClick).EndInit();
			panel3.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txttim;
        private Panel panel1;
        private Button btntim;
        private Panel panel2;
        private Panel panel3;
        private Button btnload;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DateTimePicker dtime;
        private TextBox txtmnv;
        private TextBox txtmcc;
        private TextBox txtgvc;
        private TextBox txtgc;
        private TextBox txtgrc;
        private DataGridView datagridviewKM_CellContentClick;
    }
}
