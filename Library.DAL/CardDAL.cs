using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DAL
{
    public class CardDAL
    {
        public static int QueryBID(int account)//查询借阅者ID
        {
            string sql = $"SELECT Borrower_ID FROM Borrower WHERE Borrower_account = {account}";
            return SqlHelper.GetDataTable(sql).Rows.Count > 0 ? Convert.ToInt32(SqlHelper.GetDataTable(sql).Rows[0][0]) : -1;
        }
        public static int AddCard(DateTime inday, DateTime outday, int BorrowerID)//借阅证办理方法
        {
            string sql = $"INSERT INTO Borrow_card (B_card_date, B_card_Expire_date, B_card_usernum, B_card_num,BorrowerID) VALUES ('{inday}','{outday}',50,0,{BorrowerID})";

            return SqlHelper.Query(sql);
        }
        public static DataTable QueryCardID(int ID)//查询借阅证号
        {
            string sql = $"SELECT B_card_ID FROM Borrow_card where BorrowerID ={ID}";
            return SqlHelper.GetDataTable(sql);
        }
        public static int AddCardInB(int cardID, int BID)//将办理好的借阅证信息插入到Borrower表中
        {
            string sql = $"UPDATE Borrower SET B_card_ID = {cardID} WHERE Borrower_ID = {BID}";
            return SqlHelper.Query(sql);
        }
        public static int UpdateBbookUse(int cardID, int num)//更新借阅证的使用次数
        {
            string sql = $"UPDATE Borrow_card SET B_card_usernum = B_card_usernum - {num},B_card_num = B_card_num + {num} WHERE B_card_ID = {cardID}";
            return SqlHelper.Query(sql);
        }
    }
}
