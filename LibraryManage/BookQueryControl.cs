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
    public partial class BookQueryControl : UserControl
    {
        public BookQueryControl()
        {
            InitializeComponent();
            // 初始化时绑定数据
            treeList1.DataSource = BookManage.GetBookTypeOther();
            treeList1.KeyFieldName = "Type_ID";
            treeList1.ParentFieldName = "Parent_ID";
            //gcSearchBook.RefreshDataSource();
            gcSearchBook.RefreshDataSource();
        }

        private void gridControl1_Load(object sender, EventArgs e)
        {
            //设置数据源
            gcSearchBook.DataSource = BookManage.GetBookInfo();
            gcSearchBook.RefreshDataSource();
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
    }

}
