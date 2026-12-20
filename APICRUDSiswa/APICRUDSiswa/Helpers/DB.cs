using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace APICRUDSiswa.Helpers
{
    public class DB
    {
        public static MySqlConnection koneksi = new MySqlConnection("server=127.0.0.1;username=root;password=;database=db_users_android");
        public static MySqlDataAdapter da;
        public static MySqlCommand perintah;
        public static DataSet ds = new DataSet();

        public static void crud(string sql)
        {
            ds.Tables.Clear();
            perintah = new MySqlCommand(sql, koneksi);
            da = new MySqlDataAdapter(perintah);
            da.Fill(ds);
        }

        public static List<Dictionary<string, object>> parse(DataTable table)
        {
            var list = new List<Dictionary<string, object>>();

            foreach (DataRow row in table.Rows)
            {
                var dict = new Dictionary<string, object>();

                foreach (DataColumn col in table.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }

                list.Add(dict);
            }

            return list;
        }


        //private readonly string _connectionString = "server=127.0.0.1;username=root;password=;database=db_users_android";

        //public DataTable ExecuteQuery(string sql)
        //{
        //    using (MySqlConnection koneksi = new MySqlConnection(_connectionString))
        //    {
        //        using (MySqlCommand perintah = new MySqlCommand(sql, koneksi))
        //        {
        //            koneksi.Open();
        //            using (MySqlDataAdapter da = new MySqlDataAdapter(perintah))
        //            {
        //                DataTable dt = new DataTable();
        //                da.Fill(dt);
        //                return dt;
        //            }
        //        }
        //    }
        //}

        //public int ExecuteNonQuery(string sql)
        //{
        //    using (MySqlConnection koneksi = new MySqlConnection(_connectionString))
        //    {
        //        koneksi.Open();
        //        using (MySqlCommand perintah = new MySqlCommand(sql, koneksi))
        //        {
        //            return perintah.ExecuteNonQuery();
        //        }
        //    }
        //}
    }
}
