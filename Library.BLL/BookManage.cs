using Library.DAL;
using Library.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.BLL
{
    public class BookManage
    {
        public static DataTable GetBookInfo()
        {
            return BookDAL.GetBookInfo();
        }
        public static DataTable GetBookAllInfo()
        {
            return BookDAL.GetBookAllInfo();
        }
        public static DataTable GetBookID()
        {
           return BookDAL.GetBookID();
        }
        public static DataTable GetBookType()
        {
            return BookDAL.GetBookType();
        }
        public static DataTable GetBookTypeOther()
        {
            return BookDAL.GetBookTypeOther();
        }
        public static DataTable GetBookNote()
        {
            return BookDAL.GetBookNote();
        }
        public static int GetBookType(string str)
        {
           DataTable dt = BookDAL.GetBookType(str);
            //取出查询结果的第一行第一列的值
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                return -1; //如果没有找到对应的类型，返回-1
            }
        }

        public static DataTable GetBook(int type_id)  //根据type_id查询书籍信息
        {
           return BookDAL.GetBook(type_id);
        }
        //更新书籍信息
        public static int UpdateBook(Book book)
        {
            return BookDAL.UpdateBook(book);
        }
        //添加书籍信息
        public static int AddBook(Book book)
        {
            return BookDAL.AddBook(book);
        }
        public static int DeleteBook(int book_id) //删除书籍信息
        {
           return BookDAL.DeleteBook(book_id);
        }
        public static int UpdateBookNumInfo(int book_id, int UseNum)//更新书籍数量信息
        {
            return BookDAL.UpdateBookNumInfo(book_id, UseNum);
        }
        //检查新书籍类型是否存在
        public static bool IsTypeExist(string typeName)
        {
            return BookDAL.IsTypeExist(typeName);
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
                return BookDAL.AddBookType(typeName);
            }
        }
        //删除书籍类型
        public static bool DeleteBookType(int typeId)
        {
            // 检查类型是否存在
            if (typeId <= 0)
            {
                return false;
            }
            // 删除书籍类型
            return BookDAL.DeleteBookType(typeId);
        }
        //更新书籍类型
        public static bool UpdateBookType(int typeId, string newTypeName)
        {
            // 检查类型是否存在
            if (typeId <= 0 || string.IsNullOrEmpty(newTypeName))
            {
                return false;
            }
            return BookDAL.UpdateBookType(typeId, newTypeName);
        }
    }
}
