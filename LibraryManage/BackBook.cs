using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.BLL;
using Sunny.UI;
using Library.Models;

namespace LibraryManage
{
    public partial class BackBook: UserControl
    {
        public BackBook()
        {
            InitializeComponent();
        }

        private void gcBackOrAgain_Load(object sender, EventArgs e)
        {
            //设置数据源
            gcBackOrAgain.DataSource = BorrowBookManage.QueryBbook(RoleManager.NowBorrower.Card);
            gcBackOrAgain.RefreshDataSource();
            deAgain.DateTime = DateTime.Now.Date.AddMonths(1); //设置默认续借日期为当前日期加一个月
        }

        private void gvBackOrAgain_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            //将选中行的数据填充到文本框中
            if (gvBackOrAgain.RowCount > 0)
            {
                txtID.Text = gvBackOrAgain.GetFocusedRowCellValue("借还图书编号").ToString();
                txtBookName.Text = gvBackOrAgain.GetFocusedRowCellValue("借还图书名称").ToString();
                txtPrice.Text = gvBackOrAgain.GetFocusedRowCellValue("借还图书价格").ToString();
                date.Text = gvBackOrAgain.GetFocusedRowCellValue("借阅日期").ToString();
                txtInNumber.Text = gvBackOrAgain.GetFocusedRowCellValue("已借图书数量").ToString();
                txtCardID.Text = gvBackOrAgain.GetFocusedRowCellValue("借阅证编号").ToString();
                txtName.Text = gvBackOrAgain.GetFocusedRowCellValue("借阅者姓名").ToString();
                BackDate.Text = DateTime.Now.Date.ToString();
                deAgain.Text = DateTime.Now.Date.AddMonths(1).ToString();
                txtBBID.Text = gvBackOrAgain.GetFocusedRowCellValue("借还编号").ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //清空文本框
            txtID.Text = string.Empty;
            txtBookName.Text = string.Empty;
            txtPrice.Text = string.Empty;
            date.Text = string.Empty;
            txtInNumber.Text = string.Empty;
            txtCardID.Text = string.Empty;
            txtName.Text = string.Empty;
            BackDate.Text = string.Empty;
            txtAgainNum.Text = string.Empty;
            deAgain.Text = string.Empty;
            txtNumber.Text = string.Empty;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //判断文本框是否有内容
            if (string.IsNullOrEmpty(txtID.Text) || string.IsNullOrEmpty(txtBookName.Text) ||
                string.IsNullOrEmpty(txtPrice.Text) || string.IsNullOrEmpty(date.Text) ||
                string.IsNullOrEmpty(txtInNumber.Text) || string.IsNullOrEmpty(txtCardID.Text) ||
                string.IsNullOrEmpty(txtName.Text)|| string.IsNullOrEmpty(txtBBID.Text))
            {
                MessageBox.Show("请先选择要归还的图书！");
                return;
            }
            //验证数据合理性
            if (!int.TryParse(txtNumber.Text, out _))
            {
                MessageBox.Show("请确保归还数量为数字！");
                return;
            }
            //判断归还数量是否有内容
            if (string.IsNullOrEmpty(txtNumber.Text))
            {
                MessageBox.Show("请输入归还数量！");
                return;
            }
            //为Borrow_book赋值
            Borrow_book borrow_Book = new Borrow_book
            {
                ID = Convert.ToInt32(txtID.Text),
                Name = txtBookName.Text,
                Price = Convert.ToDouble(txtPrice.Text),
                BookNumber = Convert.ToInt32(txtInNumber.Text),
                BorrowerID = Convert.ToInt32(txtCardID.Text),
                BorrowerName = txtName.Text,
                Date = Convert.ToDateTime(date.Text),
                Return_Date = DateTime.Now.Date,
                Number = Convert.ToInt32(txtBBID.Text)
            };
            //判断归还数量是否大于已借数量
            if (Convert.ToInt32(txtNumber.Text) > borrow_Book.BookNumber)
            {
                MessageBox.Show("归还数量不能大于已借数量，请重新输入！");
                txtNumber.Text = string.Empty; //清空归还数量文本框
                return;
            }
            //判断归还数量是否小于等于0
            if (Convert.ToInt32(txtNumber.Text) <= 0)
            {
                MessageBox.Show("归还数量必须大于0，请重新输入！");
                return;
            }
            //判断归还数量是否与已借数量相等
            if (Convert.ToInt32(txtNumber.Text) == borrow_Book.BookNumber)
            {
                //调用归还图书方法
                if (BorrowBookManage.BackBook(borrow_Book, Convert.ToInt32(txtNumber.Text)))
                {
                    MessageBox.Show("图书归还成功！");
                    //刷新数据源
                    gcBackOrAgain.DataSource = BorrowBookManage.QueryBbook(RoleManager.NowBorrower.Card);
                    gcBackOrAgain.RefreshDataSource();
                    btnClear_Click(sender, e); //清空文本框内容
                }
                else
                {
                    MessageBox.Show("图书归还失败，请重试！");
                }
            }
            else
            {
                if (BorrowBookManage.BackBook1(borrow_Book, Convert.ToInt32(txtNumber.Text)))
                {
                    MessageBox.Show("图书归还成功！");
                    //刷新数据源
                    gcBackOrAgain.DataSource = BorrowBookManage.QueryBbook(RoleManager.NowBorrower.Card);
                    gcBackOrAgain.RefreshDataSource();
                    btnClear_Click(sender, e); //清空文本框内容
                }
                else
                {
                    MessageBox.Show("图书归还失败，请重试！");
                }
            }
        }

        private void btnAgain_Click(object sender, EventArgs e)
        {
            //判断文本框是否有内容
            if (string.IsNullOrEmpty(txtID.Text) || string.IsNullOrEmpty(txtBookName.Text) ||
                string.IsNullOrEmpty(txtPrice.Text) || string.IsNullOrEmpty(date.Text) ||
                string.IsNullOrEmpty(txtInNumber.Text) || string.IsNullOrEmpty(txtCardID.Text) ||
                string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtBBID.Text))
            {
                MessageBox.Show("请先选择要续借的图书！");
                return;
            }
            //验证数据合理性
            if (!int.TryParse(txtAgainNum.Text, out _))
            {
                MessageBox.Show("请确保续借数量为数字！");
                return;
            }
            //判断续借数量是否有内容
            if (string.IsNullOrEmpty(txtAgainNum.Text))
            {
                MessageBox.Show("请输入续借数量！");
                return;
            }
            //为Borrow_book赋值
            Borrow_book borrow_Book = new Borrow_book
            {
                ID = Convert.ToInt32(txtID.Text),
                Name = txtBookName.Text,
                Price = Convert.ToDouble(txtPrice.Text),
                BookNumber = Convert.ToInt32(txtInNumber.Text),
                BorrowerID = Convert.ToInt32(txtCardID.Text),
                BorrowerName = txtName.Text,
                Date = DateTime.Now.Date,
                Return_Date = DateTime.Now.Date.AddMonths(1),
                Number = Convert.ToInt32(txtBBID.Text)
            };
            //判断续借数量是否大于已借数量
            if (Convert.ToInt32(txtAgainNum.Text) > borrow_Book.BookNumber)
            {
                MessageBox.Show("续借数量不能大于已借数量，请重新输入！");
                return;
            }
            //调用续借图书方法
            if (Convert.ToInt32(txtAgainNum.Text) == borrow_Book.BookNumber)
            {

                if (BorrowBookManage.AgainBackBook1(borrow_Book))
                {
                    MessageBox.Show("图书续借成功！");
                    //刷新数据源
                    gcBackOrAgain.DataSource = BorrowBookManage.QueryBbook(RoleManager.NowBorrower.Card);
                    gcBackOrAgain.RefreshDataSource();
                    btnClear_Click(sender, e); //清空文本框内容
                }
                else
                {
                    MessageBox.Show("图书续借失败，请重试！");
                }
            }
            else
            {
                if (BorrowBookManage.AgainBackBook(borrow_Book, Convert.ToInt32(txtAgainNum.Text)))
                {
                    MessageBox.Show("图书续借成功！");
                    //刷新数据源
                    gcBackOrAgain.DataSource = BorrowBookManage.QueryBbook(RoleManager.NowBorrower.Card);
                    gcBackOrAgain.RefreshDataSource();
                    btnClear_Click(sender, e); //清空文本框内容
                }
                else
                {
                    MessageBox.Show("图书续借失败，请重试！");
                }
            }
        }

        private void BackBook_Load(object sender, EventArgs e)
        {
            gcBackOrAgain.DataSource = BorrowBookManage.QueryBbook(RoleManager.NowBorrower.Card);
            gcBackOrAgain.RefreshDataSource();
        }
    }
}
