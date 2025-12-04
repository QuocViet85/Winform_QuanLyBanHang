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
    public partial class frmHoaDonBan : Form
    { 
        DataTable Table_HDBan;
        float SoHangSanCo = 0;
        float SoHangKhachMua = 0;
        float SoHangConLai = 0;
        public frmHoaDonBan()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnThem.Enabled = true;
            btnTimKiem.Enabled = false;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql;
            float SoHangTrongKhoBanDau, SoHangNhapVaoBanDau, SoHangChinhSua, SoHangTrongKhoSauKhiSua;
            btnTinhTien.Enabled = true;
            if (Table_HDBan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaHDBan.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (Functions.CheckNullValueComboBox(cboNhanVien))
            {
                MessageBox.Show("Bạn chưa chọn tên nhân viên hoặc tên nhân viên bạn nhập vào không có trong danh sách nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhanVien.Focus();
                return;
            }
            if (Functions.CheckNullValueComboBox(cboKhach))
            {
                MessageBox.Show("Bạn chưa chọn tên khách hoặc tên khách bạn nhập vào không có trong danh sách khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhach.Focus();
                return;
            }

            //Cập nhật lại số lượng hàng trong kho tblHang
            string MaHangTruocKhiSua = "SELECT MaHang FROM tblHDBan WHERE MaHDBan = N'" + txtMaHDBan.Text.Trim() + "'";
            string MaHangSauKhiSua = cboHang.SelectedValue.ToString();
            if (MaHangTruocKhiSua.Equals(MaHangSauKhiSua))
            {
                SoHangTrongKhoBanDau = Convert.ToSingle(Functions.GetFieldValues("SELECT SoLuong FROM tblHang WHERE MaHang = N'" + MaHangSauKhiSua + "'"));
                SoHangNhapVaoBanDau = Convert.ToSingle("SELECT SoLuong FROM tblHDBan WHERE MaHDBan = N'" + txtMaHDBan.Text.Trim() + "'");
                SoHangChinhSua = Convert.ToSingle(txtSoLuong.Text.Trim());
                SoHangTrongKhoSauKhiSua = (SoHangTrongKhoBanDau + SoHangNhapVaoBanDau) - SoHangChinhSua;
            }
            else
            {
                SoHangTrongKhoBanDau = Convert.ToSingle(Functions.GetFieldValues("SELECT SoLuong FROM tblHang WHERE MaHang = N'" + MaHangSauKhiSua + "'"));
                SoHangChinhSua = Convert.ToSingle(txtSoLuong.Text.Trim());
                SoHangTrongKhoSauKhiSua = SoHangTrongKhoBanDau - SoHangChinhSua;
            }
            sql = "UPDATE tblHang SET SoLuong = " + SoHangTrongKhoSauKhiSua + " WHERE MaHang = N'" + MaHangSauKhiSua + "'";
            Functions.RunSQL(sql);

            //Cập nhật dữ liệu trong bảng tblHDBan
            sql = "UPDATE tblHDBan SET MaNhanVien = N'" + cboNhanVien.SelectedValue.ToString() + "',NgayBan = N'" + dtpNgayBan.Value.ToString() + "',MaKhach = N'" + cboKhach.SelectedValue.ToString() + "',MaHang = N'" + cboHang.SelectedValue.ToString() + "',SoLuong = " + txtSoLuong.Text.Trim() + ",DonGia = " + txtDonGia.Text.Trim() + ",GiamGia = " + txtGiamGia.Text.Trim() + ",TongTien = " + txtTongTien.Text.Trim() + " WHERE MaHDBan = N'" + txtMaHDBan.Text.Trim() + "'";
            Functions.RunSQL(sql);
            LoadDataGridView();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (Table_HDBan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaHDBan.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa dữ liệu đã chọn ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sql = "DELETE tblHDBan WHERE MaHDBan = N'" + txtMaHDBan.Text.Trim() + "'";
                Functions.RunSQL(sql);
                LoadDataGridView();
                ResetValues();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ResetValues();
            txtMaHDBan.Text = Functions.CreateKey("HDB");
            txtGiamGia.Text = "0";
            btnTinhTien.Enabled = true;
            btnBoQua.Enabled = true;
            btnThem.Enabled = false;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmHoaDonBan_Load(object sender, EventArgs e)
        {
            txtMaHDBan.Enabled = false;
            txtTongTien.ReadOnly = true;
            btnTinhTien.Enabled = false;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            Functions.FillCombo("SELECT MaNhanVien, TenNhanVien FROM tblNhanVien", cboNhanVien, "MaNhanVien", "TenNhanVien");
            Functions.FillCombo("SELECT MaKhach, TenKhach FROM tblKhach", cboKhach, "MaKhach", "TenKhach");
            Functions.FillCombo("SELECT MaHang, TenHang FROM tblHang", cboHang, "MaHang", "TenHang");
            LoadDataGridView();
        }

        private void LoadDataGridView()
        {
            try
            {
                string sql = "SELECT * FROM tblHDBan";
                Table_HDBan = Functions.GetDataToTable(sql);
                dgvHDBan.DataSource = Table_HDBan;
                dgvHDBan.Columns[0].HeaderText = "Mã hóa đơn";
                dgvHDBan.Columns[1].HeaderText = "Mã nhân viên";
                dgvHDBan.Columns[2].HeaderText = "Ngày bán";
                dgvHDBan.Columns[3].HeaderText = "Mã khách hàng";
                dgvHDBan.Columns[4].HeaderText = "Mã hàng";
                dgvHDBan.Columns[5].HeaderText = "Số lượng";
                dgvHDBan.Columns[6].HeaderText = "Đơn giá";
                dgvHDBan.Columns[7].HeaderText = "Giảm giá";
                dgvHDBan.Columns[8].HeaderText = "Tổng tiền";
                dgvHDBan.Columns[0].Width = 100;
                dgvHDBan.Columns[1].Width = 100;
                dgvHDBan.Columns[2].Width = 100;
                dgvHDBan.Columns[3].Width = 100;
                dgvHDBan.Columns[4].Width = 100;
                dgvHDBan.Columns[5].Width = 100;
                dgvHDBan.Columns[6].Width = 100;
                dgvHDBan.Columns[7].Width = 100;
                dgvHDBan.Columns[8].Width = 100;
                dgvHDBan.AllowUserToAddRows = false;
                dgvHDBan.EditMode = DataGridViewEditMode.EditProgrammatically;
            }
            catch
            {

            }
            
        }

        private void dgvHDBan_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (Table_HDBan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string MaHoaDon = dgvHDBan.CurrentRow.Cells["MaHDBan"].Value.ToString();
            txtMaHDBan.Text = MaHoaDon;
            dtpNgayBan.Value = (DateTime) dgvHDBan.CurrentRow.Cells["NgayBan"].Value;
            txtTongTien.Text = dgvHDBan.CurrentRow.Cells["TongTien"].Value.ToString();
            string TenNhanVien = Functions.GetFieldValues("SELECT TenNhanVien FROM tblNhanVien WHERE MaNhanVien = N'" + dgvHDBan.CurrentRow.Cells["MaNhanVien"].Value.ToString() + "'");
            cboNhanVien.Text = TenNhanVien;
            string TenKhach = Functions.GetFieldValues("SELECT TenKhach FROM tblKhach WHERE MaKhach = N'" + dgvHDBan.CurrentRow.Cells["MaKhach"].Value.ToString() + "'");
            cboKhach.Text = TenKhach;

            string MaHang = Functions.GetFieldValues("SELECT MaHang FROM tblHDBan WHERE MaHDBan = N'" + MaHoaDon + "'");
            cboHang.Text = Functions.GetFieldValues("SELECT TenHang FROM tblHang WHERE MaHang = N'" + MaHang + "'");
            txtSoLuong.Text = Functions.GetFieldValues("SELECT SoLuong FROM tblHDBan WHERE MaHDBan = N'" + MaHoaDon + "'");
            txtDonGia.Text = Functions.GetFieldValues("SELECT DonGia FROM tblHDBan WHERE MaHDBan = N'" + MaHoaDon + "'");
            txtGiamGia.Text = Functions.GetFieldValues("SELECT GiamGia FROM tblHDBan WHERE MaHDBan = N'" + MaHoaDon + "'");
            btnTinhTien.Enabled = true;
        }

        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtSoLuong.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập số lượng hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }
            if (txtDonGia.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập đơn giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            try
            {
                SoHangKhachMua = Convert.ToSingle(txtSoLuong.Text.Trim());
                float DonGia = Convert.ToSingle(txtDonGia.Text.Trim());
                float GiamGia = Convert.ToSingle(txtGiamGia.Text.Trim());
                if (GiamGia >= 50)
                {
                    MessageBox.Show("Chỉ có thể giảm giá từ 50% trở xuống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                float TongTien = (SoHangKhachMua * DonGia) * (100 - GiamGia) / 100;
                txtTongTien.Text = TongTien.ToString();
                btnLuu.Enabled = true;
                cboHang.Enabled = false;
                txtSoLuong.Enabled = false;
                txtDonGia.Enabled = false;
                txtGiamGia.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bạn nhập sai định dạng số ở mục số lượng, đơn giá hoặc giảm giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
            if (Functions.CheckNullValueComboBox(cboNhanVien))
            {
                MessageBox.Show("Bạn chưa chọn tên nhân viên hoặc tên nhân viên bạn nhập vào không có trong danh sách nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhanVien.Focus();
                return;
            }
            if (Functions.CheckNullValueComboBox(cboKhach))
            {
                MessageBox.Show("Bạn chưa chọn tên khách hoặc tên khách bạn nhập vào không có trong danh sách khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhach.Focus();
                return;
            }

            sql = "SELECT SoLuong FROM tblHang WHERE MaHang = N'" + cboHang.SelectedValue.ToString() + "'";
            SoHangSanCo = Convert.ToSingle(Functions.GetFieldValues(sql));
            SoHangConLai = SoHangSanCo - SoHangKhachMua;
            if (SoHangConLai < 0)
            {
                MessageBox.Show("Không đủ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoLuong.Focus();
                return;
            }

            //Lưu dữ liệu vào bảng tblHDBan
            sql = "INSERT INTO tblHDBan(MaHDBan, MaNhanVien, NgayBan, MaKhach, MaHang, SoLuong, DonGia, GiamGia, TongTien) VALUES (N'" + txtMaHDBan.Text.Trim() + "',N'" + cboNhanVien.SelectedValue.ToString() + "',N'" + dtpNgayBan.Value.ToString() + "',N'" + cboKhach.SelectedValue.ToString() + "',N'" + cboHang.SelectedValue.ToString() + "',N'" + txtSoLuong.Text.Trim() + "',N'" + txtDonGia.Text.Trim() + "',N'" + txtGiamGia.Text.Trim() + "',N'" + txtTongTien.Text.Trim() + "')";
            Functions.RunSQL(sql);
            LoadDataGridView();
            //Cập nhật lại số lượng hàng trong kho tblHang
            sql = "UPDATE tblHang SET SoLuong = " + SoHangConLai + " WHERE MaHang = N'" + cboHang.SelectedValue.ToString() + "'";
            btnLuu.Enabled = false;
            btnThem.Enabled = true;
            btnTinhTien.Enabled = false;
            cboHang.Enabled = true;
            txtSoLuong.Enabled = true;
            txtDonGia.Enabled = true;
            txtGiamGia.Enabled = true;
        }

        private void ResetValues()
        {
            txtMaHDBan.Text = "";
            cboNhanVien.Text = "";
            dtpNgayBan.Value = DateTime.Now;
            cboKhach.Text = "";
            txtTongTien.Text = "";
            cboHang.Text = "";
            txtSoLuong.Text = "";
            txtDonGia.Text = "";
            txtGiamGia.Text = "";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql;
            if (cboNhanVien.Text.Trim().Length == 0 && cboKhach.Text.Trim().Length == 0 && cboHang.Text.Trim().Length == 0 && txtSoLuong.Text.Trim().Length == 0 && txtDonGia.Text.Trim().Length == 0 && txtGiamGia.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập điều kiện tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            sql = "SELECT * FROM tblHDBan WHERE 1=1";
            if (cboNhanVien.Text.Trim().Length > 0)
            {
                if (!Functions.CheckNullValueComboBox(cboNhanVien))
                {
                    sql += " AND MaNhanVien LIKE N'%" + cboNhanVien.SelectedValue.ToString() + "%'";
                }else
                {
                    MessageBox.Show("Tên nhân viên bạn nhập không tồn tại trong danh sách nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboNhanVien.Focus();
                    return;
                }
            }

            if (cboKhach.Text.Trim().Length > 0)
            {
                if (!Functions.CheckNullValueComboBox(cboKhach))
                {
                    sql += " AND MaKhach LIKE N'%" + cboKhach.SelectedValue.ToString() + "%'";
                }else
                {
                    MessageBox.Show("Tên khách bạn nhập không tồn tại trong danh sách khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboKhach.Focus();
                    return;
                }
            }

            if (cboHang.Text.Trim().Length > 0)
            {
                if (!Functions.CheckNullValueComboBox(cboHang))
                {
                    sql += " AND MaHang LIKE N'%" + cboHang.SelectedValue.ToString() + "%'";
                }else
                {
                    MessageBox.Show("Tên hàng bạn nhập không tồn tại trong danh sách hàng hóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboHang.Focus();
                    return;
                }
            }

            if (txtSoLuong.Text.Trim().Length > 0)
            {
                try
                {
                    sql += " AND SoLuong LIKE %" + Convert.ToSingle(txtSoLuong.Text.Trim()) + "%";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bạn nhập sai định dạng số ở mục số lượng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
            }

            if (txtDonGia.Text.Trim().Length > 0)
            {
                try
                {
                    sql += " AND DonGia LIKE %" + Convert.ToSingle(txtDonGia.Text.Trim()) + "%";
                }
                catch
                {
                    MessageBox.Show("Bạn nhập sai định dạng số ở mục đơn giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
            }

            if (txtGiamGia.Text.Trim().Length > 0)
            {
                try
                {
                    sql = " AND GiamGia LIKE %" + Convert.ToSingle(txtGiamGia.Text.Trim()) + "%";
                }
                catch
                {
                    MessageBox.Show("Bạn nhập sai định dạng số ở mục giảm giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            Table_HDBan = Functions.GetDataToTable(sql);
            dgvHDBan.DataSource = Table_HDBan;
            ResetValues();
        }

        private void button1_Click(object sender, EventArgs e) //Click Button Hủy Tìm
        {
            LoadDataGridView();
        }
    }
}
