using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Models;

namespace Library.BLL
{
    public class RoleManager//记录当前登录的用户的角色信息
    {
        public static Admin NowAdmin = new Admin(); //当前登录的管理员信息
        public static Borrower NowBorrower = new Borrower(); //当前登录的借阅者信息
        public static Borrow_card NowCard = new Borrow_card();//当前登录的借阅证信息
    }
}
