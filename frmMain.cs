using QuanLyBanHang.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Class.Functions.Connect(); //Mở kết nối
            if (Functions.TrueFalseConnect)
            {
                mnuLabelSanSang.Text = "Đã sẵn sàng";
            }else
            {
                mnuLabelSanSang.Text = "Không sẵn sàng";
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            frmDMKhachHang frmDMKhachHang = new frmDMKhachHang();
            frmDMKhachHang.MdiParent = this;
            frmDMKhachHang.Show();
        }

        private void trợGiúpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Class.Functions.Disconnect(); //Đóng kết nối
            Application.Exit(); //Thoát
        }

        private void mnuChatLieu_Click(object sender, EventArgs e)
        {
            frmDMChatLieu frmDMChatLieu = new frmDMChatLieu();
            frmDMChatLieu.ShowDialog();
        }

        private void mnuHangHoa_Click(object sender, EventArgs e)
        {
            frmDMHangHoa frmDMHangHoa = new frmDMHangHoa();
            frmDMHangHoa.MdiParent = this; //thiết lập form con luôn nằm trong form cha => thiết lập form frmDMHangHoa nhận form frmMain là form cha
            frmDMHangHoa.Show();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            frmDMNhanvien frmDMNhanvien = new frmDMNhanvien();
            frmDMNhanvien.MdiParent = this;
            frmDMNhanvien.Show();
        }

        private void mnuDanhMuc_Click(object sender, EventArgs e)
        {

        }

        private void mnuHoaDonBan_Click(object sender, EventArgs e)
        {
            frmHoaDonBan frmHoaDonBan = new frmHoaDonBan();
            frmHoaDonBan.MdiParent = this;
            frmHoaDonBan.Show();
        }

        private void mnuVaiNet_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phần mềm quản lý bán hàng 1.0", "Thông tin phần mềm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuLabelSanSang_Click(object sender, EventArgs e)
        {

        }
    }
}
