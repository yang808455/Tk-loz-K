namespace baiontap
{
    partial class Form1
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
            txtMaSV = new TextBox();
            cboLop = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            lblMaSV = new Label();
            lblHoTen = new Label();
            lblGioiTinh = new Label();
            lblNgaySinh = new Label();
            lblLop = new Label();
            lblDiemTB = new Label();
            lblSoTinChi = new Label();
            txtDiemTB = new TextBox();
            txtSoTinChi = new TextBox();
            txtHoTen = new TextBox();
            radNam = new RadioButton();
            radNu = new RadioButton();
            btnHienThi = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(126, 16);
            txtMaSV.MaxLength = 99999;
            txtMaSV.Name = "txtMaSV";
            txtMaSV.ReadOnly = true;
            txtMaSV.Size = new Size(109, 31);
            txtMaSV.TabIndex = 0;
            // 
            // cboLop
            // 
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Items.AddRange(new object[] { "CNTT1", "CNTT2", "QTKD1", "QTKD2" });
            cboLop.Location = new Point(481, 11);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(182, 33);
            cboLop.TabIndex = 1;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "'Ngày' dd 'tháng' MM 'năm' yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(136, 110);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(272, 31);
            dtpNgaySinh.TabIndex = 2;
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(42, 22);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(63, 25);
            lblMaSV.TabIndex = 3;
            lblMaSV.Text = "Mã SV";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(39, 66);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(66, 25);
            lblHoTen.TabIndex = 4;
            lblHoTen.Text = "Họ tên";
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(42, 165);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(78, 25);
            lblGioiTinh.TabIndex = 5;
            lblGioiTinh.Text = "Giới tính";
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(39, 115);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(91, 25);
            lblNgaySinh.TabIndex = 6;
            lblNgaySinh.Text = "Ngày sinh";
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Location = new Point(433, 19);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(42, 25);
            lblLop.TabIndex = 7;
            lblLop.Text = "Lớp";
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(433, 66);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(142, 25);
            lblDiemTB.TabIndex = 8;
            lblDiemTB.Text = "Điểm trung bình";
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(433, 115);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(144, 25);
            lblSoTinChi.TabIndex = 9;
            lblSoTinChi.Text = "Số tín chỉ đã học";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(581, 60);
            txtDiemTB.MaxLength = 4;
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(82, 31);
            txtDiemTB.TabIndex = 10;
            txtDiemTB.KeyPress += txtDiemTB_KeyPress;
            // 
            // txtSoTinChi
            // 
            txtSoTinChi.Location = new Point(583, 109);
            txtSoTinChi.MaxLength = 3;
            txtSoTinChi.Name = "txtSoTinChi";
            txtSoTinChi.Size = new Size(80, 31);
            txtSoTinChi.TabIndex = 11;
            txtSoTinChi.KeyPress += txtSoTinChi_KeyPress;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(126, 63);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(204, 31);
            txtHoTen.TabIndex = 12;
            txtHoTen.KeyPress += txtHoTen_KeyPress;
            txtHoTen.Leave += txtHoTen_Leave;
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Location = new Point(136, 165);
            radNam.Name = "radNam";
            radNam.Size = new Size(75, 29);
            radNam.TabIndex = 13;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new Point(136, 200);
            radNu.Name = "radNu";
            radNu.Size = new Size(61, 29);
            radNu.TabIndex = 14;
            radNu.TabStop = true;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // btnHienThi
            // 
            btnHienThi.Location = new Point(207, 300);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(147, 76);
            btnHienThi.TabIndex = 15;
            btnHienThi.Text = "Hiển thị";
            btnHienThi.UseVisualStyleBackColor = true;
            btnHienThi.Click += btnHienThi_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(461, 300);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(147, 76);
            btnThoat.TabIndex = 16;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnHienThi);
            Controls.Add(radNu);
            Controls.Add(radNam);
            Controls.Add(txtHoTen);
            Controls.Add(txtSoTinChi);
            Controls.Add(txtDiemTB);
            Controls.Add(lblSoTinChi);
            Controls.Add(lblDiemTB);
            Controls.Add(lblLop);
            Controls.Add(lblNgaySinh);
            Controls.Add(lblGioiTinh);
            Controls.Add(lblHoTen);
            Controls.Add(lblMaSV);
            Controls.Add(dtpNgaySinh);
            Controls.Add(cboLop);
            Controls.Add(txtMaSV);
            Name = "Form1";
            Text = "Nhập thông tin sinh viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMaSV;
        private ComboBox cboLop;
        private DateTimePicker dtpNgaySinh;
        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblGioiTinh;
        private Label lblNgaySinh;
        private Label lblLop;
        private Label lblDiemTB;
        private Label lblSoTinChi;
        private TextBox txtDiemTB;
        private TextBox txtSoTinChi;
        private TextBox txtHoTen;
        private RadioButton radNam;
        private RadioButton radNu;
        private Button btnHienThi;
        private Button btnThoat;
    }
}
