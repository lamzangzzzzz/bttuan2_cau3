using System;
using System.Windows.Forms;

namespace bttuan2_cau3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboLoaiSP.Items.AddRange(new string[] { "Cà phê", "Trà", "Nước ngọt" });
            cboLoaiSP.SelectedIndex = 0;

            dgvSanPham.ColumnCount = 3;
            dgvSanPham.Columns[0].Name = "Tên sản phẩm";
            dgvSanPham.Columns[1].Name = "Loại sản phẩm";
            dgvSanPham.Columns[2].Name = "Số lượng";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tenSP = txtTenSP.Text.Trim();
            string loaiSP = cboLoaiSP.SelectedItem.ToString();
            int soLuong = (int)numSoLuong.Value;

            if (string.IsNullOrEmpty(tenSP))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                return;
            }

            dgvSanPham.Rows.Add(tenSP, loaiSP, soLuong);
            MessageBox.Show("Thêm sản phẩm thành công!");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTenSP.Clear();
            cboLoaiSP.SelectedIndex = 0;
            numSoLuong.Value = 1;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.SelectedRows.Count > 0)
            {
                dgvSanPham.Rows.RemoveAt(dgvSanPham.SelectedRows[0].Index);
                MessageBox.Show("Đã xóa sản phẩm được chọn!");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }
        }
    }
}
