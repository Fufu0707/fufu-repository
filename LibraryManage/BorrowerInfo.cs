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
using Library.Models;
using Sunny.UI;

namespace LibraryManage
{
    public partial class BorrowerInfo: UserControl
    {
        public BorrowerInfo()
        {
            InitializeComponent();
        }

        private void gcBorrowerInfo_Load(object sender, EventArgs e)
        {
            //设置数据源
            gcBorrowerInfo.DataSource = UserManage.GetBorrowerInfo();
            gcBorrowerInfo.RefreshDataSource();
        }

        private void gvBorrowerInfo_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            //如果是性别列，则将数字转换为对应的字符串
            if (e.Column.FieldName == "借阅者性别")
            {
                if (e.Value != null)
                {
                    e.DisplayText = e.Value.ToString() == "1" ? "男" : "女";
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //添加借阅者信息
            if (string.IsNullOrWhiteSpace(txtAccount.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(cbSex.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtPwd.Text))
            {
                UIMessageBox.ShowError("请填写完整的借阅者信息！");
                return;
            }
            //验证数据合理性
            if (!txtAccount.Text.Trim().All(char.IsDigit))
            {
                UIMessageBox.ShowError("账号必须为数字！");
                txtAccount.Focus();
                return;
            }
            if (!txtPhone.Text.Trim().All(char.IsDigit))
            {
                UIMessageBox.ShowError("电话号码必须为数字！");
                txtPhone.Focus();
                return;
            }
            //验证账号是否已存在
            if (UserManage.QueryBorrower(Convert.ToInt32(txtAccount.Text)))
            {
                UIMessageBox.ShowError("该借阅者账号已存在，请重新输入！");
                return;
            }
            //创建Borrower对象
            Borrower borrower = new Borrower();
            borrower.Name = txtName.Text;
            borrower.Account = Convert.ToInt32(txtAccount.Text);
            borrower.Phone = txtPhone.Text;
            borrower.Sex = cbSex.Text == "男" ? 1 : 0; //将性别转换为数字
            borrower.Password = txtPwd.Text;
            //添加借阅者信息
            if (UserManage.AddBorrower(borrower))
            {
                UIMessageBox.ShowError("添加借阅者信息失败，请重试！");
            }
            else
            {
                UIMessageBox.ShowSuccess("添加借阅者信息成功！");
                //刷新数据源
                gcBorrowerInfo.DataSource = UserManage.GetBorrowerInfo();
                gcBorrowerInfo.RefreshDataSource();
                //清空文本框
                btnclear_Click(sender, e);
            }
        }

        private void gvBorrowerInfo_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            //将选中行的数据填充到文本框中
            if (gvBorrowerInfo.RowCount > 0)
            {
                txtAccount.Text = gvBorrowerInfo.GetFocusedRowCellValue("借阅者账号").ToString();
                txtName.Text = gvBorrowerInfo.GetFocusedRowCellValue("借阅者姓名").ToString();
                cbSex.Text = gvBorrowerInfo.GetFocusedRowCellValue("借阅者性别").ToString() == "1" ? "男" : "女";
                txtPhone.Text = gvBorrowerInfo.GetFocusedRowCellValue("电话号码").ToString();
                txtPwd.Text = gvBorrowerInfo.GetFocusedRowCellValue("密码").ToString();
                txtID.Text = gvBorrowerInfo.GetFocusedRowCellValue("借阅者编号").ToString(); //获取选中行的ID
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            //删除借阅者信息
            if (string.IsNullOrWhiteSpace(txtAccount.Text))
            {
                UIMessageBox.ShowError("请先选择要删除的借阅者信息！");
                return;
            }
            //确认删除
            DialogResult result = MessageBox.Show("确定要删除该借阅者信息吗？", "删除确认", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                int account = Convert.ToInt32(txtAccount.Text);
                if (UserManage.DeleteBorrower(account))
                {
                    UIMessageBox.ShowSuccess("删除借阅者信息成功！");
                    //刷新数据源
                    gcBorrowerInfo.DataSource = UserManage.GetBorrowerInfo();
                    gcBorrowerInfo.RefreshDataSource();
                    //清空文本框
                    btnclear_Click(sender, e);
                }
                else
                {
                    UIMessageBox.ShowError("删除借阅者信息失败，请重试！");
                }
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            //检查是否选中行
            if (gvBorrowerInfo.RowCount == 0 || string.IsNullOrWhiteSpace(txtID.Text))
            {
                UIMessageBox.ShowError("请先选择要更新的借阅者信息！");
                return;
            }
            //更新借阅者信息
            if (string.IsNullOrWhiteSpace(txtAccount.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(cbSex.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtPwd.Text))
            {
                UIMessageBox.ShowError("请填写完整的借阅者信息！");
                return;
            }
            //验证数据合理性
            if (!txtAccount.Text.Trim().All(char.IsDigit))
            {
                UIMessageBox.ShowError("账号必须为数字！");
                txtAccount.Focus();
                return;
            }
            if (!txtPhone.Text.Trim().All(char.IsDigit))
            {
                UIMessageBox.ShowError("电话号码必须为数字！");
                txtPhone.Focus();
                return;
            }
            //创建Borrower对象
            Borrower borrower = new Borrower();
            borrower.Name = txtName.Text;
            borrower.Account = Convert.ToInt32(txtAccount.Text);
            borrower.Phone = txtPhone.Text;
            borrower.Sex = cbSex.Text == "男" ? 1 : 0; //将性别转换为数字
            borrower.Password = txtPwd.Text;
            borrower.ID = Convert.ToInt32(txtID.Text); //获取选中行的ID
            //更新借阅者信息
            if (UserManage.UpdateBorrower(borrower))
            {
                UIMessageBox.ShowSuccess("更新借阅者信息成功！");
                //刷新数据源
                gcBorrowerInfo.DataSource = UserManage.GetBorrowerInfo();
                gcBorrowerInfo.RefreshDataSource();
                //清空文本框
                btnclear_Click(sender,e);
            }
            else
            {
                UIMessageBox.ShowError("更新借阅者信息失败，请重试！");
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            //清空文本框
            txtAccount.Text = string.Empty;
            txtName.Text = string.Empty;
            cbSex.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtPwd.Text = string.Empty;
            txtID.Text = string.Empty; //清空ID文本框
        }

        private void btnexport_Click(object sender, EventArgs e)
        {
            //导出借阅者信息到Excel文件
            if (gvBorrowerInfo.RowCount == 0)
            {
                UIMessageBox.ShowError("没有借阅者信息可导出！");
                return;
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel文件|*.xlsx",
                Title = "保存借阅者信息"
            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    //导出数据到Excel文件
                    gvBorrowerInfo.ExportToXlsx(saveFileDialog.FileName);
                    UIMessageBox.ShowSuccess("借阅者信息导出成功！");
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError($"导出借阅者信息失败：{ex.Message}");
                }
            }
        }
    }
}
