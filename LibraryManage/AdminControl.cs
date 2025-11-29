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
    public partial class AdminControl : UserControl
    {
        public AdminControl()
        {
            InitializeComponent();
            //设置数据源
            gcBook.DataSource = UserManage.GetAdminInfo();
            gcBook.RefreshDataSource();
        }

        private void gvBook_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            //如果是性别列，则将数字转换为对应的字符串
            if (e.Column.FieldName == "管理员性别")
            {
                if (e.Value != null)
                {
                    e.DisplayText = e.Value.ToString() == "1" ? "男" : "女";
                }
            }
            //如果是级别列，则将数字转换为对应的字符串
            if (e.Column.FieldName == "管理员级别")
            {
                if (e.Value != null)
                {
                    e.DisplayText = e.Value.ToString() == "0" ? "图书管理员" : "系统管理员";
                }
            }
        }

        private void gvBook_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            //将选中行的数据填充到文本框中
            if (gvBook.RowCount > 0)
            {
                txtAccount.Text = gvBook.GetFocusedRowCellValue("管理员账号").ToString();
                txtName.Text = gvBook.GetFocusedRowCellValue("管理员姓名").ToString();
                cbSex.Text = gvBook.GetFocusedRowCellValue("管理员性别").ToString() == "1" ? "男" : "女";
                txtPhone.Text = gvBook.GetFocusedRowCellValue("管理员电话").ToString();
                txtPwd.Text = gvBook.GetFocusedRowCellValue("管理员密码").ToString();
                cbRole.Text = gvBook.GetFocusedRowCellValue("管理员级别").ToString() == "1" ? "系统管理员" : "图书管理员";
                txtID.Text = gvBook.GetFocusedRowCellValue("管理员编号").ToString(); //获取管理员ID
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //添加管理员信息
            if (string.IsNullOrWhiteSpace(txtAccount.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(cbSex.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtPwd.Text) || string.IsNullOrWhiteSpace(cbRole.Text))
            {
                MessageBox.Show("请填写完整的管理员信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //检查账号是否包含字母
            if (!int.TryParse(txtAccount.Text, out _))
            {

            }
            else
            {
                MessageBox.Show("管理员账号必须包含字母，请重新输入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //验证数据合理性

            if (!txtPhone.Text.Trim().All(char.IsDigit))
            {
                UIMessageBox.ShowError("电话号码必须为数字！");
                txtPhone.Focus();
                return;
            }
            //验证账号是否已存在
            if (UserManage.QueryAdmin(txtAccount.Text))
            {
                MessageBox.Show("该管理员账号已存在，请重新输入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //创建Admin对象
            Admin admin = new Admin();
            admin.Name = txtName.Text;
            admin.Account = txtAccount.Text;
            admin.Phone = txtPhone.Text;
            admin.Sex = cbSex.Text == "男" ? 1 : 0; //将性别转换为数字
            admin.Role = cbRole.Text == "系统管理员" ? 1 : 0; //将级别转换为数字
            admin.Password = txtPwd.Text;
            //添加管理员信息
            if (!UserManage.AddAdmin(admin))
            {
                MessageBox.Show("添加管理员信息失败，请重试！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("添加管理员信息成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //刷新数据源
                gcBook.DataSource = UserManage.GetAdminInfo();
                gcBook.RefreshDataSource();
                //清空文本框
                btnclear_Click(sender, e);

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
            cbRole.Text = string.Empty; //清空ID文本框
            txtID.Text = string.Empty;
        }

        private void btnexport_Click(object sender, EventArgs e)
        {
            //导出管理员信息
            if (gvBook.RowCount == 0)
            {
                MessageBox.Show("没有可导出的管理员信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel文件|*.xlsx",
                Title = "保存管理员信息"
            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    //导出数据到Excel文件
                    gvBook.ExportToXlsx(saveFileDialog.FileName);
                    UIMessageBox.ShowSuccess("管理员信息导出成功！");
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError($"导出管理员信息失败：{ex.Message}");
                }
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            //检查是否选中行
            if (gvBook.FocusedRowHandle < 0)
            {
                MessageBox.Show("请先选择要删除的管理员记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //获取选中行的管理员账号
            int id = Convert.ToInt32(gvBook.GetFocusedRowCellValue("管理员编号"));
            if (id == 0)
            {
                MessageBox.Show("请选择要删除的管理员记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //确认删除操作
            DialogResult result = MessageBox.Show($"确定要删除管理员编号为 {id} 的记录吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //调用业务逻辑层方法删除管理员信息
                if (UserManage.DeleteAdmin(id))
                {
                    MessageBox.Show("管理员信息删除成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //刷新数据源
                    gcBook.DataSource = UserManage.GetAdminInfo();
                    gcBook.RefreshDataSource();
                    btnclear_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("管理员信息删除失败，请重试！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            //修改管理员信息
            if (string.IsNullOrWhiteSpace(txtAccount.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(cbSex.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtPwd.Text) || string.IsNullOrWhiteSpace(cbRole.Text))
            {
                MessageBox.Show("请填写完整的管理员信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //检查账号是否包含字母
            if (!int.TryParse(txtAccount.Text, out _))
            {
            }
            else
            {
                MessageBox.Show("管理员账号必须包含字母，请重新输入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //验证数据合理性
            if (!txtPhone.Text.Trim().All(char.IsDigit))
            {
                UIMessageBox.ShowError("电话号码必须为数字！");
                txtPhone.Focus();
                return;
            }
            //验证账号是否已存在
            if (UserManage.QueryAdmin(txtAccount.Text) && txtAccount.Text != gvBook.GetFocusedRowCellValue("管理员账号").ToString())
            {
                MessageBox.Show("该管理员账号已存在，请重新输入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //创建Admin对象
            Admin admin = new Admin();
            admin.Name = txtName.Text;
            admin.Account = txtAccount.Text;
            admin.Phone = txtPhone.Text;
            admin.Sex = cbSex.Text == "男" ? 1 : 0; //将性别转换为数字
            admin.Role = cbRole.Text == "系统管理员" ? 1 : 0; //将级别转换为数字
            admin.Password = txtPwd.Text;
            //获取选中行的管理员ID
            int id = Convert.ToInt32(gvBook.GetFocusedRowCellValue("管理员编号"));
            if (id == 0)
            {
                MessageBox.Show("请选择要修改的管理员记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //修改管理员信息
            if (!UserManage.UpdateAdmin(admin, id))
            {
                MessageBox.Show("修改管理员信息失败，请重试！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("修改管理员信息成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //刷新数据源
                gcBook.DataSource = UserManage.GetAdminInfo();
                gcBook.RefreshDataSource();
                //清空文本框
                btnclear_Click(sender, e);
            }
        }
    }
}
