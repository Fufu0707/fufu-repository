using Library.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DAL
{
    public class BorrowBookDAL
    {
        //查找借书证表，拿到可借书数与已借书数
        public static DataTable CardBookNum(int id)
        {
            string sql = $"select B_card_usernum as '可借书数',B_card_num as '已借书数' from Borrow_card where B_card_ID = {id};";
            return SqlHelper.GetDataTable(sql);
        }
        //填充借还图书表
        public static int AddSomeInBbook(Borrow_book borrow_Book)
        {
            string sql = $"INSERT INTO Borrow_book (b_book_ID, b_book_name, b_book_price, b_book_number, b_reader_card_ID, b_reader_name, b_borrow_date) " +
                         $"VALUES ({borrow_Book.ID}, '{borrow_Book.Name}', '{borrow_Book.Price}', {borrow_Book.BookNumber}, " +
                         $"{borrow_Book.BorrowerID}, '{borrow_Book.BorrowerName}', '{borrow_Book.Date}');";
            return SqlHelper.Query(sql);
        }
        //查询借还图书表
        public static DataTable QueryBbook(int account)
        {
            string sql = $"SELECT b_book_ID as '借还图书编号', b_book_name as '借还图书名称', b_book_price as '借还图书价格', " +
                         $"b_book_number as '已借图书数量', b_reader_card_ID as '借阅证编号', b_reader_name as '借阅者姓名', " +
                         $"b_borrow_date as '借阅日期', b_return_date as '归还日期',b_number as '借还编号' " +
                         $"FROM Borrow_book WHERE b_reader_card_ID = {account} and b_return_date is null;";
            return SqlHelper.GetDataTable(sql);
        }
        //归还图书
        public static bool BackBook(Borrow_book borrow_Book, int Backnum,int id)
        {
            string sql = $"UPDATE Borrow_book SET b_return_date = '{borrow_Book.Return_Date}' WHERE b_number = {borrow_Book.Number}";
            string sql1 = $"UPDATE Book SET Book_num = Book_num + {Backnum} WHERE Book_id = {borrow_Book.ID};";
            string sql2 = $"UPDATE Borrow_card SET B_card_usernum = B_card_usernum + {Backnum}, B_card_num = B_card_num - {Backnum} WHERE B_card_ID = {id};";
            return SqlHelper.Query(sql) > 0 && SqlHelper.Query(sql1) > 0 && SqlHelper.Query(sql2) > 0; //归还成功
        }
        //归还图书2
        public static bool BackBook1(Borrow_book borrow_Book, int Backnum, int id)
        {
            string sql = $"UPDATE Borrow_book SET b_book_number = b_book_number - {Backnum} WHERE b_number = {borrow_Book.Number};";
            string sql1 = $"UPDATE Book SET Book_num = Book_num + {Backnum} WHERE Book_id = {borrow_Book.ID};";
            string sql2 = $"UPDATE Borrow_card SET B_card_usernum = B_card_usernum + {Backnum}, B_card_num = B_card_num - {Backnum} WHERE B_card_ID = {id};";
            string sql3 = $"INsert into Borrow_book (b_book_ID, b_book_name, b_book_price, b_book_number, b_reader_card_ID, b_reader_name, b_borrow_date,b_return_date) " +
                          $"VALUES ({borrow_Book.ID}, '{borrow_Book.Name}', '{borrow_Book.Price}', {Backnum}, " +
                          $"{borrow_Book.BorrowerID}, '{borrow_Book.BorrowerName}', '{borrow_Book.Date}','{borrow_Book.Return_Date}');";
            return SqlHelper.Query(sql) > 0 && SqlHelper.Query(sql1) > 0 && SqlHelper.Query(sql2) > 0 && SqlHelper.Query(sql3) > 0; //归还成功
        }
        public static DataTable QueryBbook1(int id)
        {
            string sql = $"SELECT b_book_ID as '借还图书编号', b_book_name as '借还图书名称', b_book_price as '借还图书价格', " +
                         $"b_book_number as '已借图书数量', b_reader_card_ID as '借阅证编号', b_reader_name as '借阅者姓名', " +
                         $"b_borrow_date as '借阅日期', b_return_date as '归还日期' ,b_number as '借还编号'" +
                         $"FROM Borrow_book WHERE b_reader_card_ID = {id};";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable QueryBbookAll()
        {
            string sql = $"SELECT b_book_ID as '借还图书编号', b_book_name as '借还图书名称', b_book_price as '借还图书价格', " +
                         $"b_book_number as '已借图书数量', b_reader_card_ID as '借阅证编号', b_reader_name as '借阅者姓名', " +
                         $"b_borrow_date as '借阅日期', b_return_date as '归还日期' ,b_number as '借还编号'" +
                         $"FROM Borrow_book;";
            return SqlHelper.GetDataTable(sql);
        }
        //续借图书
        public static bool AgainBackBook(Borrow_book borrow_Book, int Backnum)
        {
            string sql = $"UPDATE  Borrow_book SET b_book_number=b_book_number - {Backnum} WHERE b_number = {borrow_Book.Number};";
            string sql3 = $"INsert into Borrow_book (b_book_ID, b_book_name, b_book_price, b_book_number, b_reader_card_ID, b_reader_name, b_borrow_date) " +
                          $"VALUES ({borrow_Book.ID}, '{borrow_Book.Name}', '{borrow_Book.Price}', {Backnum}, " +
                          $"{borrow_Book.BorrowerID}, '{borrow_Book.BorrowerName}', '{borrow_Book.Date}');";
            return SqlHelper.Query(sql) > 0 && SqlHelper.Query(sql3) > 0; //归还成功
        }
        //续借图书2
        public static bool AgainBackBook1(Borrow_book borrow_Book)
        {
            string sql = $"UPDATE  Borrow_book SET b_borrow_date = '{borrow_Book.Date}' WHERE b_number = {borrow_Book.Number};";
            return SqlHelper.Query(sql) > 0; //归还成功
        }
    }
}
