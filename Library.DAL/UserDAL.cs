using Library.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DAL
{
    public class UserDAL
    {
        public static DataTable GetAdmin(string userAccount, string pwd)  // 获取管理员信息验证
        { 
            string sql = $"select * from Library.dbo.[Admin] where Admin_account='{userAccount}' and Admin_pwd='{pwd}'";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable GetBorrower(int userAccount, string pwd)// 获取借阅者信息验证
        {
            string sql = $"select * from Library.dbo.Borrower where Borrower_account={userAccount} and Borrower_pwd='{pwd}'";
            return SqlHelper.GetDataTable(sql);
        }
        public static DataTable QueryBorrower(int account)//查询借阅者信息
        {
            string sql = $"select * from Library.dbo.Borrower where Borrower_account={account}";
            return SqlHelper.GetDataTable(sql);
        }
        public static bool AddBorrower(Borrower borrower)//添加借阅者信息
        {
            string sql = $"insert into borrower values('{borrower.Name}',null,{borrower.Sex},'{borrower.Phone}','{borrower.Password}',{borrower.Account})";
            return SqlHelper.Query(sql) > 0;
        }
        public static DataTable GetFindPwd(int Account, string Phone)//根据账号和电话查询借阅者信息，查看是否存在用户
        {
            string sql = $"select * from Library.dbo.Borrower where Borrower_account={Account} and Borrower_phone='{Phone}'";
            return SqlHelper.GetDataTable(sql);
            
        }
        public static bool ResetPwd(int Account, string NewPwd)//修改借阅者密码
        {
            string sql = $"update Library.dbo.Borrower set Borrower_pwd='{NewPwd}' where Borrower_account={Account}";
            return SqlHelper.Query(sql) > 0;
        }

        public static DataTable GetCardB(int account)//查询是否存在借阅证号
        {
            string sql = $"select B_card_ID from Library.dbo.Borrower where Borrower_account = {account}";
            return SqlHelper.GetDataTable(sql);
        }
        //填充借阅者信息
        public static DataTable GetBorrowerInfo()
        {
            string sql = $"select borrower.Borrower_account as '借阅者账号',borrower.B_card_ID as '借阅证号',borrower.Borrower_ID as '借阅者编号',borrower.Borrower_name as '借阅者姓名',cast(Borrower_sex as varchar(10))as '借阅者性别',borrower.Borrower_phone as '电话号码',borrower.Borrower_pwd as '密码',Borrow_card.B_card_date as '办理时间',Borrow_card.B_card_Expire_date as '到期时间',Borrow_card.B_card_num as '已借数量',Borrow_card.B_card_usernum as '可借数量' from Borrower left join Borrow_card on Borrow_card.BorrowerID = Borrower.Borrower_ID";
            return SqlHelper.GetDataTable(sql);
        }
        //删除借阅者信息
        public static bool DeleteBorrower(int account)
        {
            string sql = $"delete from Library.dbo.Borrower where Borrower_account={account}";
            return SqlHelper.Query(sql) > 0;
        }
        //更新借阅者信息
        public static bool UpdateBorrower(Borrower borrower)
        {
            string sql = $"update Borrower SET borrower_name = '{borrower.Name}',borrower_sex = {borrower.Sex},borrower_pwd = '{borrower.Password}',borrower_phone = '{borrower.Phone}',borrower_account = {borrower.Account} where borrower_ID = {borrower.ID}";
            return SqlHelper.Query(sql) > 0;
        }
        //查询管理员信息
        public static DataTable GetAdminInfo()
        {
            string sql = $"select Admin_ID as '管理员编号',Admin_account as '管理员账号',Admin_name as '管理员姓名',Admin_pwd as '管理员密码',cast(Admin_sex as varchar(5)) as '管理员性别',Admin_phone as '管理员电话',Admin_role as '管理员级别' from Library.dbo.Admin";
            return SqlHelper.GetDataTable(sql);
        }
        //查询管理员信息是否存在
        public static DataTable QueryAdmin(string account)//查询借阅者信息
        {
            string sql = $"select * from Admin where Admin_account='{account}'";
            return SqlHelper.GetDataTable(sql);
        }
        //添加管理员信息
        public static bool AddAdmin(Admin admin)
        {
            string sql = $"insert into admin values('{admin.Name}',{admin.Sex},'{admin.Phone}','{admin.Password}','{admin.Account}',{admin.Role})";
            return SqlHelper.Query(sql) > 0;
        }
        //删除管理员信息
        public static bool DeleteAdmin(int ID)
        {
            string sql = $"delete from Library.dbo.Admin where Admin_ID ='{ID}'";
            return SqlHelper.Query(sql) > 0;
        }
        //更新管理员信息
        public static bool UpdateAdmin(Admin admin, int id)
        {
            string sql = $"update admin SET admin_name = '{admin.Name}',admin_sex = {admin.Sex},admin_pwd = '{admin.Password}',admin_phone = '{admin.Phone}',admin_account = '{admin.Account}',admin_role = {admin.Role} where admin_ID = {id}";
            return SqlHelper.Query(sql) > 0;
        }
    }
}
