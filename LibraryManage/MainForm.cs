using DevExpress.XtraBars;
using System.Windows.Forms;
using System.Linq;
using Library.BLL;
using Library.Models;
using DevExpress.Utils;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using TextScrollerControl;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraCharts;
using Sunny.UI;


namespace LibraryManage
{

    public partial class MainForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private bool Over = false; //用于判断是否是退出登录
        public MainForm()
        {
            InitializeComponent();
            // 初始化 DateEdit 控件
            dateEdit1.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            dateEdit1.Properties.DisplayFormat.FormatString = "yyyy-MM-dd";

            // 设置 DateEdit 的值为当前日期（忽略时间）
            dateEdit1.DateTime = System.DateTime.Now.Date;

            // 可选：刷新控件
            dateEdit1.Refresh();

        }



        private void BorrowerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            //如果是登出，则不退出应用程序
            if (Over)
            {
                //如果是登出，则清除当前登录的用户信息
                RoleManager.NowBorrower = new Borrower(); //清除借阅者信息
                RoleManager.NowAdmin = new Admin(); //清除管理员信息
                return;
            }
            //如果是关闭，则退出应用程序
            //离开前说
            MessageBox.Show("感谢您的使用，欢迎下次再来！", "提示", MessageBoxButtons.OK,MessageBoxIcon.Information);
            Application.Exit();
        }

        private void btnsearch_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第1个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage1;
        }
        private void btnborrow_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第3个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage3;
        }

        private void btnGIve_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第4个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage4;
        }
        private void btnBorrowewManage_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第6个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage6;
        }

        private void btnlibraryer_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第7个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage7;
        }

        private void btnAdmin_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第8个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage8;
        }
        private void InitializeChart()
        {
            try
            {
                DataTable data = BookManage.GetBookInfo();

                if (data == null || data.Rows.Count == 0)
                {
                    MessageBox.Show("没有可展示的数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Series series = new Series("图书类型统计", ViewType.Bar);
                series.DataSource = data;
                series.ArgumentDataMember = "书籍类型";
                series.ValueDataMembers[0] = "书籍数量";

                // 设置图表标题和图例
                chartControl1.Titles.Add(new ChartTitle { Text = "图书类型分布统计" });

                // 添加到 ChartControl
                chartControl1.Series.Clear(); // 清除旧数据
                chartControl1.Series.Add(series);

                // 设置图表大小自适应
                chartControl1.Dock = DockStyle.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"图表加载失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MainForm_Load(object sender, System.EventArgs e)
        {

            InitializeChart();

            //检测登录的用户角色级别
            if (RoleManager.NowBorrower.Account != 0)
            {
                //说明是借阅者登录
                ribbonPage3.Visible = false; //隐藏图书管理员相关的功能
                ribbonPage4.Visible = false; //隐藏系统管理员相关的功能
                ribbonPage5.Visible = false;
                ribbonPageGroup11.Visible = false;
                ribbonPageGroup16.Visible = false;
                ulb.Text += $"{RoleManager.NowBorrower.Name}"; //显示借阅者姓名
                //查询借阅者的借阅证号
                DataTable dataTable = UserManage.GetCardB(RoleManager.NowBorrower.Account);
                //表为空时，说明没有借阅证号
                if (dataTable == null || dataTable.Rows[0]["B_card_ID"] == DBNull.Value)
                {
                    RoleManager.NowBorrower.Card = 0; //如果没有借阅证号，则设置为0
                    ribbonPage2.Visible = false;
                }
                else 
                {
                    RoleManager.NowBorrower.Card = Convert.ToInt32(dataTable.Rows[0]["B_card_ID"]);
                }
                //显示借阅者的借阅证号
                if (RoleManager.NowBorrower.Card == 0)
                {
                    ulbCard.Text = "您还没有借阅证"; //提示借阅者没有借阅证
                }
                else
                {
                    ulbCard.Text = $"借阅证号：{RoleManager.NowBorrower.Card}"; //显示借阅证号
                    textScroller1.Visible = false;
                }

            }
            else if (RoleManager.NowAdmin.Role == 0)
            {
                //说明是图书管理员登录
                ribbonPage4.Visible = false; //隐藏系统管理员相关的功能
                textScroller1.Visible = false;
                ribbonPage2.Visible=false;
                ribbonPageGroup16.Visible = false;
                ulb.Text += $"{RoleManager.NowAdmin.Name}"; //显示图书管理员姓名
                ulbCard.Text = "您好!图书管理员";
            }
            else
            {
                textScroller1.Visible = false;
                ribbonPage2.Visible =false;
                ulb.Text += $"{RoleManager.NowAdmin.Name}"; //显示系统管理员姓名
                ulbCard.Text = "您好!系统管理员";
            }
        }
        private void btnBookManage_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第9个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage9;
        }

        private void textScroller1_MouseClick(object sender, MouseEventArgs e)
        {
            //展示第2个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage2;
           
            // 设置 DateEdit 控件的值为当前日期（忽略时间）
            dein.DateTime = DateTime.Now.Date;
            // 设置 DateEdit 控件的值为当前日期（忽略时间）
            deout.DateTime = DateTime.Now.Date.AddYears(1);
              
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            //查询借阅者ID
            int ID = CardManage.QueryBID(RoleManager.NowBorrower.Account);
            //调用借阅证办理方法
            if (CardManage.AddCard(dein.DateTime, deout.DateTime, ID))
            {
                //查询借阅证号
                DataTable dataTable = CardManage.QueryCardID(ID);
                if (dataTable.Rows.Count > 0)
                {
                    //显示借阅证号
                    RoleManager.NowBorrower.Card = Convert.ToInt32(dataTable.Rows[0]["B_card_ID"]);
                    ulbCard.Text = $"您的借阅证号为：{RoleManager.NowBorrower.Card}";
                    MessageBox.Show("借阅证办理成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("借阅证办理失败，请重试！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("借阅证办理失败，请重试！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //调用借阅证借阅证添加方法
            if (CardManage.AddCardInB(RoleManager.NowBorrower.Card, ID) > 0)
            {
                MessageBox.Show("借阅证添加到借阅者信息成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("借阅证添加到借阅者信息失败，请重试！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            textScroller1.Visible = false;
            ribbonPage2.Visible = true;
            //回到主界面
            navFrameBook.SelectedPage = navigationPage1;
        }

        private void btnOver_Click(object sender, EventArgs e)
        {
            Over = true;
            this.Close();
        }

        private void btnRemember_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第11个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage11;
        }

        private void btnDate_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第10个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage10;
        }

        private void gcRemember_Load(object sender, EventArgs e)
        {
            //绑定数据源
            gcRemember.DataSource = BorrowBookManage.QueryBbook();
            // 刷新数据源
            gcRemember.RefreshDataSource();
        }

        private void btnDated_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第5个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage5;
        }

        private void btnStatistic_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第8个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage8;

        }

        private void ubtnExportChart_Click(object sender, EventArgs e)
        {
            // 导出图表为图片
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png",
                    Title = "保存图表为图片",
                    FileName = "BookStatistics.png"
                };
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    chartControl1.ExportToImage(saveFileDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show("图表已成功导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出图表失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rem_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第12个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage12;
        }

        private void gcrem_Load(object sender, EventArgs e)
        {
            //绑定数据源
            gcrem.DataSource = BorrowBookManage.QueryBbookAll();
            // 刷新数据源
            gcrem.RefreshDataSource();
        }

        private void btnout_Click(object sender, EventArgs e)
        {
            //导出借阅记录为Excel文件
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "保存借阅记录为Excel文件",
                    FileName = "BorrowRecords.xlsx"
                };
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    gcrem.ExportToXlsx(saveFileDialog.FileName);
                    MessageBox.Show("借阅记录已成功导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出借阅记录失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTypeManage_ItemClick(object sender, ItemClickEventArgs e)
        {
            //展示第13个navFrameBook界面
            navFrameBook.SelectedPage = navigationPage13;
        }
    }
}