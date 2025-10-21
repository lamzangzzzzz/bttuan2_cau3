using System.Windows.Forms;

namespace bttuan2_cau3
{
    partial class Form1
    {
        

        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.ComboBox cboLoaiSP;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Label lblTenSP;
        private System.Windows.Forms.Label lblLoaiSP;
        private System.Windows.Forms.Label lblSoLuong;


        private void InitializeComponent()
        {
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.cboLoaiSP = new System.Windows.Forms.ComboBox();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.lblTenSP = new System.Windows.Forms.Label();
            this.lblLoaiSP = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.SuspendLayout();
             
            this.lblTenSP.AutoSize = true;
            this.lblTenSP.Location = new System.Drawing.Point(30, 30);
            this.lblTenSP.Name = "lblTenSP";
            this.lblTenSP.Size = new System.Drawing.Size(95, 20);
            this.lblTenSP.Text = "Tên sản phẩm:";
             
            this.txtTenSP.Location = new System.Drawing.Point(150, 27);
            this.txtTenSP.Size = new System.Drawing.Size(200, 26);
             
            this.lblLoaiSP.AutoSize = true;
            this.lblLoaiSP.Location = new System.Drawing.Point(30, 70);
            this.lblLoaiSP.Name = "lblLoaiSP";
            this.lblLoaiSP.Size = new System.Drawing.Size(100, 20);
            this.lblLoaiSP.Text = "Loại sản phẩm:";
             
            this.cboLoaiSP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiSP.Location = new System.Drawing.Point(150, 67);
            this.cboLoaiSP.Size = new System.Drawing.Size(200, 28);
             
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(30, 110);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(68, 20);
            this.lblSoLuong.Text = "Số lượng:";
             
            this.numSoLuong.Location = new System.Drawing.Point(150, 108);
            this.numSoLuong.Minimum = 1;
            this.numSoLuong.Maximum = 1000;
            this.numSoLuong.Value = 1;
            this.numSoLuong.Size = new System.Drawing.Size(120, 26);
             
            this.btnLuu.Location = new System.Drawing.Point(400, 25);
            this.btnLuu.Size = new System.Drawing.Size(100, 35);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
             
            this.btnLamMoi.Location = new System.Drawing.Point(400, 70);
            this.btnLamMoi.Size = new System.Drawing.Size(100, 35);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
             
            this.btnXoa.Location = new System.Drawing.Point(400, 115);
            this.btnXoa.Size = new System.Drawing.Size(100, 35);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
             
            this.dgvSanPham.Location = new System.Drawing.Point(30, 170);
            this.dgvSanPham.Size = new System.Drawing.Size(470, 220);
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            
            this.ClientSize = new System.Drawing.Size(550, 420);
            this.Controls.Add(this.lblTenSP);
            this.Controls.Add(this.lblLoaiSP);
            this.Controls.Add(this.lblSoLuong);
            this.Controls.Add(this.txtTenSP);
            this.Controls.Add(this.cboLoaiSP);
            this.Controls.Add(this.numSoLuong);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.dgvSanPham);
            this.Text = "Đăng ký sản phẩm";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
