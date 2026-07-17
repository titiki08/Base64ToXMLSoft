using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base64ToXMLSoft.DAL
{
    public class DBConnect
    {
        protected OleDbConnection conn =
            new OleDbConnection(
                @"Provider=Microsoft.ACE.OLEDB.12.0;
                  Data Source=Data.mdb");
    }
}
