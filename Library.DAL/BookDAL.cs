using Library.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DAL
{
    public class BookDAL
    {
        public static DataTable GetBookInfo()
        {
            string sql = $" select Book_id as'书籍编号',Book_name as '书籍名称',[Type_name] as '书籍类型',Book_writer as '作者',Book_press as '出版社',Book_num as '书籍数量' ,Book_price as '书籍价格',Book_place as '书籍位置' from book left join booktype on book.type_id = booktype.type_id;";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable GetBookAllInfo()
        {
            string sql = $" select Book_id as'书籍编号',Book_name as '书籍名称',[Type_name] as '书籍类型',Book_writer as '作者',Book_press as '出版社',Book_num as '书籍数量' ,Book_price as '书籍价格',Book_place as '书籍位置',Note as '书籍简介' from book left join booktype on book.type_id = booktype.type_id;";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable GetBookID()
        {
            string sql = $"select Book_id from book;";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable GetBookType()
        {
            string sql = $"select Type_name as '书籍类型',Type_ID as'类型编号' from BookType;";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable GetBookTypeOther()
        {
            string sql = $"select Type_name as '书籍类型',Type_ID as'Type_ID' from BookType;";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable GetBookNote()
        {
            string sql = $"select Note as '书籍简介',Book_id as'书籍编号' from book;";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable GetBookType(string str)
        {
            string sql = $"select Type_ID from BookType where Type_name ='{str}';";
            return SqlHelper.GetDataTable(sql);
        }

        public static DataTable GetBook(int type_id)  //根据type_id查询书籍信息
        {
            string sql = $"select Book_id as'书籍编号',Book_name as '书籍名称',[Type_name] as '书籍类型',Book_writer as '作者',Book_press as '出版社',Book_num as '书籍数量' ,Book_price as '书籍价格',Book_place as '书籍位置' from book  left join booktype on book.type_id = booktype.type_id where booktype.[type_id] = {type_id};";
            return SqlHelper.GetDataTable(sql);
        }
        //更新书籍信息
        public static int UpdateBook(Book book)
        {
            string sql = $"update Book set Book_name = '{book.Name}',Type_id = {book.Type},Book_writer = '{book.Writer}',Book_press = '{book.Press}',Book_num = {book.Num},Book_price = {book.Price},Book_place = '{book.Place}',note = '{book.Note}' where Book_id = {book.ID};";
            return SqlHelper.Query(sql);
        }
        //添加书籍信息
        public static int AddBook(Book book)
        {

            string sql = $"insert into Book (book_id,Book_name,Type_id,Book_writer,Book_press,Book_num,Book_price,Book_place,note) values ({book.ID},'{book.Name}',{book.Type},'{book.Writer}','{book.Press}',{book.Num},{book.Price},'{book.Place}','{book.Note}');";
            return SqlHelper.Query(sql);
        }
        public static int DeleteBook(int book_id) //删除书籍信息
        {

            string sql = $"delete from Book where Book_id = {book_id};";
            return SqlHelper.Query(sql);
        }
        public static int UpdateBookNumInfo(int book_id, int UseNum)//更新书籍数量信息
        {
            string sql = $"update Book set Book_num = Book_num - {UseNum} where Book_id = {book_id};";
            return SqlHelper.Query(sql);
        }
        //检查新书籍类型是否存在
        public static bool IsTypeExist(string typeName)
        {
            string sql = $"select [Type_name] from BookType where [Type_name] = '{typeName}';";
            DataTable dt = SqlHelper.GetDataTable(sql);
            //如果查询结果不为空，说明类型已存在
            return dt.Rows.Count > 0;
        }
        //添加新书籍类型
        public static bool AddBookType(string typeName)
        {
            if (IsTypeExist(typeName))
            {
                //如果类型已存在，返回-1
                return false;
            }
            else
            {
                // 取出书籍类型type_id的最后一个值

                string sql = $"insert into BookType (Type_name,type_id) values ('{typeName}',{GetLastTypeID() + 1});";
                return SqlHelper.Query(sql) > 0;
            }
        }
        // 取出书籍类型type_id的最后一个值
        public static int GetLastTypeID()
        {
            string sql = $"select max(Type_id) from BookType;";
            DataTable dt = SqlHelper.GetDataTable(sql);
            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                return 0; //如果没有类型，返回0
            }
        }
        //删除书籍类型
        public static bool DeleteBookType(int typeId)
        {
            // 删除书籍类型
            string sql = $"delete from BookType where Type_id = {typeId};";
            return SqlHelper.Query(sql) > 0;
        }
        //更新书籍类型
        public static bool UpdateBookType(int typeId, string newTypeName)
        {
            // 更新书籍类型
            string sql = $"update BookType set Type_name = '{newTypeName}' where Type_id = {typeId};";
            return SqlHelper.Query(sql) > 0;
        }
    }
}
