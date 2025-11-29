using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    public class Admin//管理员
    {
        public int ID { get; set; }//管理员ID
        public string Name { get; set; }//管理员姓名
        public int Sex { get; set; }//管理员性别
        public string Account { get; set; }//管理员账号
        public string Password { get; set; }//管理员密码
        public string Phone { get; set; }//管理员电话
        public int Role { get; set; }//管理员角色 0:图书管理员 1:系统管理员

    }
}
