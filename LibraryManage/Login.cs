using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraWaitForm;
using Sunny.UI;
using Library.BLL;
using Library.Models;

namespace LibraryManage
{
    public partial class Login : UIForm
    {
        public Login()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            //验证信息
            if (string.IsNullOrEmpty(txtName.Text.Trim()) || string.IsNullOrEmpty(txtPwd.Text.Trim()))
            {
                MessageBox.Show("用户名或密码不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Focus();
                return;
            }
            //采集信息
            string userAccount = txtName.Text.Trim();
            string password = txtPwd.Text.Trim();
            Admin user = UserManage.GetAdmin(userAccount, password);
            if (user != null)//管理员
            {
                //欢迎管理员
                MessageBox.Show($"欢迎管理员 {user.Name} 登录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RoleManager.NowAdmin = user; //将登录的用户信息存储到RoleManager中
                this.Hide(); //隐藏登录界面
                //打开管理员界面
                MainForm adminForm = new MainForm();
                adminForm.ShowDialog();
                this.Show();
            }
            else //并非管理员，验证是否为借阅者
            {
                int UserAccount = 0;
                try
                {
                    UserAccount = Convert.ToInt32(userAccount); //将用户名转换为整数
                }
                catch {
                    //用户名不是数字，提示错误
                    MessageBox.Show("用户名必须为数字！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtName.Text = string.Empty;
                    txtPwd.Text = string.Empty;
                    txtName.Focus();
                    return;
                }
                Borrower borrower = UserManage.GetBorrower(UserAccount, password);
                if (borrower == null)
                {
                    //用户名或密码错误
                    MessageBox.Show("用户名或密码错误！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //清空密码
                    txtPwd.Text = string.Empty;
                    txtName.Focus();
                    return;
                }
                else
                {
                    //欢迎借阅者
                    MessageBox.Show($"欢迎借阅者 {borrower.Name} 登录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RoleManager.NowBorrower = borrower; //将登录的用户信息存储到RoleManager中
                    this.Hide(); //隐藏登录界面
                    //打开借阅者界面
                    MainForm borrowerForm = new MainForm();
                    borrowerForm.ShowDialog();
                    this.Show();
                }
               
            }

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //打开注册界面
            RegisteForm registerForm = new RegisteForm();
            this.Hide(); //隐藏登录界面
            registerForm.ShowDialog();
            //注册完成后，清空用户名和密码
            txtName.Text = string.Empty;
            txtPwd.Text = string.Empty;
            txtName.Focus();
            this.Show();
        }

        private void uiLabel1_MouseClick(object sender, MouseEventArgs e)
        {
            //打开找回密码界面
            FindForm registerForm = new FindForm();
            this.Hide();
            registerForm.ShowDialog();
            this.Show();
        }
    }
}
