using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using System.Data.SqlClient;
using System.Data;
using Mysqlx.Crud;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TUGAS2_Yudhistira
{
    class Koneksi
    {
        string str = "Server=localhost; Database=db_crudwindows; Uid=root; Pwd=;";
        MySqlConnection conn;

        public void OpenConn()
        {
            conn = new MySqlConnection(str);
            conn.Open();
        }

        public void CloseConn()
        {
            conn.Close();
        }

        public void RunQuery(String query)
        {
            MySqlCommand command = new MySqlCommand(query, conn);
            command.ExecuteNonQuery();
        }

        public object ShowData(string query)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, str);
            DataSet data = new DataSet();

            adapter.Fill(data);
            object bebas = data.Tables[0];
            return bebas;
        }
    }
}
