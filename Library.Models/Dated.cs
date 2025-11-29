using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    public class Dated//逾期记录表
    {
        public int ID { get; set; } //逾期图书编号
        public string Name { get; set; }//逾期图书名称
        public string BorrowName { get; set; } //逾期图书借阅人姓名
        public int BorrowID { get; set; }//逾期图书借阅人编号
        public double Money { get; set; } //罚款金额
        public int Number { get; set; }//逾期记录编号
    }
}
