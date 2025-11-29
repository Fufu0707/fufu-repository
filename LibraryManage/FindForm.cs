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
using Library.BLL;
using Library.Models;
using Sunny.UI;

namespace LibraryManage
{
	public partial class FindForm: DevExpress.XtraEditors.XtraForm
	{
        public FindForm()
		{
            InitializeComponent();
		}

        private void btnReset_Click(object sender, EventArgs e)//重置密码
        {
           
            //验证输入是否为空
            this.UbtnReset.Enabled = false;//这是为了防止重复点击按钮导致多次提交
            if (string.IsNullOrEmpty(txtAccount.Text.Trim()) || string.IsNullOrEmpty(txtPhone.Text.Trim()))
            {
                MessageBox.Show("账号或电话不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.UbtnReset.Enabled = true;
                return;
            }
            //验证账号是否为数字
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
            //验证两次输入的密码是否一致
            this.UbtnReset.Enabled = false;
            if (txtPwd.Text.Trim() != txtPwdAgain.Text.Trim())
            {
                MessageBox.Show("两次输入的密码不一致，请重新输入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.UbtnReset.Enabled = true;
                return;
            }
            //获取数据
            int userAccount = Convert.ToInt32(txtAccount.Text.Trim());
            string phone = txtPhone.Text.Trim();
            //调用BLL层的用户验证方法
            if (!UserManage.GetFindPwd(userAccount, phone))
            {
                //说明不存在该用户，提示
                MessageBox.Show("该用户不存在，请检查账号或电话是否正确！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.UbtnReset.Enabled = true;
                return;
            }
            //提示是否确认重置密码
            DialogResult result = MessageBox.Show("确认重置密码吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //调用BLL层的重置密码方法
                if (UserManage.ResetPwd(userAccount, txtPwd.Text))
                {
                    MessageBox.Show("密码重置成功，请重新登录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("密码重置失败，请稍后再试！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void wizardControl1_NextClick(object sender, DevExpress.XtraWizard.WizardCommandButtonClickEventArgs e)
        {
            //检测是否点击重置密码按钮，否则next不可用
            if (this.UbtnReset.Enabled)
            {
                e.Handled = true; // 阻止导航
                UIMessageBox.ShowError("请先重置密码！");
                return;
            }

        }
    }
}