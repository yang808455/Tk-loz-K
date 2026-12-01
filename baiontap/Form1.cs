using System.Globalization;

namespace baiontap
{
    public partial class Form1 : Form
    {
        List<SinhVien> danhSachSV = new List<SinhVien>();
        Random random = new Random();
        public Form1()
        {
            InitializeComponent();
            txtMaSV.Text = TaoMaSV();

        }
        private string TaoMaSV()
        {
            string ma;
            do
            {
                ma = "SV" + random.Next(10000, 100000);
            }
            while (danhSachSV.Exists(sv => sv.MaSV == ma));

            return ma;
        }
        private string ChuanHoaTen(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            string[] words = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];
                if (!string.IsNullOrEmpty(word))
                {
                    words[i] = char.ToUpper(word[0]) + word.Substring(1).ToLower();
                }
            }
            return string.Join(" ", words);
        }

        private void txtHoTen_Leave(object sender, EventArgs e)
        {
            txtHoTen.Text = ChuanHoaTen(txtHoTen.Text);
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            txtHoTen.Text = ChuanHoaTen(txtHoTen.Text);
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || !txtHoTen.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("Họ tên không hợp lệ! Vui lòng chỉ nhập chữ cái.");
                txtHoTen.Focus();
                return;
            }
            if (!radNam.Checked && !radNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return;
            }
            if (cboLop.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                MessageBox.Show("Vui lòng nhập điểm trung bình!");
                txtDiemTB.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSoTinChi.Text))
            {
                MessageBox.Show("Vui lòng nhập số tín chỉ!");
                txtSoTinChi.Focus();
                return;
            }
            if (!double.TryParse(txtDiemTB.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double diemTB) || diemTB < 0 || diemTB > 10)
            {
                MessageBox.Show("Điểm trung bình không hợp lệ (0 - 10)!");
                txtDiemTB.Focus();
                return;
            }
            if (!int.TryParse(txtSoTinChi.Text, out int soTinChi) || soTinChi < 0)
            {
                MessageBox.Show("Số tín chỉ không hợp lệ!");
                txtSoTinChi.Focus();
                return;
            }
            string maSV = txtMaSV.Text;
            string hoTen = txtHoTen.Text;
            string gioiTinh = radNam.Checked ? "Nam" : "Nữ";
            DateTime ngaySinh = dtpNgaySinh.Value;
            string lop = cboLop.Text;
            SinhVien sv = new SinhVien()
            {
                MaSV = maSV,
                TenSV = hoTen,
                GioiTinh = gioiTinh,
                NgaySinh = ngaySinh,
                Lop = lop,
                DiemTB = diemTB,
                SoTinChi = soTinChi
            };
            danhSachSV.Add(sv);

            // Reset form nhập liệu cho sinh viên tiếp theo
            txtMaSV.Text = TaoMaSV();
            txtHoTen.Clear();
            radNam.Checked = false;
            radNu.Checked = false;
            dtpNgaySinh.Value = DateTime.Now;
            cboLop.SelectedIndex = -1;
            txtDiemTB.Clear();
            txtSoTinChi.Clear();

            Form2 f2 = new Form2(danhSachSV, this);
            f2.Show();
            this.Hide();
        }

        private void txtDiemTB_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && txtDiemTB.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtHoTen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }

        private void txtSoTinChi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có muốn thoát chương trình ko", "Thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
                );
            if (kq == DialogResult.Yes) 
                Close();
        }
    }
}
