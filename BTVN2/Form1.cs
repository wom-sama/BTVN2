using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void DS_SanPham_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            string sdt = textBox2.Text;

            // Kiểm tra: toàn số, có đúng 10 ký tự và bắt đầu bằng '0'
            if (sdt.Length > 0 && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)) // tránh báo khi còn trống
            {
                if (!(sdt.Length == 10 && sdt.StartsWith("0") && (sdt.All(char.IsDigit))))
                {
                    textBox2.Text = sdt.Remove(sdt.Length - 1);
                    MessageBox.Show(
                        "Vui lòng nhập số điện thoại hợp lệ (10 chữ số, bắt đầu bằng 0).",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    textBox2.Focus();   // Giữ focus lại
                    e.SuppressKeyPress = true; 
                }
            }
        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            // Kiểm tra các trường bắt buộc
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                comboBox1.SelectedIndex == -1 ||   // chưa chọn thanh toán
                DS_SanPham.SelectedIndex == -1) // chưa chọn sản phẩm
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ thông tin trước khi đặt hàng!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return; // Thoát khỏi hàm, không xử lý tiếp
            }
            // Hộp thoại xác nhận
            DialogResult result = MessageBox.Show(
        "Bạn có muốn xác nhận đơn hàng?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Thông báo xác nhận
                MessageBox.Show(
                    "Đơn hàng của bạn đã được xác nhận, xem chi tiết bên phải",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Lấy thông tin khách hàng
                string khachHang = textBox1.Text;
                string dienThoai = textBox2.Text;
                string thanhToan = comboBox1.Text;

                // Ghép thông tin vào RichTextBox (bên phải)
                DonDatHang.Clear();
                DonDatHang.AppendText("Thông tin đặt hàng\n");
                DonDatHang.AppendText("Khách hàng: " + khachHang + "\n");
                DonDatHang.AppendText("Điện thoại: " + dienThoai + "\n");
                DonDatHang.AppendText("Sản phẩm đặt mua:\n");

                foreach (var sp in DS_SanPham.SelectedItems)
                {
                    DonDatHang.AppendText("- " + sp.ToString() + "\n");
                }

                DonDatHang.AppendText("Cách thanh toán: " + thanhToan + "\n");

                // Tạm Khóa các control bên trái
                textBox1.Enabled = false;
                textBox2.Enabled = false;
                DS_SanPham.Enabled = false;
                comboBox1.Enabled = false;
                button1.Enabled = false;
                NutAn.Visible = true; // Hiện nút Sửa đơn hàng 
                NutAn.Enabled = true; // Mở khóa nút Sửa đơn hàng

            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            // khi rời khỏi textbox thì sẽ gửi một sự kiện KeyDown với phím Enter để kiểm tra
            KeyEventArgs args = new KeyEventArgs(Keys.Enter);
            textBox2_KeyDown(sender, args);
        }

        private void NutAn_MouseClick(object sender, MouseEventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Bạn có muốn sửa thông tin không?",
       "Chỉnh sửa",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.Yes)
            {
                // Mở khóa lại các control
               textBox1.Enabled = true;
                textBox2.Enabled = true;
                DS_SanPham.Enabled = true;
                comboBox1.Enabled = true;
                button1.Enabled = true;
                NutAn.Enabled = false; // Khóa nút Sửa đơn hàng
                // Ẩn nút chỉnh sửa
                NutAn.Visible = false;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Bạn có thật sự muốn hủy đơn và thoát chương trình?",
       "Xác nhận thoát",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.No)
            {
                e.Cancel = true; // Ngăn không cho đóng Form
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}