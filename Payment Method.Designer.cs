namespace Nhom02_CircleK_DA01
{
	partial class FormPaymentMethod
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
			dataGridView1 = new DataGridView();
			panel1 = new Panel();
			panel2 = new Panel();
			label2 = new Label();
			button15 = new Button();
			button11 = new Button();
			button10 = new Button();
			button9 = new Button();
			button8 = new Button();
			button7 = new Button();
			button6 = new Button();
			panel4 = new Panel();
			label10 = new Label();
			cbFullFood = new ComboBox();
			label9 = new Label();
			label8 = new Label();
			label7 = new Label();
			label6 = new Label();
			label5 = new Label();
			dateTimePicker1 = new DateTimePicker();
			label4 = new Label();
			label3 = new Label();
			panel3 = new Panel();
			button17 = new Button();
			txtSearch = new TextBox();
			button16 = new Button();
			lblTongTien = new Label();
			btnCancel = new Button();
			btnDelAll = new Button();
			btnDel = new Button();
			btnPay = new Button();
			btnQty = new Button();
			((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
			panel1.SuspendLayout();
			panel2.SuspendLayout();
			panel4.SuspendLayout();
			panel3.SuspendLayout();
			SuspendLayout();
			// 
			// dataGridView1
			// 
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView1.Location = new Point(12, 147);
			dataGridView1.Name = "dataGridView1";
			dataGridView1.RowHeadersWidth = 51;
			dataGridView1.Size = new Size(718, 408);
			dataGridView1.TabIndex = 1;
			// 
			// panel1
			// 
			panel1.BackColor = Color.LightSkyBlue;
			panel1.Controls.Add(panel2);
			panel1.Controls.Add(panel4);
			panel1.Controls.Add(label9);
			panel1.Controls.Add(label8);
			panel1.Controls.Add(label7);
			panel1.Controls.Add(label6);
			panel1.Controls.Add(label5);
			panel1.Controls.Add(dateTimePicker1);
			panel1.Controls.Add(label4);
			panel1.Controls.Add(label3);
			panel1.Controls.Add(panel3);
			panel1.Controls.Add(lblTongTien);
			panel1.Controls.Add(btnCancel);
			panel1.Controls.Add(btnDelAll);
			panel1.Controls.Add(btnDel);
			panel1.Controls.Add(btnPay);
			panel1.Controls.Add(btnQty);
			panel1.Controls.Add(dataGridView1);
			panel1.Location = new Point(0, 1);
			panel1.Name = "panel1";
			panel1.Size = new Size(1165, 926);
			panel1.TabIndex = 2;
			// 
			// panel2
			// 
			panel2.Controls.Add(label2);
			panel2.Controls.Add(button15);
			panel2.Controls.Add(button11);
			panel2.Controls.Add(button10);
			panel2.Controls.Add(button9);
			panel2.Controls.Add(button8);
			panel2.Controls.Add(button7);
			panel2.Controls.Add(button6);
			panel2.Location = new Point(12, 606);
			panel2.Name = "panel2";
			panel2.Size = new Size(551, 379);
			panel2.TabIndex = 22;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.Transparent;
			label2.Location = new Point(126, 10);
			label2.Name = "label2";
			label2.Size = new Size(320, 41);
			label2.TabIndex = 10;
			label2.Text = "Hình thức thanh toán";
			// 
			// button15
			// 
			button15.BackColor = Color.LimeGreen;
			button15.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			button15.ForeColor = Color.White;
			button15.Location = new Point(152, 95);
			button15.Name = "button15";
			button15.Size = new Size(127, 95);
			button15.TabIndex = 9;
			button15.Text = "Internet Banking";
			button15.UseVisualStyleBackColor = false;
			button15.Click += button15_Click;
			// 
			// button11
			// 
			button11.BackColor = Color.LimeGreen;
			button11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			button11.ForeColor = Color.White;
			button11.Location = new Point(50, 196);
			button11.Name = "button11";
			button11.Size = new Size(123, 79);
			button11.TabIndex = 5;
			button11.Text = "Momo";
			button11.UseVisualStyleBackColor = false;
			button11.Click += button11_Click;
			// 
			// button10
			// 
			button10.BackColor = Color.LimeGreen;
			button10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			button10.ForeColor = Color.White;
			button10.Location = new Point(218, 196);
			button10.Name = "button10";
			button10.Size = new Size(125, 79);
			button10.TabIndex = 4;
			button10.Text = "ZaloPay";
			button10.UseVisualStyleBackColor = false;
			button10.Click += button10_Click;
			// 
			// button9
			// 
			button9.BackColor = Color.LimeGreen;
			button9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			button9.ForeColor = Color.White;
			button9.Location = new Point(417, 95);
			button9.Name = "button9";
			button9.Size = new Size(119, 95);
			button9.TabIndex = 3;
			button9.Text = "Ví điện tử khác";
			button9.UseVisualStyleBackColor = false;
			button9.Click += button9_Click;
			// 
			// button8
			// 
			button8.BackColor = Color.LimeGreen;
			button8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			button8.ForeColor = Color.White;
			button8.Location = new Point(399, 196);
			button8.Name = "button8";
			button8.Size = new Size(120, 79);
			button8.TabIndex = 2;
			button8.Text = "Shopee Pay";
			button8.UseVisualStyleBackColor = false;
			button8.Click += button8_Click;
			// 
			// button7
			// 
			button7.BackColor = Color.LimeGreen;
			button7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			button7.ForeColor = Color.White;
			button7.Location = new Point(284, 95);
			button7.Name = "button7";
			button7.Size = new Size(127, 95);
			button7.TabIndex = 1;
			button7.Text = "VNPay";
			button7.UseVisualStyleBackColor = false;
			button7.Click += button7_Click;
			// 
			// button6
			// 
			button6.BackColor = Color.LimeGreen;
			button6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			button6.ForeColor = Color.White;
			button6.Location = new Point(23, 95);
			button6.Name = "button6";
			button6.Size = new Size(123, 95);
			button6.TabIndex = 0;
			button6.Text = "Tiền mặt";
			button6.UseVisualStyleBackColor = false;
			button6.Click += button6_Click;
			// 
			// panel4
			// 
			panel4.Controls.Add(label10);
			panel4.Controls.Add(cbFullFood);
			panel4.Location = new Point(861, 147);
			panel4.Name = "panel4";
			panel4.Size = new Size(287, 408);
			panel4.TabIndex = 21;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label10.ForeColor = Color.White;
			label10.Location = new Point(3, 63);
			label10.Name = "label10";
			label10.Size = new Size(269, 23);
			label10.TabIndex = 1;
			label10.Text = "Danh sách đồ ăn trong cửa hàng";
			// 
			// cbFullFood
			// 
			cbFullFood.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			cbFullFood.FormattingEnabled = true;
			cbFullFood.Location = new Point(3, 117);
			cbFullFood.Name = "cbFullFood";
			cbFullFood.Size = new Size(281, 31);
			cbFullFood.TabIndex = 0;
			cbFullFood.SelectionChangeCommitted += cbFullFood_SelectionChangeCommitted;
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label9.ForeColor = Color.White;
			label9.Location = new Point(537, 8);
			label9.Name = "label9";
			label9.Size = new Size(320, 41);
			label9.TabIndex = 20;
			label9.Text = "Hình thức thanh toán";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label8.ForeColor = Color.Transparent;
			label8.Location = new Point(667, 75);
			label8.Name = "label8";
			label8.Size = new Size(92, 23);
			label8.TabIndex = 18;
			label8.Text = "Ngày bán:";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label7.ForeColor = Color.Transparent;
			label7.Location = new Point(364, 59);
			label7.Name = "label7";
			label7.Size = new Size(184, 23);
			label7.TabIndex = 17;
			label7.Text = "Số biên lai: 00000194";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label6.ForeColor = Color.Transparent;
			label6.Location = new Point(364, 99);
			label6.Name = "label6";
			label6.Size = new Size(249, 23);
			label6.TabIndex = 16;
			label6.Text = "Thu ngân: Nguyễn Văn Hoàng";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label5.ForeColor = Color.Transparent;
			label5.Location = new Point(62, 103);
			label5.Name = "label5";
			label5.Size = new Size(154, 23);
			label5.TabIndex = 15;
			label5.Text = "Phiên bản: 1.0.5.7";
			// 
			// dateTimePicker1
			// 
			dateTimePicker1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			dateTimePicker1.Location = new Point(766, 70);
			dateTimePicker1.Name = "dateTimePicker1";
			dateTimePicker1.Size = new Size(382, 30);
			dateTimePicker1.TabIndex = 14;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label4.ForeColor = Color.Transparent;
			label4.Location = new Point(62, 59);
			label4.Name = "label4";
			label4.Size = new Size(143, 23);
			label4.TabIndex = 13;
			label4.Text = "Quầy thanh toán";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			label3.ForeColor = Color.Transparent;
			label3.Location = new Point(62, 21);
			label3.Name = "label3";
			label3.Size = new Size(162, 23);
			label3.TabIndex = 12;
			label3.Text = "Cửa hàng: HN2237";
			// 
			// panel3
			// 
			panel3.Controls.Add(button17);
			panel3.Controls.Add(txtSearch);
			panel3.Controls.Add(button16);
			panel3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			panel3.Location = new Point(569, 606);
			panel3.Name = "panel3";
			panel3.Size = new Size(579, 190);
			panel3.TabIndex = 11;
			// 
			// button17
			// 
			button17.BackColor = Color.Gold;
			button17.ForeColor = Color.White;
			button17.Location = new Point(49, 95);
			button17.Name = "button17";
			button17.Size = new Size(473, 52);
			button17.TabIndex = 11;
			button17.Text = "Delete";
			button17.UseVisualStyleBackColor = false;
			button17.Click += button17_Click;
			// 
			// txtSearch
			// 
			txtSearch.Location = new Point(3, 15);
			txtSearch.Name = "txtSearch";
			txtSearch.PlaceholderText = "Vui lòng nhập sản phẩm";
			txtSearch.Size = new Size(473, 30);
			txtSearch.TabIndex = 9;
			// 
			// button16
			// 
			button16.BackColor = Color.Red;
			button16.ForeColor = Color.White;
			button16.Location = new Point(482, 15);
			button16.Name = "button16";
			button16.Size = new Size(95, 30);
			button16.TabIndex = 10;
			button16.Text = "Nhập";
			button16.UseVisualStyleBackColor = false;
			button16.Click += button16_Click;
			// 
			// lblTongTien
			// 
			lblTongTien.AutoSize = true;
			lblTongTien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblTongTien.ForeColor = Color.Transparent;
			lblTongTien.Location = new Point(12, 568);
			lblTongTien.Name = "lblTongTien";
			lblTongTien.Size = new Size(100, 23);
			lblTongTien.TabIndex = 7;
			lblTongTien.Text = "Tổng cộng:";
			// 
			// btnCancel
			// 
			btnCancel.BackColor = Color.Gold;
			btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnCancel.ForeColor = Color.White;
			btnCancel.Location = new Point(752, 437);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(94, 74);
			btnCancel.TabIndex = 6;
			btnCancel.Text = "Cancel";
			btnCancel.UseVisualStyleBackColor = false;
			// 
			// btnDelAll
			// 
			btnDelAll.BackColor = Color.Gold;
			btnDelAll.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnDelAll.ForeColor = Color.White;
			btnDelAll.Location = new Point(752, 359);
			btnDelAll.Name = "btnDelAll";
			btnDelAll.Size = new Size(94, 72);
			btnDelAll.TabIndex = 5;
			btnDelAll.Text = "DelAll";
			btnDelAll.UseVisualStyleBackColor = false;
			btnDelAll.Click += btnDelAll_Click;
			// 
			// btnDel
			// 
			btnDel.BackColor = Color.Gold;
			btnDel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnDel.ForeColor = Color.White;
			btnDel.Location = new Point(752, 289);
			btnDel.Name = "btnDel";
			btnDel.Size = new Size(94, 64);
			btnDel.TabIndex = 4;
			btnDel.Text = "Del";
			btnDel.UseVisualStyleBackColor = false;
			btnDel.Click += btnDel_Click;
			// 
			// btnPay
			// 
			btnPay.BackColor = Color.Red;
			btnPay.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnPay.ForeColor = Color.White;
			btnPay.Location = new Point(752, 219);
			btnPay.Name = "btnPay";
			btnPay.Size = new Size(94, 64);
			btnPay.TabIndex = 3;
			btnPay.Text = "Pay";
			btnPay.UseVisualStyleBackColor = false;
			btnPay.Click += button2_Click;
			// 
			// btnQty
			// 
			btnQty.BackColor = Color.Gold;
			btnQty.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
			btnQty.ForeColor = Color.White;
			btnQty.Location = new Point(752, 147);
			btnQty.Name = "btnQty";
			btnQty.Size = new Size(94, 66);
			btnQty.TabIndex = 2;
			btnQty.Text = "Qty";
			btnQty.UseVisualStyleBackColor = false;
			btnQty.Click += button1_Click;
			// 
			// FormPaymentMethod
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.DodgerBlue;
			ClientSize = new Size(1166, 927);
			Controls.Add(panel1);
			Name = "FormPaymentMethod";
			Text = "Payment Method";
			Load += FormPaymentMethod_Load;
			((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			panel2.ResumeLayout(false);
			panel2.PerformLayout();
			panel4.ResumeLayout(false);
			panel4.PerformLayout();
			panel3.ResumeLayout(false);
			panel3.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView dataGridView1;
		private Panel panel1;
		private Button btnQty;
		private Label lblTongTien;
		private Button btnCancel;
		private Button btnDelAll;
		private Button btnDel;
		private Button btnPay;
		private Panel panel3;
		private TextBox txtSearch;
		private Button button16;
		private Label label5;
		private DateTimePicker dateTimePicker1;
		private Label label4;
		private Label label3;
		private Label label8;
		private Label label7;
		private Label label6;
		private Button button17;
		private Label label9;
		private Panel panel4;
		private Label label10;
		private ComboBox cbFullFood;
		private Panel panel2;
		private Label label2;
		private Button button15;
		private Button button11;
		private Button button10;
		private Button button9;
		private Button button8;
		private Button button7;
		private Button button6;
	}
}