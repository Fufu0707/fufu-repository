using Library.DAL;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Models;

namespace Library.BLL
{
    public class UserManage
    {
        public static Admin GetAdmin(string userAccount, string pwd)  // 获取管理员信息验证
        {
            Admin user = null;
            DataTable dt = UserDAL.GetAdmin(userAccount, pwd);
            if (dt.Rows.Count > 0)
            {
                user = new Admin();
                user.Account = dt.Rows[0]["Admin_account"].ToString();
                user.Password = dt.Rows[0]["Admin_pwd"].ToString();
                user.Role = Convert.ToInt32(dt.Rows[0]["Admin_role"]);
                user.Name = dt.Rows[0]["Admin_name"].ToString();
            }
            return user;
        }
        public static Borrower GetBorrower(int userAccount, string pwd)// 获取借阅者信息验证
        {
            Borrower borrower = null;
            DataTable dt = UserDAL.GetBorrower(userAccount, pwd);
            if (dt.Rows.Count > 0)
            {
                borrower = new Borrower();
                borrower.Account = Convert.ToInt32(dt.Rows[0]["Borrower_account"]);
                borrower.Password = dt.Rows[0]["Borrower_pwd"].ToString();
                borrower.Name = dt.Rows[0]["Borrower_name"].ToString();
                borrower.Sex = Convert.ToInt32(dt.Rows[0]["Borrower_sex"]);
            }
            return borrower;
        }
        public static bool QueryBorrower(int account)//查询借阅者信息
        {
           DataTable dt = UserDAL.QueryBorrower(account);
            if (dt.Rows.Count > 0)
            {
                return true; //存在
            }
            else
            {
                return false; //不存在
            }
        }
        public static bool AddBorrower(Borrower borrower)//添加借阅者信息
        {
            return UserDAL.AddBorrower(borrower);
        }
        public static bool GetFindPwd(int Account, string Phone)//根据账号和电话查询借阅者信息，查看是否存在用户
        {
            DataTable dt = UserDAL.GetFindPwd(Account, Phone);
            if (dt.Rows.Count > 0)
            {
                return true; //存在
            }
            else
            {
                return false; //不存在
            }
        }
        public static bool ResetPwd(int Account, string NewPwd)//修改借阅者密码
        {
            return UserDAL.ResetPwd(Account, NewPwd);
        }

        public static DataTable GetCardB(int account)//查询是否存在借阅证号
        {
            return UserDAL.GetCardB(account);
        }
        //填充借阅者信息
        public static DataTable GetBorrowerInfo()
        {
            return UserDAL.GetBorrowerInfo();
        }
        //删除借阅者信息
         public static bool DeleteBorrower(int account)
        {
            return UserDAL.DeleteBorrower(account);
        }
        //更新借阅者信息
        public static bool UpdateBorrower(Borrower borrower)
        {
            return UserDAL.UpdateBorrower(borrower);
        }
        //查询管理员信息
        public static DataTable GetAdminInfo()
        {
            return UserDAL.GetAdminInfo();
        }
        //查询管理员信息是否存在
        public static bool QueryAdmin(string account)//查询借阅者信息
        {
           DataTable dt = UserDAL.QueryAdmin(account);
            if (dt.Rows.Count > 0)
            {
                return true; //存在
            }
            else
            {
                return false; //不存在
            }
        }
        //添加管理员信息
        public static bool AddAdmin(Admin admin)
        {
            return UserDAL.AddAdmin(admin);
        }
        //删除管理员信息
        public static bool DeleteAdmin(int ID)
        {
          return UserDAL.DeleteAdmin(ID);
        }
        //更新管理员信息
        public static bool UpdateAdmin(Admin admin,int id)
        {
            return UserDAL.UpdateAdmin(admin, id);
        }
    }
}
