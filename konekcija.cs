using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ed2026b_milos
{
    internal class konekcija
    {
        static public SqlConnection povezi()
        {
            string CS = "Data Source=DESKTOP-6LPEK0P\\SQLEXPRESS; Initial Catalog=ed2026b;Integrated Security=True";
            SqlConnection veza = new SqlConnection(CS);
            return veza;
        }
        

    }
}
