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
    public partial class DatedRead: UserControl
    {
        public DatedRead()
        {
            InitializeComponent();
            
        }

        private void DatedRead_Load(object sender, EventArgs e)
        {
            //设置数据源
            gcDated.DataSource = DatedManage.CalculateOverdue();
            if (RoleManager.NowBorrower.Name == null)
            {
                //如果是管理员登录，则查询所有逾期记录
                if (gcDated.DataSource == null || ((DataTable)gcDated.DataSource).Rows.Count == 0)
                {
                    MessageBox.Show("当前没有逾期记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    gcDated.Visible = false;
                    pc2.Visible = false;
                    return;
                }
                Line.Visible = false;
                gcDated.RefreshDataSource();
            }
            else
            {
                pc2.Visible = false;
                //如果gvDated没有逾期记录，则显示提示信息
                if (gcDated.DataSource == null || ((DataTable)gcDated.DataSource).Rows.Count == 0)
                {
                    MessageBox.Show("当前没有逾期记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    gcDated.Visible = false;
                    Line.Text = "您的信用良好，请继续保持";
                    return;
                }
                Line.Text = "请移步图书馆行政区处理逾期记录";
                gcDated.RefreshDataSource();
            }
        }

        private void btnexport_Click(object sender, EventArgs e)
        {
            //导出逾期记录到Excel文件
            if (gcDated.DataSource == null || ((DataTable)gcDated.DataSource).Rows.Count == 0)
            {
                MessageBox.Show("没有可导出的逾期记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel文件|*.xlsx",
                Title = "保存逾期记录"
            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    //导出数据到Excel文件
                    gvDated.ExportToXlsx(saveFileDialog.FileName);
                    UIMessageBox.ShowSuccess("逾期记录信息导出成功！");
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError($"导出逾期记录信息失败：{ex.Message}");
                }
            }
        }
    }
}
