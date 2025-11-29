using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.Models;
using Library.BLL;

namespace LibraryManage
{
    public partial class BookMan : UserControl
    {
        public BookMan()
        {
            InitializeComponent();
            // 初始化时绑定数据
            treeList1.DataSource = BookManage.GetBookTypeOther();
            treeList1.KeyFieldName = "Type_ID";
            treeList1.ParentFieldName = "Parent_ID";
        }

        private void gridControl1_Load(object sender, EventArgs e)
        {
            //设置数据源
            gcSearchBook.DataSource = BookManage.GetBookAllInfo();
            gcSearchBook.RefreshDataSource();
        }
        private void DeleteBox()
        {
            //清除文本框内容
            if (gcSearchBook.Visible)
            {
                txtID.Text = string.Empty;
                txtName.Text = string.Empty;
                cbType.Text = string.Empty;
                txtWriter.Text = string.Empty;
                txtPress.Text = string.Empty;
                txtNum.Text = string.Empty;
                txtPrice.Text = string.Empty;
                txtPlace.Text = string.Empty;
                Note.Text = string.Empty; // 清除书籍简介
            }
        }
        private void treeList1_FocusedNodeChanged(object sender, DevExpress.XtraTreeList.FocusedNodeChangedEventArgs e)
        {
            var node = e.Node;
            if (node == null) return;
            // 获取选中节点的Type_ID
            object typeIdObj = node.GetValue("Type_ID");
            int typeId = typeIdObj is DBNull ? 0 : Convert.ToInt32(typeIdObj);
            // 根据Type_ID过滤图书信息
            gcSearchBook.DataSource = BookManage.GetBook(typeId);
            // 刷新数据源
            gcSearchBook.RefreshDataSource();

        }

        private void treeList1_DoubleClick(object sender, EventArgs e)
        {
            // 刷新数据源
            gcSearchBook.DataSource = BookManage.GetBookInfo();
            gcSearchBook.RefreshDataSource();
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            // 获取选中行的数据
            txtID.Text = gvBook.GetFocusedRowCellValue("书籍编号")?.ToString() ?? string.Empty;
            txtName.Text = gvBook.GetFocusedRowCellValue("书籍名称")?.ToString() ?? string.Empty;
            cbType.Text = gvBook.GetFocusedRowCellValue("书籍类型")?.ToString() ?? string.Empty;
            txtWriter.Text = gvBook.GetFocusedRowCellValue("作者")?.ToString() ?? string.Empty;
            txtPress.Text = gvBook.GetFocusedRowCellValue("出版社")?.ToString() ?? string.Empty;
            txtNum.Text = gvBook.GetFocusedRowCellValue("书籍数量")?.ToString() ?? string.Empty;
            txtPrice.Text = gvBook.GetFocusedRowCellValue("书籍价格")?.ToString() ?? string.Empty;
            txtPlace.Text = gvBook.GetFocusedRowCellValue("书籍位置")?.ToString() ?? string.Empty;
            // 如果需要显示书籍简介，可以在这里添加代码
            Note.Text = gvBook.GetFocusedRowCellValue("书籍简介")?.ToString() ?? string.Empty;
        }
        public static bool IsBookIDExist(int bookID)
        {
            DataTable data = BookManage.GetBookID(); // 获取所有书籍编号

            if (data == null || data.Rows.Count == 0)
                return false;

            // 查询是否存在相同编号
            for (int i = 0; i < data.Rows.Count; i++) {
                if (bookID == Convert.ToInt32(data.Rows[i]["Book_Id"].ToString()))
                    return true;
            }
            return false;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        { 
            // 检查必填字段是否为空
            if (string.IsNullOrEmpty(txtID.Text) || string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(cbType.Text) ||
                string.IsNullOrEmpty(txtWriter.Text) || string.IsNullOrEmpty(txtPress.Text) || string.IsNullOrEmpty(txtNum.Text) ||
                string.IsNullOrEmpty(txtPlace.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("请填写所有必填字段。");
                return;
            }
            //验证数据合理性
            if (!int.TryParse(txtID.Text.Trim(), out int bookID) || bookID <= 0)
            {
                MessageBox.Show("书籍编号必须为正整数。");
                return;
            }
            if (!int.TryParse(txtNum.Text.Trim(), out int bookNum) || bookNum < 0)
            {
                MessageBox.Show("书籍数量必须为非负整数。");
                return;
            }
            if (!int.TryParse(txtPrice.Text.Trim(), out int bookPrice) || bookPrice < 0)
            {
                MessageBox.Show("书籍价格必须为非负整数。");
                return;
            }
            // 获取选中行的数据
            Book book = new Book();
            book.ID = Convert.ToInt32(txtID.Text);
            book.Name = txtName.Text.Trim();
            book.Type = BookManage.GetBookType(cbType.Text.Trim());
            book.Writer = txtWriter.Text.Trim();
            book.Press = txtPress.Text.Trim();
            book.Num = Convert.ToInt32(txtNum.Text.Trim());
            book.Price = Convert.ToInt32(txtPrice.Text.Trim());
            book.Place = txtPlace.Text.Trim();
            book.Note = Note.Text.Trim();
            //检查该书是否已存在
            if (IsBookIDExist(book.ID))
            {
                MessageBox.Show("该书籍编号已存在，请使用其他编号。");
                return;
            }
            // 调用业务逻辑层方法更新书籍信息
            if (BookManage.AddBook(book) > 0)
            {
                MessageBox.Show("书籍信息添加成功。");
                // 刷新数据源
                gcSearchBook.DataSource = BookManage.GetBookAllInfo();
                gcSearchBook.RefreshDataSource();
                DeleteBox();
            }
            else
            {
                MessageBox.Show("书籍信息添加失败，请重试。");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // 检查必填字段是否为空
            if (string.IsNullOrEmpty(txtID.Text) || string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(cbType.Text) ||
                string.IsNullOrEmpty(txtWriter.Text) || string.IsNullOrEmpty(txtPress.Text) || string.IsNullOrEmpty(txtNum.Text) ||
                string.IsNullOrEmpty(txtPlace.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("请填写所有必填字段。");
                return;
            }
            //验证数据合理性
            if (!int.TryParse(txtID.Text.Trim(), out int bookID) || bookID <= 0)
            {
                MessageBox.Show("书籍编号必须为正整数。");
                return;
            }
            if (!int.TryParse(txtNum.Text.Trim(), out int bookNum) || bookNum < 0)
            {
                MessageBox.Show("书籍数量必须为非负整数。");
                return;
            }
            if (!int.TryParse(txtPrice.Text.Trim(), out int bookPrice) || bookPrice < 0)
            {
                MessageBox.Show("书籍价格必须为非负整数。");
                return;
            }

            // 获取选中行的数据
            Book book = new Book();
            book.ID = Convert.ToInt32(gvBook.GetFocusedRowCellValue("书籍编号")?.ToString());
            book.Name = txtName.Text.Trim();
            book.Type = BookManage.GetBookType(cbType.Text.Trim());
            book.Writer = txtWriter.Text.Trim();
            book.Press = txtPress.Text.Trim();
            book.Num = Convert.ToInt32(txtNum.Text.Trim());
            book.Price = Convert.ToInt32(txtPrice.Text.Trim());
            book.Place = txtPlace.Text.Trim();
            book.Note = Note.Text.Trim();
           
            // 调用业务逻辑层方法更新书籍信息
            if (BookManage.UpdateBook(book) > 0)
            {
                MessageBox.Show("书籍信息更新成功。");
                // 刷新数据源
                gcSearchBook.DataSource = BookManage.GetBookAllInfo();
                gcSearchBook.RefreshDataSource();
                DeleteBox();
            }
            else
            {
                MessageBox.Show("书籍信息更新失败，请重试。");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 检查是否选中行
            if (gvBook.FocusedRowHandle <= 0)
            {
                MessageBox.Show("请先选择要删除的书籍记录。");
                return;
            }
            // 获取选中行的书籍编号
            int bookID = Convert.ToInt32(txtID.Text.Trim());
            if (bookID == 0)
            {
                MessageBox.Show("请选择要删除的书籍记录。");
                return;
            }
            // 确认删除操作
            DialogResult result = MessageBox.Show($"确定要删除书籍编号为 {bookID} 的记录吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // 调用业务逻辑层方法删除书籍信息
                if (BookManage.DeleteBook(bookID) > 0)
                {
                    MessageBox.Show("书籍信息删除成功。");
                    // 刷新数据源
                    gcSearchBook.DataSource = BookManage.GetBookAllInfo();
                    gcSearchBook.RefreshDataSource();
                    DeleteBox();
                }
                else
                {
                    MessageBox.Show("书籍信息删除失败，请重试。");
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            //导出GridControl里的数据到Excel
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
                saveFileDialog.Title = "保存为Excel文件";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    gcSearchBook.ExportToXlsx(saveFileDialog.FileName);
                    MessageBox.Show("数据导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数据导出失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DeleteBox();// 清除文本框内容
        }

        private void BookMan_Load(object sender, EventArgs e)
        {
            //为cbType绑定数据源
            cbType.DataSource = BookManage.GetBookTypeOther();
            cbType.DisplayMember = "书籍类型"; // 显示的列
            cbType.Text = "";
        }

    }
}
