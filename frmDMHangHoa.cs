using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyBanHang.Class;

namespace QuanLyBanHang
{
    public partial class frmDMHangHoa : Form
    {
        DataTable Table_HangHoa;
        public frmDMHangHoa()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void cboMaChatLieu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picAnh_Click(object sender, EventArgs e)
        {

        }

        private void frmDMHangHoa_Load(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM tblChatLieu";
            txtMaHang.Enabled = false;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            btnMo.Enabled = false;
            LoadDataGridView();
            Functions.FillCombo(sql, cboMaChatLieu, "MaChatLieu", "TenChatLieu");
            cboMaChatLieu.SelectedIndex = -1;
            ResetValues();
        }

        private void LoadDataGridView()
        {
            try {
                string sql = "SELECT * FROM tblHang";
                Table_HangHoa = Functions.GetDataToTable(sql);
                dgvHang.DataSource = Table_HangHoa;
                dgvHang.Columns["MaHang"].HeaderText = "Mã hàng";
                dgvHang.Columns["TenHang"].HeaderText = "Tên hàng";
                dgvHang.Columns["MaChatLieu"].HeaderText = "Mã chất liệu";
                dgvHang.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvHang.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập";
                dgvHang.Columns["DonGiaBan"].HeaderText = "Đơn giá bán";
                dgvHang.Columns["Anh"].HeaderText = "Ảnh";
                dgvHang.Columns["GhiChu"].HeaderText = "Ghi chú";
                dgvHang.Columns["MaHang"].Width = 80;
                dgvHang.Columns["TenHang"].Width = 120;
                dgvHang.Columns["MaChatLieu"].Width = 80;
                dgvHang.Columns["SoLuong"].Width = 80;
                dgvHang.Columns["DonGiaNhap"].Width = 120;
                dgvHang.Columns["DonGiaBan"].Width = 120;
                dgvHang.Columns["Anh"].Width = 200;
                dgvHang.Columns["GhiChu"].Width = 300;
                dgvHang.AllowUserToAddRows = false;
                dgvHang.EditMode = DataGridViewEditMode.EditProgrammatically;
            }
            catch
            {

            }
            
        }

        private void ResetValues()
        {
            txtMaHang.Text = "";
            txtTenHang.Text = "";
            cboMaChatLieu.Text = "";
            txtSoLuong.Text = "0";
            txtDonGiaNhap.Text = "0";
            txtDonGiaBan.Text = "0";
            txtAnh.Text = "";
            txtGhiChu.Text = "";
            picAnh.Image = null;
        }

        private void dgvHang_Click(object sender, EventArgs e)
        {
            string MaChatLieu;
            string sql;
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHang.Focus();
                return;
            }
            if (Table_HangHoa.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaHang.Text = dgvHang.CurrentRow.Cells["MaHang"].Value.ToString();
            txtTenHang.Text = dgvHang.CurrentRow.Cells["TenHang"].Value.ToString();
            MaChatLieu = dgvHang.CurrentRow.Cells["MaChatLieu"].Value.ToString();
            sql = "SELECT TenChatLieu FROM tblChatLieu WHERE MaChatLieu = N'" + MaChatLieu + "'";
            cboMaChatLieu.Text = Functions.GetFieldValues(sql);
            txtSoLuong.Text = dgvHang.CurrentRow.Cells["SoLuong"].Value.ToString();
            txtDonGiaNhap.Text = dgvHang.CurrentRow.Cells["DonGiaNhap"].Value.ToString();
            txtDonGiaBan.Text = dgvHang.CurrentRow.Cells["DonGiaBan"].Value.ToString();
            sql = "SELECT Anh FROM tblHang WHERE MaHang = N'" + txtMaHang.Text.Trim() + "'";
            txtAnh.Text = Functions.GetFieldValues(sql);
            try
            {
                picAnh.Image = Image.FromFile(txtAnh.Text);
            }catch (Exception ex)
            {
                MessageBox.Show("Sản phẩm này chưa có ảnh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            sql = "SELECT GhiChu FROM tblHang WHERE MaHang = N'" + txtMaHang.Text.Trim() + "'";
            txtGhiChu.Text = Functions.GetFieldValues(sql);
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoQua.Enabled = true;
            btnMo.Enabled = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            btnMo.Enabled = true;
            ResetValues();
            txtMaHang.Enabled = true;
            txtMaHang.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtMaHang.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập mã hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaHang.Focus();
                return;
            }
            if (txtTenHang.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập tên hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenHang.Focus();
                return;
            }
            if (Functions.CheckNullValueComboBox(cboMaChatLieu))
            {
                MessageBox.Show("Bạn chưa chọn chất liệu hoặc chất liệu bạn nhập vào không tồn tại trong danh sách chất liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaChatLieu.Focus();
                return;
            }
            sql = "SELECT MaHang FROM tblHang WHERE MaHang = N'" + txtMaHang.Text.Trim() + "'";
            if (Functions.CheckKey(sql) == true)
            {
                MessageBox.Show("Mã hàng này đã tồn tại, bạn phải nhập mã hàng khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaHang.Focus();
                return;
            }
            try
            {
                sql = "INSERT INTO tblHang (MaHang, TenHang, MaChatLieu, SoLuong, DonGiaNhap, DonGiaBan, Anh, GhiChu) VALUES (N'" + txtMaHang.Text.Trim() + "',N'" + txtTenHang.Text.Trim() + "',N'" + cboMaChatLieu.SelectedValue.ToString() + "',N'" + Convert.ToSingle(txtSoLuong.Text.Trim()) + "',N'" + Convert.ToSingle(txtDonGiaNhap.Text.Trim()) + "',N'" + Convert.ToSingle(txtDonGiaBan.Text.Trim()) + "',N'" + txtAnh.Text.Trim() + "',N'" + txtGhiChu.Text.Trim() + "')";
            }
            catch
            {
                MessageBox.Show("Bạn nhập sai định sạng số ở mục số lượng, đơn giá nhập hoặc đơn giá bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSQL(sql);
            LoadDataGridView();
            ResetValues();
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnMo.Enabled = false;
            txtMaHang.Enabled = false;
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            ResetValues();
            txtMaHang.Enabled = false;
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            btnMo.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql;
            if (Table_HangHoa.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaHang.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtTenHang.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập tên hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenHang.Focus();
                return;
            }
            if (Functions.CheckNullValueComboBox(cboMaChatLieu))
            {
                MessageBox.Show("Bạn chưa chọn chất liệu hoặc chất liệu bạn nhập vào không tồn tại trong danh sách chất liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaChatLieu.Focus();
                return;
            }
            try
            {
                sql = "UPDATE tblHang SET TenHang = N'" + txtTenHang.Text.Trim() + "',MaChatLieu = N'" + cboMaChatLieu.SelectedValue.ToString() + "',SoLuong = " + Convert.ToSingle(txtSoLuong.Text.Trim()) + ",DonGiaNhap = " + Convert.ToSingle(txtDonGiaNhap.Text.Trim()) + ",DonGiaBan = " + Convert.ToSingle(txtDonGiaBan.Text.Trim()) + ",Anh = N'" + txtAnh.Text.Trim() + "',GhiChu = N'" + txtGhiChu.Text.Trim() + "' WHERE MaHang = N'" + txtMaHang.Text.Trim() + "'";
            }catch
            {
                MessageBox.Show("Bạn nhập sai định sạng số ở mục số lượng, đơn giá nhập hoặc đơn giá bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSQL(sql);
            LoadDataGridView();
            ResetValues();
            btnBoQua.Enabled = false;
            btnMo.Enabled = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (Table_HangHoa.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaHang.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa chọn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa dữ liệu đã chọn ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sql = "DELETE FROM tblHang WHERE MaHang = N'" + txtMaHang.Text.Trim() + "'";
                Functions.RunSQL(sql);
                ResetValues();
                LoadDataGridView();
            }
            
        }

        private void dgvHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnMo_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlgOpen = new OpenFileDialog();
            dlgOpen.Filter = "Bitmap(*.bmp)|*.bmp|JPEG(*.jpg)|*.jpg|GIF(*.gif)|*.gif|All files(*.*)|*.*";
            dlgOpen.FilterIndex = 2;
            dlgOpen.Title = "Chọn ảnh minh hoạ cho sản phẩm";
            if (dlgOpen.ShowDialog() == DialogResult.OK)
            {
                picAnh.Image = Image.FromFile(dlgOpen.FileName);
                txtAnh.Text = dlgOpen.FileName;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtMaHang.Text.Trim().Length == 0 && txtTenHang.Text.Trim().Length == 0 && cboMaChatLieu.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập điều kiện tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            sql = "SELECT * FROM tblHang WHERE 1=1";
            if (txtMaHang.Text.Trim().Length > 0)
            {
                sql += " AND MaHang LIKE N'%" + txtMaHang.Text.Trim() + "%'";
            }
            if (txtTenHang.Text.Trim().Length > 0)
            {
                sql += " AND TenHang LIKE N'%" + txtTenHang.Text.Trim() + "%'";
            }

            if (cboMaChatLieu.Text.Trim().Length > 0 )
            {
                if (!Functions.CheckNullValueComboBox(cboMaChatLieu)) 
                {
                    sql += "AND MaChatLieu LIKE N'%" + cboMaChatLieu.SelectedValue.ToString() + "%'";
                }
                else 
                {
                    MessageBox.Show("Chất liệu bạn nhập không tồn tại trong danh sách chất liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaChatLieu.Focus();
                    return;
                }   
            }
                
            Table_HangHoa = Functions.GetDataToTable(sql);
            dgvHang.DataSource = Table_HangHoa;
            ResetValues();
        }

        private void btnHienThiDS_Click(object sender, EventArgs e)
        {
            LoadDataGridView();
        }

        private void cboMaChatLieu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
