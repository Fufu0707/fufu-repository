using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.DAL;
using Library.Models;

namespace Library.BLL
{
    public class DatedManage
    {
        //逾期记录计算(如果当前时间大于应还时间，即借书日期的一个月，则说明逾期，将其记为dated表，同时计算应缴费用，即书籍总额)
        //查找借还记录表，取出数据用以处理
        public static DataTable CreateOverdueTable()
        {
            DataTable table = new DataTable("OverdueRecords");

            // 添加列
            table.Columns.Add("借还图书编号", typeof(int));
            table.Columns.Add("借还图书名称", typeof(string));
            table.Columns.Add("借阅证编号", typeof(int));
            table.Columns.Add("借阅者姓名", typeof(string));
            table.Columns.Add("逾期费用", typeof(decimal));

            return table;
        }
        public static DataTable CalculateOverdue()
        {
            DataTable dt = null;
            if (RoleManager.NowBorrower.Name == null)
            {
                dt = BorrowBookManage.QueryBbookAll();
            }
            else
            {
                dt = BorrowBookManage.QueryBbook();
            }
            // 创建临时DataTable
            DataTable overdueTable = CreateOverdueTable();

            // 检查是否有数据
            if (dt == null || dt.Rows.Count == 0)
                return null;

            // 创建展示逾期记录的DataTable
            DateTime returnDate = DateTime.Now; // 当前时间

            foreach (DataRow row in dt.Rows)
            {
                DateTime borrowDate = Convert.ToDateTime(row["借阅日期"]);
                
                //借还记录表中的归还时间为空，借阅日期加一个月小于当前时间，则说明逾期
                if (row["归还日期"] == DBNull.Value && borrowDate.AddMonths(1) < returnDate)
                {
                    // 计算应缴费用
                    double Money = Convert.ToDouble(row["借还图书价格"]) * 0.1; // 设逾期费用为书籍价格的10%
                    //只创建DataTable展示到gridcontrol中，不存储
                    DataRow newRow = overdueTable.NewRow();
                    newRow["借还图书编号"] = Convert.ToInt32(row["借还图书编号"]);
                    newRow["借还图书名称"] = row["借还图书名称"].ToString();
                    newRow["借阅证编号"] = Convert.ToInt32(row["借阅证编号"]);
                    newRow["借阅者姓名"] = row["借阅者姓名"].ToString();
                    newRow["逾期费用"] = Money * Convert.ToInt32(row["已借图书数量"]);

                    overdueTable.Rows.Add(newRow);
                }
                //借还记录表中的归还时间不为空，借阅日期加一个月小于归还日期，则说明逾期
                else if (row["归还日期"] != DBNull.Value && borrowDate.AddMonths(1) < returnDate)
                {
                    // 计算应缴费用
                    double Money = Convert.ToDouble(row["借还图书价格"]) * 0.1; // 设逾期费用为书籍价格的10%
                    //只创建DataTable展示到gridcontrol中，不存储
                    DataRow newRow = overdueTable.NewRow();
                    newRow["借还图书编号"] = Convert.ToInt32(row["借还图书编号"]);
                    newRow["借还图书名称"] = row["借还图书名称"].ToString();
                    newRow["借阅证编号"] = Convert.ToInt32(row["借阅证编号"]);
                    newRow["借阅者姓名"] = row["借阅者姓名"].ToString();
                    newRow["逾期费用"] = Money * Convert.ToInt32(row["已借图书数量"]);

                    overdueTable.Rows.Add(newRow);
                }
            }
            if (overdueTable == null)
            {
                return null; // 如果没有逾期记录，返回false
            }
            return overdueTable;
        }
    }
}
