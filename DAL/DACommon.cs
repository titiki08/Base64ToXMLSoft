using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoLocXMLv2.DaBoLoc
{
    public class DACommon
    {
        OleDbConnection Cnn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Data.mdb");
        public void OpenCnn()
        {
            if (Cnn.State == ConnectionState.Closed)
                Cnn.Open();

        }
        public void CloseCnn()
        {
            if (Cnn.State == ConnectionState.Open)
                Cnn.Close();
        }
        public Boolean ExecuteSQL(string querySQL)
        {
            OpenCnn();
            //string strSQL = querySQL;
            OleDbCommand cmd = new OleDbCommand(querySQL, Cnn);
            int giatri = cmd.ExecuteNonQuery();
            if (giatri > 0)
            {
                return true;
            }else
            return false;
        }
        public int Execute_SQL(string query)
        {
            OpenCnn();
            //string strSQL = querySQL;
            OleDbCommand cmd = new OleDbCommand(query, Cnn);
            return cmd.ExecuteNonQuery();

        }

        public int Execute_SQLThuoc(string query, string tenthuoc)
        {
            OpenCnn();
            //string strSQL = querySQL;
            OleDbCommand cmd = new OleDbCommand(query, Cnn);
            return cmd.ExecuteNonQuery();
        }
        /*public Boolean DangNhap(string sql, string tendangnhap, string matkhau)
        {
            int i = 0;
            OpenCnn();
            OleDbCommand cmd = new OleDbCommand(sql, Cnn);
            OleDbDataReader re = cmd.ExecuteReader();
            while (re.Read())
            {
                if (re["TenDangNhap"].ToString() == tendangnhap && re["MatKhau"].ToString() == matkhau)
                    i = 1;
            }
            re.Close();
            CloseCnn();
            if (i == 1)
                return true;
            else
                return false;
        }*/
        public DataTable LoadDuLieu(string sql)
        {
            OpenCnn();
            DataTable dt = new DataTable();
            OleDbDataAdapter dat = new OleDbDataAdapter(sql, Cnn);
            dat.Fill(dt);

            return dt;
        }
        public Boolean KiemTraTrung(string query)
        {
            OpenCnn();
            OleDbCommand cmd = new OleDbCommand(query, Cnn);
            int tt = (int)cmd.ExecuteScalar();
            if (tt >= 1)
                return true;
            return false;

        }
        public String LayDuLieuString(string sql)
        {
            OpenCnn();
            OleDbCommand cmd = new OleDbCommand(sql, Cnn);
            string dulieu = (string)cmd.ExecuteScalar();
            return dulieu;
        }
    }
}
