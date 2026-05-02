using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh5
{
    internal class LopDAO
    {
        private DataProvider _provider = new DataProvider();
        public DataTable getDSLop()
        {
            string sqlStr = "Select * from LOP";
            return _provider.executeQuery(sqlStr);
        }
        public bool insert(string maLop, string tenLop, int siSo)
        {
            try
            {
                string sql = string.Format("INSERT INTO LOP VALUES('{0}', N'{1}', {2})", maLop, tenLop, siSo);
                _provider.executeNonQuery(sql);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool update(string maLop, string tenLop, int siSo)
        {
            try
            {
                string sql = string.Format("UPDATE LOP SET TenLop = N'{0}', SiSo = {1} WHERE MaLop = '{2}'", tenLop, siSo, maLop);
                _provider.executeNonQuery(sql);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool delete(string maLop)
        {
            try
            {
                string sql = string.Format("DELETE FROM LOP WHERE MaLop = '{0}'", maLop);
                _provider.executeNonQuery(sql);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
