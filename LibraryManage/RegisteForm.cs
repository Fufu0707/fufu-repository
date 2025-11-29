using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Library.Models;
using Library.BLL;
using Sunny.UI;

namespace LibraryManage
{
	public partial class RegisteForm: DevExpress.XtraEditors.XtraForm
	{
        public RegisteForm()
		{
            InitializeComponent();
		}

        private void wizardControl1_NextClick(object sender, DevExpress.XtraWizard.WizardCommandButtonClickEventArgs e)
        {
            //验证数据合理性
            if (!txtAccount.Text.Trim().All(char.IsDigit))
            {
                e.Handled = true; // 阻止导航
                UIMessageBox.ShowError("账号必须为数字！");
                txtAccount.Focus();
                return;
            }
            if (!txtPhone.Text.Trim().All(char.IsDigit))
            {
                e.Handled = true; // 阻止导航
                UIMessageBox.ShowError("电话号码必须为数字！");
                txtPhone.Focus();
                return;
            }
            bool isValid = true;
            string errorMessage = string.Empty;
            Control focusControl = null;
            // 验证账号
            if (string.IsNullOrEmpty(txtAccount.Text.Trim()))
            {
                isValid = false;
                errorMessage = "请输入账号！";
                focusControl = txtAccount;
            }
            // 验证密码
            else if (string.IsNullOrEmpty(txtPwd.Text.Trim()))
            {
                isValid = false;
                errorMessage = "请输入密码！";
                focusControl = txtPwd;
            }
            // 验证确认密码
            else if (string.IsNullOrEmpty(txtPwdAgain.Text.Trim()))
            {
                isValid = false;
                errorMessage = "请再次输入密码！";
                focusControl = txtPwdAgain;
            }
            // 验证姓名
            else if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                isValid = false;
                errorMessage = "请输入姓名！";
                focusControl = txtName;
            }
            // 验证手机号
            else if (string.IsNullOrEmpty(txtPhone.Text.Trim()))
            {
                isValid = false;
                errorMessage = "请输入手机号！";
                focusControl = txtPhone;
            }
            // 验证性别
            else if (RbtnBoy.Checked == RbtnGirl.Checked)
            {
                isValid = false;
                errorMessage = "请选择性别！";
            }
            // 验证密码一致性
            else if (txtPwd.Text.Trim() != txtPwdAgain.Text.Trim())
            {
                isValid = false;
                errorMessage = "两次输入的密码不一致，请重新输入！";
                txtPwd.Text = string.Empty;
                txtPwdAgain.Text = string.Empty;
                focusControl = txtPwd;
            }

            if (!isValid)
            {
                MessageBox.Show(errorMessage, "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (focusControl != null) focusControl.Focus();
                e.Handled = true; // 阻止导航
                return;
            }

            // 所有验证通过，收集数据
            int userAccount = Convert.ToInt32(txtAccount.Text.Trim());
            string pwd = txtPwd.Text.Trim();
            string Otherpwd = txtPwdAgain.Text.Trim();
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            int sex = 0;//0为女，1为男
            if (RbtnBoy.Checked)
            {
                sex = 1;
            }
            Borrower borrower = new Borrower(name, userAccount, pwd, phone, sex);
            // 检查账号是否已存在
            if (UserManage.QueryBorrower(borrower.Account))
            {
                e.Handled = true;
                MessageBox.Show("该账号已存在，请更换账号！", "注册失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccount.Text = string.Empty;
                txtPwd.Text = string.Empty;
                txtPwdAgain.Text = string.Empty;
                txtAccount.Focus();
                return;
            }
            // 添加借阅者信息
            if (UserManage.AddBorrower(borrower))
            {
                MessageBox.Show("注册成功！", "注册成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                e.Handled = true;
                MessageBox.Show("注册失败，请稍后再试！", "注册失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAccount.Text = string.Empty;
                txtPwd.Text = string.Empty;
                txtPwdAgain.Text = string.Empty;
                txtAccount.Focus();
                return;
            }
        }
    }
}