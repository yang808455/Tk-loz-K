using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace baiontap
{
    public partial class Form2 : Form
    {
        List<SinhVien> danhSachSV;
        Form1 f1;

        public Form2(List<SinhVien> ds, Form1 form1)
        {
            InitializeComponent();
            danhSachSV = ds;
            f1 = form1;

            foreach (SinhVien sv in danhSachSV)
            {
                string[] data = sv.ToArray();
                string[] info = data[0].Split(" - ");
                string[] diemVaTinChi = data[3].Split(" - ");

                ListViewItem item = new ListViewItem(info[0]);
                item.SubItems.Add(info[1]);
                item.SubItems.Add(info[2]);
                item.SubItems.Add(data[1]);
                item.SubItems.Add(data[2]);
                item.SubItems.Add(diemVaTinChi[0]);
                item.SubItems.Add(diemVaTinChi[1]);
                item.SubItems.Add(data[4]);

                lvSinhVien.Items.Add(item);
            }

            int tongSV = danhSachSV.Count;
            int soKhaGioi = danhSachSV.Count(sv => sv.DiemTB >= 6.5);
            lblThongKe.Text = $"Tổng số sinh viên: {tongSV} – Số sinh viên khá giỏi: {soKhaGioi}";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có muốn thoát chương trình ko", "Thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
                );
            if (kq == DialogResult.Yes) 
                Application.Exit();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            f1.Show();
            this.Close();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !f1.Visible)
            {
                f1.Show();
            }
        }
    }
}
