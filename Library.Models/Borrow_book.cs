using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    public class Borrow_book//借还图书信息表
    {
        public int ID { get; set; } //借还图书编号
        public string Name { get; set; }//借还图书名称
        public double Price { get; set; }//借还图书价格
        public int BookNumber { get; set; }//借还图书数量
        public int BorrowerID { get; set; } //借还图书的借阅证编号
        public string BorrowerName { get; set; }//借还图书的借阅者姓名
        public DateTime Date { get; set; }//借还图书的借阅日期
        public DateTime Return_Date { get; set; }//借还图书的归还日期
        public int Number { get; set; }//借还编号

    }
}
