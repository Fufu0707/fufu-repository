using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    public class Borrower//借阅者信息表
    {
        public int ID { get; set; }//借阅者编号
        public string Name { get; set; }//借阅者姓名
        public int Account { get; set; }//借阅者账号
        public string Password { get; set; }//借阅者密码
        public string Phone { get; set; }//借阅者电话
        public int Sex { get; set; }//借阅者性别
        public int Card {  get; set; }//借阅证号
        public Borrower()
        {
        }

        public Borrower(string name, int account, string password, string phone, int sex)
        {
            this.Name = name;
            this.Account = account;
            this.Password = password;
            this.Phone = phone;
            this.Sex = sex;
        }
    }
}
