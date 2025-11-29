using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    class Reserve//预借图书信息表
    {
        public string ID { get; set; } //预借图书编号
        public string Name { get; set; }//预借图书名称
        public string Writer { get; set; } //预借图书作者
        public int Price { get; set; }//预借图书价格
        public string BookNumber { get; set; }//预借图书数量
        public string BorrowName { get; set; } //预借图书借阅人姓名
        public string BorrowID { get; set; } //预借图书借阅证编号
        public int Number {  get; set; }//预借图书编号
    }
}
