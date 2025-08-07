namespace DEMO04
{
    partial class FormKhuyenMai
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
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			label5 = new Label();
			label6 = new Label();
			txtmkm = new TextBox();
			txttkm = new TextBox();
			txtptkm = new TextBox();
			txtdkad = new TextBox();
			dtnbd = new DateTimePicker();
			dtnkt = new DateTimePicker();
			panel1 = new Panel();
			datagridviewKM = new DataGridView();
			panel2 = new Panel();
			btnxoa = new Button();
			btnsua = new Button();
			btnthem = new Button();
			btnload = new Button();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)datagridviewKM).BeginInit();
			panel2.SuspendLayout();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label1.ForeColor = Color.FromArgb(64, 64, 64);
			label1.Location = new Point(12, 19);
			label1.Name = "label1";
			label1.Size = new Size(134, 23);
			label1.TabIndex = 2;
			label1.Text = "Mã Khuyến Mãi";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label2.ForeColor = Color.FromArgb(64, 64, 64);
			label2.Location = new Point(12, 78);
			label2.Name = "label2";
			label2.Size = new Size(136, 23);
			label2.TabIndex = 3;
			label2.Text = "Tên Khuyến Mãi";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label3.ForeColor = Color.FromArgb(64, 64, 64);
			label3.Location = new Point(12, 138);
			label3.Name = "label3";
			label3.Size = new Size(124, 23);
			label3.TabIndex = 4;
			label3.Text = "% Khuyến Mãi";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label4.ForeColor = Color.FromArgb(64, 64, 64);
			label4.Location = new Point(515, 19);
			label4.Name = "label4";
			label4.Size = new Size(121, 23);
			label4.TabIndex = 5;
			label4.Text = "Ngày Bắt Đầu";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label5.ForeColor = Color.FromArgb(64, 64, 64);
			label5.Location = new Point(515, 78);
			label5.Name = "label5";
			label5.Size = new Size(127, 23);
			label5.TabIndex = 6;
			label5.Text = "Ngày Kết Thúc";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			label6.ForeColor = Color.FromArgb(64, 64, 64);
			label6.Location = new Point(515, 138);
			label6.Name = "label6";
			label6.Size = new Size(164, 23);
			label6.TabIndex = 7;
			label6.Text = "Điều Kiện Áp Dụng";
			// 
			// txtmkm
			// 
			txtmkm.Location = new Point(162, 19);
			txtmkm.Name = "txtmkm";
			txtmkm.Size = new Size(319, 27);
			txtmkm.TabIndex = 8;
			// 
			// txttkm
			// 
			txttkm.Location = new Point(162, 74);
			txttkm.Name = "txttkm";
			txttkm.Size = new Size(319, 27);
			txttkm.TabIndex = 9;
			// 
			// txtptkm
			// 
			txtptkm.Location = new Point(162, 134);
			txtptkm.Name = "txtptkm";
			txtptkm.Size = new Size(319, 27);
			txtptkm.TabIndex = 10;
			// 
			// txtdkad
			// 
			txtdkad.Location = new Point(704, 138);
			txtdkad.Name = "txtdkad";
			txtdkad.Size = new Size(319, 27);
			txtdkad.TabIndex = 11;
			// 
			// dtnbd
			// 
			dtnbd.Location = new Point(704, 19);
			dtnbd.Name = "dtnbd";
			dtnbd.Size = new Size(319, 27);
			dtnbd.TabIndex = 12;
			// 
			// dtnkt
			// 
			dtnkt.Location = new Point(704, 78);
			dtnkt.Name = "dtnkt";
			dtnkt.Size = new Size(319, 27);
			dtnkt.TabIndex = 13;
			// 
			// panel1
			// 
			panel1.Controls.Add(datagridviewKM);
			panel1.Location = new Point(179, 178);
			panel1.Name = "panel1";
			panel1.Size = new Size(868, 406);
			panel1.TabIndex = 14;
			// 
			// datagridviewKM
			// 
			datagridviewKM.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			datagridviewKM.Location = new Point(5, 3);
			datagridviewKM.Name = "datagridviewKM";
			datagridviewKM.RowHeadersWidth = 51;
			datagridviewKM.Size = new Size(848, 400);
			datagridviewKM.TabIndex = 0;
			datagridviewKM.CellContentClick += datagridviewKM_CellContentClick;
			// 
			// panel2
			// 
			panel2.Controls.Add(btnxoa);
			panel2.Controls.Add(btnsua);
			panel2.Controls.Add(btnthem);
			panel2.Controls.Add(btnload);
			panel2.Location = new Point(3, 178);
			panel2.Name = "panel2";
			panel2.Size = new Size(170, 406);
			panel2.TabIndex = 15;
			// 
			// btnxoa
			// 
			btnxoa.BackColor = SystemColors.ActiveCaption;
			btnxoa.Font = new Font("Britannic Bold", 12F);
			btnxoa.ForeColor = SystemColors.ButtonHighlight;
			btnxoa.Location = new Point(36, 319);
			btnxoa.Name = "btnxoa";
			btnxoa.Size = new Size(130, 69);
			btnxoa.TabIndex = 3;
			btnxoa.Text = "Xóa";
			btnxoa.UseVisualStyleBackColor = false;
			btnxoa.Click += btnxoa_Click;
			// 
			// btnsua
			// 
			btnsua.BackColor = SystemColors.ActiveCaption;
			btnsua.Font = new Font("Britannic Bold", 12F);
			btnsua.ForeColor = SystemColors.ButtonHighlight;
			btnsua.Location = new Point(36, 222);
			btnsua.Name = "btnsua";
			btnsua.Size = new Size(130, 69);
			btnsua.TabIndex = 2;
			btnsua.Text = "Sửa";
			btnsua.UseVisualStyleBackColor = false;
			btnsua.Click += btnsua_Click;
			// 
			// btnthem
			// 
			btnthem.BackColor = SystemColors.ActiveCaption;
			btnthem.Font = new Font("Britannic Bold", 12F);
			btnthem.ForeColor = SystemColors.ButtonHighlight;
			btnthem.Location = new Point(36, 127);
			btnthem.Name = "btnthem";
			btnthem.Size = new Size(130, 69);
			btnthem.TabIndex = 1;
			btnthem.Text = "Thêm";
			btnthem.UseVisualStyleBackColor = false;
			btnthem.Click += btnthem_Click;
			// 
			// btnload
			// 
			btnload.BackColor = SystemColors.ActiveCaption;
			btnload.Font = new Font("Britannic Bold", 12F);
			btnload.ForeColor = SystemColors.ButtonHighlight;
			btnload.Location = new Point(36, 29);
			btnload.Name = "btnload";
			btnload.Size = new Size(130, 69);
			btnload.TabIndex = 0;
			btnload.Text = "Load";
			btnload.UseVisualStyleBackColor = false;
			btnload.Click += btnload_Click;
			// 
			// FormKhuyenMai
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.GradientInactiveCaption;
			ClientSize = new Size(1059, 596);
			Controls.Add(panel2);
			Controls.Add(panel1);
			Controls.Add(dtnkt);
			Controls.Add(dtnbd);
			Controls.Add(txtdkad);
			Controls.Add(txtptkm);
			Controls.Add(txttkm);
			Controls.Add(txtmkm);
			Controls.Add(label6);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "FormKhuyenMai";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Quản Lý Khuyến Mãi";
			panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)datagridviewKM).EndInit();
			panel2.ResumeLayout(false);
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
        private TextBox txtmkm;
        private TextBox txttkm;
        private TextBox txtptkm;
        private TextBox txtdkad;
        private DateTimePicker dtnbd;
        private DateTimePicker dtnkt;
        private Panel panel1;
        private Panel panel2;
        private Button btnxoa;
        private Button btnsua;
        private Button btnthem;
        private Button btnload;
        private DataGridView datagridviewKM;
    }
}