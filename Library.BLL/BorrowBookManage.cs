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
    public class BorrowBookManage
    {
        //查找借书证表，拿到可借书数与已借书数
        public static DataTable CardBookNum()
        {
            return BorrowBookDAL.CardBookNum(RoleManager.NowBorrower.Card);
        }
        //填充借还图书表
        public static int AddSomeInBbook(Borrow_book borrow_Book)
        {
            return BorrowBookDAL.AddSomeInBbook(borrow_Book);
        }
        //查询借还图书表
        public static DataTable QueryBbook(int account)
        {
            return BorrowBookDAL.QueryBbook(account);
        }
        //归还图书
        public static bool BackBook(Borrow_book borrow_Book,int Backnum)
        {
            return BorrowBookDAL.BackBook(borrow_Book, Backnum, RoleManager.NowBorrower.Card);
        }
        //归还图书2
        public static bool BackBook1(Borrow_book borrow_Book, int Backnum)
        {
            return BorrowBookDAL.BackBook1(borrow_Book, Backnum, RoleManager.NowBorrower.Card);
        }
        public static DataTable QueryBbook( )
        {
           return BorrowBookDAL.QueryBbook1(RoleManager.NowBorrower.Card);
        }
        public static DataTable QueryBbookAll()
        {
            return BorrowBookDAL.QueryBbookAll();
        }
        //续借图书
        public static bool AgainBackBook(Borrow_book borrow_Book, int Backnum)
        {
            return BorrowBookDAL.AgainBackBook(borrow_Book,Backnum);
        }
        //续借图书2
        public static bool AgainBackBook1(Borrow_book borrow_Book)
        {
            return BorrowBookDAL.AgainBackBook1(borrow_Book);
        }
    }
}
