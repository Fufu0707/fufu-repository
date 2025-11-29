using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraTreeList;
using Library.BLL;

namespace LibraryManage
{
    public partial class TypeControl : UserControl
    {
        public TypeControl()
        {
            InitializeComponent();
        }
        private void gcType_Load(object sender, EventArgs e)
        {
            // 设置数据源
            gcType.DataSource = BookManage.GetBookType();
            gcType.RefreshDataSource();
        }

        private void uNewType_Click_1(object sender, EventArgs e)
        {
            // 检查类型文本框是否为空
            if (string.IsNullOrEmpty(txtType.Text.Trim()))
            {
                MessageBox.Show("请输入书籍类型。");
                return;
            }
            // 获取类型名称
            string typeName = txtType.Text.Trim();
            // 检查类型是否已存在
            if (BookManage.IsTypeExist(typeName))
            {
                MessageBox.Show("该书籍类型已存在，请输入其他类型名称。");
                return;
            }
            // 调用业务逻辑层方法添加新书籍类型
            if (BookManage.AddBookType(typeName))
            {
                MessageBox.Show("书籍类型添加成功。");
                // 刷新数据源
                gcType.DataSource = BookManage.GetBookType();
                gcType.RefreshDataSource(); 
                ubtnClear_Click(sender, e);
            }
            else
            {
                MessageBox.Show("书籍类型添加失败，请重试。");
            }
        }

        private void ubtnClear_Click(object sender, EventArgs e)
        {
            // 清空文本框
            txtType.Text = string.Empty; // 清空类型文本框
            txtId.Text = string.Empty;
        }

        private void ubtnDelete_Click(object sender, EventArgs e)
        {
            // 检查是否选中类型
            if (string.IsNullOrEmpty(txtId.Text.Trim()))
            {
                MessageBox.Show("请选择要删除的书籍类型。");
                return;
            }
            // 获取选中类型的ID
            int typeId;
            if (!int.TryParse(txtId.Text.Trim(), out typeId))
            {
                MessageBox.Show("无效的书籍类型ID，请检查输入。");
                return;
            }
            //确认该类型是否有图书
            if (BookManage.GetBook(typeId).Rows.Count > 0)
            {
                MessageBox.Show("该书籍类型下有图书，无法删除。");
                return;
            }
            // 调用业务逻辑层方法删除书籍类型
            if (BookManage.DeleteBookType(typeId))
            {
                //确认是否删除
                DialogResult result = MessageBox.Show("确定要删除该书籍类型吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }
                MessageBox.Show("书籍类型删除成功。");
                // 刷新数据源
                gcType.DataSource = BookManage.GetBookType();
                gcType.RefreshDataSource();
                ubtnClear_Click(sender, e);
            }
            else
            {
                MessageBox.Show("书籍类型删除失败，请重试。");
            }
        }

        private void gvType_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            // 将选中行的数据填充到文本框中
            if (gvType.RowCount > 0)
            {
                txtId.Text = gvType.GetFocusedRowCellValue("类型编号").ToString();
                txtType.Text = gvType.GetFocusedRowCellValue("书籍类型").ToString();
            }
        }

        private void ubtnUpdate_Click(object sender, EventArgs e)
        {
            // 检查类型文本框是否为空
            if (string.IsNullOrEmpty(txtType.Text.Trim()) || string.IsNullOrEmpty(txtId.Text.Trim()))
            {
                MessageBox.Show("请输入书籍类型和类型编号。");
                return;
            }
            // 获取类型名称和ID
            string typeName = txtType.Text.Trim();
            if (string.IsNullOrEmpty(typeName))
            {
                MessageBox.Show("书籍类型不能为空。");
                return;
            }
            int typeId;
            if (!int.TryParse(txtId.Text.Trim(), out typeId))
            {
                MessageBox.Show("无效的书籍类型ID，请检查输入。");
                return;
            }
            // 检查类型是否已存在
            if (BookManage.IsTypeExist(typeName) && BookManage.GetBookType(typeName) != typeId)
            {
                MessageBox.Show("该书籍类型已存在，请输入其他类型名称。");
                return;
            }
            // 调用业务逻辑层方法更新书籍类型

            if (BookManage.UpdateBookType(typeId, typeName))
            {
                MessageBox.Show("书籍类型更新成功。");
                // 刷新数据源
                gcType.DataSource = BookManage.GetBookType();
                gcType.RefreshDataSource();
                ubtnClear_Click(sender, e);
            }
            else
            {
                MessageBox.Show("书籍类型更新失败，请重试。");
            }
        }
    }
}
