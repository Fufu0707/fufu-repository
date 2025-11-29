using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DAL
{
    public class SqlHelper
    {
        //连接数据库的对象 是一个  sqlConnection
        private static SqlConnection con;
        //连接字符串的格式：data source = .\\SQLSERVER;uid = sa;pwd = 1234;database = Library
        private static SqlConnection Con
        {
            //这是一个属性，属性的名字是Con
            get
            {
                if (con == null)
                {
                    //Password=1234;User ID=sa;Initial Catalog=SelectCourse;Data Source=.\\SQLSERVER
                    string str = "data source = .\\SQLSERVER;uid = sa;pwd = 1234;database = Library";
                    con = new SqlConnection(str);
                    con.Open();
                }
                else if (con.State == ConnectionState.Closed || con.State == ConnectionState.Broken)
                {
                    con.Open();
                }
                //如果连接对象已经存在，并且状态是关闭或者断开，则重新打开连接
                return con;
            }
            //设置连接对象的值
        }
        //查询
        public static DataTable GetDataTable(string sql)
        //执行查询语句，返回一个DataTable对象
        {
            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sql, Con);

            adapter.Fill(ds);

            return ds.Tables[0];
        }
        public static int Query(string sql)
        //执行更新(增删改)语句，返回一个整数值
        {
            SqlCommand cmd = Con.CreateCommand();
            cmd.CommandText = sql;

            //SqlCommand cmd = new SqlCommand(sql, Con);

            return cmd.ExecuteNonQuery();
        }

    }


}
