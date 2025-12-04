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
    public partial class frmDMChatLieu : Form
    {
        DataTable tableChatLieu; //Chứa dữ liệu bảng chất liệu (đối tượng tương ứng vs 1 table trong CSDL)
        public frmDMChatLieu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) //click Button Thêm
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ResetValue(); //xóa trắng các TextBox
            txtMaChatLieu.Enabled = true; //cho phép nhập mới
            txtMaChatLieu.Focus();
        }

        private void button2_Click(object sender, EventArgs e) //click Button Xóa
        {
            string sql;
            if (tableChatLieu.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaChatLieu.Text.Trim().Length == 0 || txtTenChatLieu.Text.Trim().Length == 0 )
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            sql = "DELETE tblChatLieu WHERE MaChatLieu=N'" + txtMaChatLieu.Text.Trim() + "'";
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa dữ liệu đã chọn ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Class.Functions.RunSQL(sql);
                ResetValue();
                LoadDataGridView();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void frmDMChatLieu_Load(object sender, EventArgs e)
        {
            txtMaChatLieu.Enabled = false; //không cho nhập vào ô Mã chất liệu
            btnLuu.Enabled = false; //không cho phép nhấn nút Lưu
            btnBoQua.Enabled = false;
            LoadDataGridView();
        }

        private void LoadDataGridView()
        {
            try {
                string sql = "SELECT MaChatLieu, TenChatLieu FROM tblChatlieu";
                tableChatLieu = Class.Functions.GetDataToTable(sql); //Đọc dữ liệu từ bảng
                dgvChatLieu.DataSource = tableChatLieu; //Thiết lập nguồn dữ liệu cho DataGridView
                dgvChatLieu.Columns[0].HeaderText = "Mã chất liệu";
                dgvChatLieu.Columns[1].HeaderText = "Tên chất liệu";
                dgvChatLieu.Columns[0].Width = 100;
                dgvChatLieu.Columns[1].Width = 300;
                dgvChatLieu.AllowUserToAddRows = false; //không cho người dùng thêm dữ liệu trực tiếp
                dgvChatLieu.EditMode = DataGridViewEditMode.EditProgrammatically; //không cho sửa dữ liệu trực tiếp 
            }
            catch
            {

            }
        }

        private void dgvChatLieu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ResetValue()
        {
            txtMaChatLieu.Text = "";
            txtTenChatLieu.Text = "";
        }

        private void dgvChatLieu_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaChatLieu.Focus();
                return;
            }
            if (tableChatLieu.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaChatLieu.Text = dgvChatLieu.CurrentRow.Cells["MaChatLieu"].Value.ToString();
            txtTenChatLieu.Text = dgvChatLieu.CurrentRow.Cells["TenChatLieu"].Value.ToString();
            btnBoQua.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtMaChatLieu.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã chất liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaChatLieu.Focus();
                return;
            }
            if (txtTenChatLieu.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu hoặc chưa nhập tên chất liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenChatLieu.Focus();
                return;
            }
            sql = "Select MaChatLieu From tblChatLieu where MaChatLieu=N'" + txtMaChatLieu.Text.Trim() + "'";
            if (Class.Functions.CheckKey(sql))
            {
                MessageBox.Show("Chất liệu đã tồn tại, bạn phải nhập chất liệu khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaChatLieu.Focus();
                return;
            }
            sql = "INSERT INTO tblChatLieu VALUES (N'" + txtMaChatLieu.Text.Trim() + "',N'" + txtTenChatLieu.Text.Trim() + "');";
            Class.Functions.RunSQL(sql);
            ResetValue();
            LoadDataGridView();
            txtMaChatLieu.Enabled = false;
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnBoQua.Enabled = false;
            btnLuu.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql;
            if (tableChatLieu.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaChatLieu.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtTenChatLieu.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn chưa nhập tên chất liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            sql = "UPDATE tblChatLieu SET TenChatLieu =N'" + txtTenChatLieu.Text.Trim() + "' WHERE MaChatLieu =N'" + txtMaChatLieu.Text.Trim() + "'";
            Class.Functions.RunSQL(sql);
            ResetValue();
            LoadDataGridView();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            ResetValue();
            btnBoQua.Enabled = false;
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            txtMaChatLieu.Enabled = false;
            
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
