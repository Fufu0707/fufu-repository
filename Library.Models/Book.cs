using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    public class Book//图书信息表
    {
        public int ID { get; set; } //图书ID
        public string Name { get; set; } //图书名称
        public int Type { get; set; }//图书类型
        public string Writer { get; set; } //图书作者
        public string Press { get; set; } //图书出版社
        public double Price { get; set; } //图书价格
        public int Num { get; set; } //图书数量
        public string Place { get; set; } //图书存放位置
        public string Note { get; set; }//图书简介
    }
}
