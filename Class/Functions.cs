using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

namespace QuanLyBanHang.Class
{
    // Lớp thực hiện thao tác với CSDL
    class Functions
    {
        public static SqlConnection con;
        public static bool TrueFalseConnect;
        //Tạo phương thức Connect()
        public static void Connect()
        {
            con = new SqlConnection();
            //con.ConnectionString = Properties.Settings.Default.QLBanHangConnectionString;
           con.ConnectionString = "Server=.\\SQLEXPRESS;AttachDbFilename=" + Application.StartupPath + "\\Quanlybanhang.mdf;Integrated Security=True;Connect Timeout=30;";

            if (con.State != ConnectionState.Open)
            { 
                try {
                    con.Open();
                    MessageBox.Show("Kết nối với cơ sở dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TrueFalseConnect = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kết nối cơ sở dữ liệu thất bại. Xem lại thiết lập cơ sở dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    TrueFalseConnect = false;
                }
                
            }
            else
            {
                MessageBox.Show("Kết nối không thành công");
            }
        }

        //Tạo phương thức Disconnect()
        public static void Disconnect()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
                con.Dispose();
                con = null;
            }
        }

        //Phương thức thực thi câu lệnh Select lấy dữ liệu từ CSDL
        public static DataTable GetDataToTable(string sql)
        {
            try {
                DataTable table = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = new SqlCommand(sql, con);
                adapter.Fill(table);
                return table;
            }
            catch (Exception e)
            {
                return null;
            }
            
        }

        //Phương thức thực thi câu lệnh Insert, Update, Delete
        public static void RunSQL(string sql)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = sql;
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                cmd.Dispose();
                cmd = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối với cơ sở dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        //Phương thức kiểm tra khóa trùng
        public static bool CheckKey(string sql)
        {
            try {
                SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                DataTable table = new DataTable();
                adapter.Fill(table);
                if (table.Rows.Count > 0)
                {
                    return true;
                }
                return false;
            }
            catch { return false; }
            
        }

        public static void FillCombo(string sql, ComboBox cbo, string ma, string ten)
        {
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                DataTable table = new DataTable();
                adapter.Fill(table);
                cbo.DataSource = table;
                cbo.ValueMember = ma; //Trường giá trị
                cbo.DisplayMember = ten; //Trường hiển thị}
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối với cơ sở dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            public static string GetFieldValues(string sql)
            {
            try {
                string ma = "";
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ma = reader.GetValue(0).ToString();
                }
                reader.Close();
                return ma;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối với cơ sở dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

        }

        //Tạo mã hóa đơn tự động
        public static string CreateKey(string tiento)
        {
            string key = tiento;
            string[] partsDay = DateTime.Now.ToShortDateString().Split('/');
            key = key + $"{partsDay[0]}{partsDay[1]}{partsDay[2]}";

            string[] partsTime = DateTime.Now.ToLongTimeString().Split(':');
            if (partsTime[2].Substring(3, 2) == "PM")
            {
                partsTime[0] = ConvertTimeTo24(partsTime[0]);
            }
            if (partsTime[2].Substring(3, 2) == "AM" && partsTime[0].Length == 1)
            {
                partsTime[0] = 0 + partsTime[0];
            }
            partsTime[2] = partsTime[2].Remove(2, 3);
            key = key + $"{partsTime[0]}{partsTime[1]}{partsTime[2]}";
            return key;
        }

        //ConvertTimeTo24 
        public static string ConvertTimeTo24(string hour)
        {
            string hour24 = "";
            switch (hour)
            {
                case "1":
                    hour24 = "13";
                    break;
                case "2":
                    hour24 = "14";
                    break;
                case "3":
                    hour24 = "15";
                    break;
                case "4":
                    hour24 = "16";
                    break;
                case "5":
                    hour24 = "17";
                    break;
                case "6":
                    hour24 = "18";
                    break;
                case "7":
                    hour24 = "19";
                    break;
                case "8":
                    hour24 = "20";
                    break;
                case "9":
                    hour24 = "21";
                    break;
                case "10":
                    hour24 = "22";
                    break;
                case "11":
                    hour24 = "23";
                    break;
                case "12":
                    hour24 = "24";
                    break;
            }
            return hour24;
        }

        public static bool CheckNullValueComboBox(ComboBox cbo)
        {
            if (cbo.SelectedValue == null)
            {
                return true;
            }
            return false;
        }
    }
}
