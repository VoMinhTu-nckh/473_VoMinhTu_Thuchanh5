using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _473_VoMinhTu_Thuchanh5.DAO
{
    internal class LaptopDAO
    {
        private DataProvider _provider = new DataProvider();

        public DataTable getDSLaptop()
        {
            return _provider.executeQuery("SELECT * FROM LAPTOP");
        }
        public DataTable getDSLaptop(string hang)
        {
            return _provider.executeQuery("SELECT * FROM LAPTOP WHERE Hang='" + hang + "'");
        }
        public DataTable getDSLaptop(string hang, string dongSP)
        {
            return _provider.executeQuery("SELECT * FROM LAPTOP WHERE Hang='" + hang +"' AND DongSP='" + dongSP + "'");
        }

        public void insert(string hang, string dongSP, string tenSP,string tskt, float gia)
        {
            string sql = "INSERT INTO LAPTOP VALUES(N'" + tenSP + "','" +hang + "','" + dongSP + "',N'" + tskt + "'," +gia.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";
            _provider.executeNonQuery(sql);
        }
    }
}
