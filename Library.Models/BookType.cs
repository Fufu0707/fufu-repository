using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    public class BookType//图书类型表
    {
        public string Name { get; set; }//图书类型名称
        public int ID { get; set; } //图书类型编号
        public int ParentID { get; set; } //父类型编号
    }
}
