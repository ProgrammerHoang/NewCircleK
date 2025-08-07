namespace ASM22
{
    partial class FormKhachHang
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
            label6 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txt_MaKhachHang = new TextBox();
            txt_TenKhachHang = new TextBox();
            txt_SDT = new TextBox();
            dateTimePicker2 = new DateTimePicker();
            txt_DiaChi = new TextBox();
            button_TimKiem = new Button();
            TimKiem = new TextBox();
            button_Them = new Button();
            dgv_KhachHang = new DataGridView();
            button_Sua = new Button();
            button_Xoa = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_KhachHang).BeginInit();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Magenta;
            label6.Location = new Point(240, 9);
            label6.Name = "label6";
            label6.Size = new Size(340, 38);
            label6.TabIndex = 6;
            label6.Text = "Quản Lý Khách Hàng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 75);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 7;
            label1.Text = "Mã Khách Hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 116);
            label2.Name = "label2";
            label2.Size = new Size(116, 20);
            label2.TabIndex = 8;
            label2.Text = "Tên Khách Hàng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 164);
            label3.Name = "label3";
            label3.Size = new Size(102, 20);
            label3.TabIndex = 9;
            label3.Text = "Số Điện Thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(442, 75);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 10;
            label4.Text = "Ngày Sinh";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(442, 116);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 11;
            label5.Text = "Địa Chỉ";
            // 
            // txt_MaKhachHang
            // 
            txt_MaKhachHang.Location = new Point(165, 72);
            txt_MaKhachHang.Name = "txt_MaKhachHang";
            txt_MaKhachHang.Size = new Size(201, 27);
            txt_MaKhachHang.TabIndex = 12;
            // 
            // txt_TenKhachHang
            // 
            txt_TenKhachHang.Location = new Point(165, 113);
            txt_TenKhachHang.Name = "txt_TenKhachHang";
            txt_TenKhachHang.Size = new Size(201, 27);
            txt_TenKhachHang.TabIndex = 13;
            // 
            // txt_SDT
            // 
            txt_SDT.Location = new Point(165, 157);
            txt_SDT.Name = "txt_SDT";
            txt_SDT.Size = new Size(201, 27);
            txt_SDT.TabIndex = 14;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(573, 75);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(201, 27);
            dateTimePicker2.TabIndex = 15;
            // 
            // txt_DiaChi
            // 
            txt_DiaChi.Location = new Point(573, 113);
            txt_DiaChi.Name = "txt_DiaChi";
            txt_DiaChi.Size = new Size(201, 27);
            txt_DiaChi.TabIndex = 16;
            // 
            // button_TimKiem
            // 
            button_TimKiem.BackColor = Color.Silver;
            button_TimKiem.Location = new Point(442, 160);
            button_TimKiem.Name = "button_TimKiem";
            button_TimKiem.Size = new Size(94, 29);
            button_TimKiem.TabIndex = 20;
            button_TimKiem.Text = "Tìm Kiếm";
            button_TimKiem.UseVisualStyleBackColor = false;
            button_TimKiem.Click += button_TimKiem_Click;
            // 
            // TimKiem
            // 
            TimKiem.Location = new Point(573, 157);
            TimKiem.Name = "TimKiem";
            TimKiem.Size = new Size(201, 27);
            TimKiem.TabIndex = 21;
            // 
            // button_Them
            // 
            button_Them.BackColor = Color.LightGreen;
            button_Them.Location = new Point(20, 206);
            button_Them.Name = "button_Them";
            button_Them.Size = new Size(94, 46);
            button_Them.TabIndex = 22;
            button_Them.Text = "Thêm";
            button_Them.UseVisualStyleBackColor = false;
            button_Them.Click += button_Them_Click;
            // 
            // dgv_KhachHang
            // 
            dgv_KhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_KhachHang.Location = new Point(154, 195);
            dgv_KhachHang.Name = "dgv_KhachHang";
            dgv_KhachHang.RowHeadersWidth = 51;
            dgv_KhachHang.Size = new Size(643, 251);
            dgv_KhachHang.TabIndex = 24;
            dgv_KhachHang.CellContentClick += dgv_KhachHang_CellContentClick_1;
            // 
            // button_Sua
            // 
            button_Sua.BackColor = Color.Cyan;
            button_Sua.Location = new Point(20, 290);
            button_Sua.Name = "button_Sua";
            button_Sua.Size = new Size(94, 46);
            button_Sua.TabIndex = 25;
            button_Sua.Text = "Sửa";
            button_Sua.UseVisualStyleBackColor = false;
            button_Sua.Click += button_Sua_Click;
            // 
            // button_Xoa
            // 
            button_Xoa.BackColor = Color.Tomato;
            button_Xoa.Location = new Point(20, 372);
            button_Xoa.Name = "button_Xoa";
            button_Xoa.Size = new Size(94, 48);
            button_Xoa.TabIndex = 26;
            button_Xoa.Text = "Xóa";
            button_Xoa.UseVisualStyleBackColor = false;
            button_Xoa.Click += button_Xoa_Click;
            // 
            // FormKhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LemonChiffon;
            ClientSize = new Size(802, 450);
            Controls.Add(button_Xoa);
            Controls.Add(button_Sua);
            Controls.Add(dgv_KhachHang);
            Controls.Add(button_Them);
            Controls.Add(TimKiem);
            Controls.Add(button_TimKiem);
            Controls.Add(txt_DiaChi);
            Controls.Add(dateTimePicker2);
            Controls.Add(txt_SDT);
            Controls.Add(txt_TenKhachHang);
            Controls.Add(txt_MaKhachHang);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label6);
            Name = "FormKhachHang";
            Text = "KhachHang";
            Load += FormKhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_KhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txt_MaKhachHang;
        private TextBox txt_TenKhachHang;
        private TextBox txt_SDT;
        private DateTimePicker dateTimePicker2;
        private TextBox txt_DiaChi;
        private Button button_TimKiem;
        private TextBox TimKiem;
        private Button button_Them;
        private DataGridView dgv_KhachHang;
        private Button button_Sua;
        private Button button_Xoa;
    }
}