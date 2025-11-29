using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Models
{
    public class Borrow_card//借书证信息表
    {
        public int ID { get; set; }//借书证编号
        public DateTime Date { get; set; }//借书证的发放日期
        public DateTime Expire_date { get; set; }//借书证的过期日期
        public int Num { get; set; }//借书证的借书数量上限
        public int Usernum { get; set; }//借书证的借书数量
    }
}
