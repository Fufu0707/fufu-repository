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
using DevExpress.Utils;
using DevExpress.CodeParser;
using System.IO;
using Library.Models;
using Sunny.UI;

namespace LibraryManage
{
    public partial class BorrowBOOK: UserControl
    {
        public BorrowBOOK()
        {
            InitializeComponent();
            // 初始化时绑定数据
            treeList1.DataSource = BookManage.GetBookTypeOther();
            treeList1.KeyFieldName = "Type_ID";
            treeList1.ParentFieldName = "Parent_ID";
            //设置数据源
            gcBorrow.DataSource = BookManage.GetBookInfo();

            // 初始化 DateEdit 控件
            date.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            date.Properties.DisplayFormat.FormatString = "yyyy-MM-dd";

            // 设置 DateEdit 的值为当前日期（忽略时间）
            date.DateTime = System.DateTime.Now.Date;

            // 可选：刷新控件
            date.Refresh();

            // 初始化 DateEdit 控件
            BackDate.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            BackDate.Properties.DisplayFormat.FormatString = "yyyy-MM-dd";

            // 设置 DateEdit 的值为当前日期（忽略时间）
            BackDate.DateTime = System.DateTime.Now.Date.AddMonths(1);

            // 可选：刷新控件
            BackDate.Refresh();
        }

        private void BorrowBOOK_Load(object sender, EventArgs e)
        {
            //根据当前登录的用户角色将数据展示出来
            txtCardID.Text = RoleManager.NowBorrower.Card.ToString();
            txtName.Text = RoleManager.NowBorrower.Name;
            int sx = RoleManager.NowBorrower.Sex;
            if (sx == 1)
            {
                txtSex.Text = "男";
            }
            else
            {
                txtSex.Text = "女";
            }
            DataTable dt = BorrowBookManage.CardBookNum();
            string can = null;
            string incan = null;
            if (dt.Rows.Count > 0)
            {
                 can = dt.Rows[0]["可借书数"].ToString();
                incan = dt.Rows[0]["已借书数"].ToString();
            }
            else
            {
                can = "0";
                incan = "0";
            }
            txtState.Text = string.Format("可借{0}本，已借{1}本", can,incan);

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            //根据输入的书籍编号将书籍信息展示出来
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("请输入书籍编号");
                return;
            }
            //验证书籍编号是否为数字
            if (!int.TryParse(txtID.Text, out _))
            {
                MessageBox.Show("书籍编号必须为数字");
                return;
            }
            int bookId;
            if (int.TryParse(txtID.Text, out bookId))
            {
                DataTable dt = BookManage.GetBookInfo();
                DataRow[] rows = dt.Select($"书籍编号 = {bookId}");
                if (rows.Length > 0)
                {
                    gcBorrow.DataSource = rows.CopyToDataTable();
                }
                else
                {
                    MessageBox.Show("未找到对应的书籍信息");
                    gcBorrow.DataSource = null; // 清空数据源
                }
            }
            else
            {
                MessageBox.Show("书籍编号格式不正确");
            }
            //将数据展示在选项框中
            txtBookName.Text = gvBook.GetFocusedRowCellValue("书籍名称")?.ToString() ?? string.Empty;
            txtType.Text = gvBook.GetFocusedRowCellValue("书籍类型")?.ToString() ?? string.Empty;
            txtBookNum.Text = gvBook.GetFocusedRowCellValue("书籍数量")?.ToString() ?? string.Empty;
            txtPrice.Text = gvBook.GetFocusedRowCellValue("书籍价格")?.ToString() ?? string.Empty;
            txtAdress.Text = gvBook.GetFocusedRowCellValue("书籍位置")?.ToString() ?? string.Empty;
            DataTable dtNote = BookManage.GetBookNote();
            //根据选择的书籍编号获取书籍简介
            DataRow[] noteRows = dtNote.Select($"书籍编号 = {bookId}");
            if (noteRows.Length > 0)
            {
                Note.Text = noteRows[0]["书籍简介"]?.ToString() ?? string.Empty;
            }
            else
            {
                Note.Text = "未找到书籍简介";
            }
        }

        private void treeList1_DoubleClick(object sender, EventArgs e)
        {
            // 刷新数据源
            gcBorrow.DataSource = BookManage.GetBookInfo();
            gcBorrow.RefreshDataSource();
        }

        private void treeList1_FocusedNodeChanged(object sender, DevExpress.XtraTreeList.FocusedNodeChangedEventArgs e)
        {
            var node = e.Node;
            if (node == null) return;
            // 获取选中节点的Type_ID
            object typeIdObj = node.GetValue("Type_ID");
            int typeId = typeIdObj is DBNull ? 0 : Convert.ToInt32(typeIdObj);
            // 根据Type_ID过滤图书信息
            gcBorrow.DataSource = BookManage.GetBook(typeId);
            // 刷新数据源
            gcBorrow.RefreshDataSource();
        }

        private void gcBorrow_Load(object sender, EventArgs e)
        {
            gcBorrow.DataSource = BookManage.GetBookInfo();
        }

        private void gvBook_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            //将数据展示在选项框中
            txtID.Text = gvBook.GetFocusedRowCellValue("书籍编号")?.ToString() ?? string.Empty;
            txtBookName.Text = gvBook.GetFocusedRowCellValue("书籍名称")?.ToString() ?? string.Empty;
            txtType.Text = gvBook.GetFocusedRowCellValue("书籍类型")?.ToString() ?? string.Empty;
            txtBookNum.Text = gvBook.GetFocusedRowCellValue("书籍数量")?.ToString() ?? string.Empty;
            txtPrice.Text = gvBook.GetFocusedRowCellValue("书籍价格")?.ToString() ?? string.Empty;
            txtAdress.Text = gvBook.GetFocusedRowCellValue("书籍位置")?.ToString() ?? string.Empty;
            DataTable dtNote = BookManage.GetBookNote();
            //根据选择的书籍编号获取书籍简介
            if (int.TryParse(txtID.Text, out int bookId))
            {
                DataRow[] noteRows = dtNote.Select($"书籍编号 = {bookId}");
                if (noteRows.Length > 0)
                {
                    Note.Text = noteRows[0]["书籍简介"]?.ToString() ?? string.Empty;
                }
                else
                {
                    Note.Text = "未找到书籍简介";
                }
            }
            else
            {
                Note.Text = "书籍编号格式不正确";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // 清空所有输入框
            txtID.Text = string.Empty;
            txtBookName.Text = string.Empty;
            txtType.Text = string.Empty;
            txtBookNum.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtAdress.Text = string.Empty;
            txtNumber.Text = string.Empty;
            Note.Text = string.Empty;
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            // 检查输入是否完整
            if (string.IsNullOrEmpty(txtID.Text) || string.IsNullOrEmpty(txtNumber.Text))
            {
                MessageBox.Show("请填写完整的书籍编号和借阅数量");
                return;
            }
            if (!int.TryParse(txtID.Text, out int bookId) || !int.TryParse(txtNumber.Text, out int borrowNumber))
            {
                MessageBox.Show("书籍编号或借阅数量格式不正确");
                return;
            }
            if (borrowNumber <= 0)
            {
                MessageBox.Show("借阅数量必须大于0");
                return;
            }
            // 检查可借书数
            DataTable dt = BorrowBookManage.CardBookNum();
            if (dt.Rows.Count > 0)
            {
                int canBorrow = Convert.ToInt32(dt.Rows[0]["可借书数"]);
                int alreadyBorrowed = Convert.ToInt32(dt.Rows[0]["已借书数"]);
                if (borrowNumber > canBorrow)
                {
                    MessageBox.Show($"可借书数不足，您只能借阅 {canBorrow} 本书");
                    return;
                }
            }
            else
            {
                MessageBox.Show("未找到借书证信息，请联系管理员");
                return;
            }
            // 检查书籍数量
            DataTable bookInfo = BookManage.GetBookInfo();
            DataRow[] bookRows = bookInfo.Select($"书籍编号 = {bookId}");
            if (bookRows.Length == 0)
            {
                MessageBox.Show("未找到对应的书籍信息");
                return;
            }
            int availableBooks = Convert.ToInt32(bookRows[0]["书籍数量"]);
            if (borrowNumber > availableBooks)
            {
                MessageBox.Show($"书籍数量不足，您只能借阅 {availableBooks} 本书");
                return;
            }
            // 执行借书操作
            DateTime borrowDate = date.DateTime.Date; // 获取借书日期
            Borrow_book borrow_Book = new Borrow_book();
            //填充借还图书信息
            borrow_Book.ID = bookId;
            borrow_Book.Name = txtBookName.Text;
            borrow_Book.BookNumber = borrowNumber;
            borrow_Book.BorrowerID = RoleManager.NowBorrower.Card;
            borrow_Book.BorrowerName = RoleManager.NowBorrower.Name;
            borrow_Book.Date = borrowDate;
            borrow_Book.Price = txtPrice.Text.ToDouble();
            //调用BorrowBookManage里的方法执行借书操作
            if (BorrowBookManage.AddSomeInBbook(borrow_Book) > 0)
            {
                MessageBox.Show("借书成功");
                // 更新已借书数
                if (CardManage.UpdateBbookUse(RoleManager.NowBorrower.Card, borrowNumber))
                {
                    MessageBox.Show("借书证使用次数已更新");
                    //更新借书界面
                    BorrowBOOK_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("借书证使用次数更新失败，请联系管理员");
                }
                // 更新书籍数量
                if (BookManage.UpdateBookNumInfo(bookId, borrowNumber) > 0)
                {
                    //刷新GridView信息
                    gcBorrow.DataSource = BookManage.GetBookInfo();
                    gcBorrow.RefreshDataSource();
                }
                else
                {
                    MessageBox.Show("书籍数量更新失败，请联系管理员");
                }
                // 清空输入框
                btnClear_Click(sender, e);
            }
            else
            {
                MessageBox.Show("借书失败，请稍后重试");
            }
        }
    }
}
