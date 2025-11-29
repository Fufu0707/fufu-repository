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
    public class CardManage
    {
        public static int QueryBID(int account)
        {
            return CardDAL.QueryBID(account);
        }
        public static bool AddCard(DateTime inday,DateTime outday,int BorrowerID)
        {
            return CardDAL.AddCard(inday, outday, BorrowerID) >0;
        }
        public static DataTable QueryCardID(int ID)//查询借阅证号
        {
            return CardDAL.QueryCardID(ID);
        }
        public static int AddCardInB(int cardID,int BID)//将办理好的借阅证信息插入到Borrower表中
        {
           return CardDAL.AddCardInB(cardID, BID);
        }
        public static bool UpdateBbookUse(int cardID, int num)//更新借阅证的使用次数
        {
            return CardDAL.UpdateBbookUse(cardID, num) > 0;
        }
    }
}
