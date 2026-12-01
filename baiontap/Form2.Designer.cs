namespace baiontap
{
    partial class Form2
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
            lvSinhVien = new ListView();
            colMaSV = new ColumnHeader();
            colHoTen = new ColumnHeader();
            colGioiTinh = new ColumnHeader();
            colNgaySinh = new ColumnHeader();
            colLop = new ColumnHeader();
            colDiemTB = new ColumnHeader();
            colSoTinChi = new ColumnHeader();
            colXepLoai = new ColumnHeader();
            btnQuayLai = new Button();
            btnThoat = new Button();
            ssThongKe = new StatusStrip();
            lblThongKe = new ToolStripStatusLabel();
            ssThongKe.SuspendLayout();
            SuspendLayout();
            // 
            // lvSinhVien
            // 
            lvSinhVien.Columns.AddRange(new ColumnHeader[] { colMaSV, colHoTen, colGioiTinh, colNgaySinh, colLop, colDiemTB, colSoTinChi, colXepLoai });
            lvSinhVien.FullRowSelect = true;
            lvSinhVien.GridLines = true;
            lvSinhVien.Location = new Point(12, 27);
            lvSinhVien.MultiSelect = false;
            lvSinhVien.Name = "lvSinhVien";
            lvSinhVien.Size = new Size(753, 278);
            lvSinhVien.TabIndex = 0;
            lvSinhVien.UseCompatibleStateImageBehavior = false;
            lvSinhVien.View = View.Details;
            // 
            // colMaSV
            // 
            colMaSV.Text = "Mã SV";
            colMaSV.Width = 100;
            // 
            // colHoTen
            // 
            colHoTen.Text = "Họ tên";
            colHoTen.Width = 130;
            // 
            // colGioiTinh
            // 
            colGioiTinh.Text = "Giới tính";
            colGioiTinh.Width = 80;
            // 
            // colNgaySinh
            // 
            colNgaySinh.Text = "Ngày sinh";
            colNgaySinh.Width = 180;
            // 
            // colLop
            // 
            colLop.Text = "Lớp";
            colLop.Width = 80;
            // 
            // colDiemTB
            // 
            colDiemTB.Text = "Điểm trung bình";
            colDiemTB.Width = 90;
            // 
            // colSoTinChi
            // 
            colSoTinChi.Text = "Số tín chỉ";
            colSoTinChi.Width = 100;
            // 
            // colXepLoai
            // 
            colXepLoai.Text = "Xếp loại";
            colXepLoai.Width = 100;
            // 
            // btnQuayLai
            // 
            btnQuayLai.Location = new Point(167, 353);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new Size(112, 65);
            btnQuayLai.TabIndex = 1;
            btnQuayLai.Text = "Quay lại";
            btnQuayLai.UseVisualStyleBackColor = true;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(454, 353);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 65);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // ssThongKe
            // 
            ssThongKe.ImageScalingSize = new Size(20, 20);
            ssThongKe.Items.AddRange(new ToolStripItem[] { lblThongKe });
            ssThongKe.Location = new Point(0, 424);
            ssThongKe.Name = "ssThongKe";
            ssThongKe.Size = new Size(800, 26);
            ssThongKe.TabIndex = 3;
            ssThongKe.Text = "statusStrip1";
            // 
            // lblThongKe
            // 
            lblThongKe.Name = "lblThongKe";
            lblThongKe.Size = new Size(0, 20);
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ssThongKe);
            Controls.Add(btnThoat);
            Controls.Add(btnQuayLai);
            Controls.Add(lvSinhVien);
            Name = "Form2";
            Text = "Danh sách sinh viên";
            FormClosing += Form2_FormClosing;
            ssThongKe.ResumeLayout(false);
            ssThongKe.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvSinhVien;
        private ColumnHeader colMaSV;
        private ColumnHeader colHoTen;
        private ColumnHeader colGioiTinh;
        private ColumnHeader colNgaySinh;
        private ColumnHeader colLop;
        private ColumnHeader colDiemTB;
        private ColumnHeader colSoTinChi;
        private ColumnHeader colXepLoai;
        private Button btnQuayLai;
        private Button btnThoat;
        private StatusStrip ssThongKe;
        private ToolStripStatusLabel lblThongKe;
    }
}