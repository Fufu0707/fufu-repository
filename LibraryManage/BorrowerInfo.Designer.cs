namespace LibraryManage
{
    partial class BorrowerInfo
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnexport = new Sunny.UI.UISymbolButton();
            this.btnclear = new Sunny.UI.UISymbolButton();
            this.btnupdate = new Sunny.UI.UISymbolButton();
            this.btndelete = new Sunny.UI.UISymbolButton();
            this.btnadd = new Sunny.UI.UISymbolButton();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.txtID = new System.Windows.Forms.TextBox();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.txtAccount = new System.Windows.Forms.TextBox();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.gcBorrowerInfo = new DevExpress.XtraGrid.GridControl();
            this.gvBorrowerInfo = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.cbSex = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcBorrowerInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBorrowerInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.cbSex);
            this.panelControl1.Controls.Add(this.btnexport);
            this.panelControl1.Controls.Add(this.btnclear);
            this.panelControl1.Controls.Add(this.btnupdate);
            this.panelControl1.Controls.Add(this.btndelete);
            this.panelControl1.Controls.Add(this.btnadd);
            this.panelControl1.Controls.Add(this.txtPhone);
            this.panelControl1.Controls.Add(this.uiLabel5);
            this.panelControl1.Controls.Add(this.txtPwd);
            this.panelControl1.Controls.Add(this.uiLabel4);
            this.panelControl1.Controls.Add(this.txtID);
            this.panelControl1.Controls.Add(this.uiLabel6);
            this.panelControl1.Controls.Add(this.txtAccount);
            this.panelControl1.Controls.Add(this.uiLabel3);
            this.panelControl1.Controls.Add(this.uiLabel1);
            this.panelControl1.Controls.Add(this.txtName);
            this.panelControl1.Controls.Add(this.uiLabel2);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1478, 130);
            this.panelControl1.TabIndex = 0;
            // 
            // btnexport
            // 
            this.btnexport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnexport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnexport.FillHoverColor = System.Drawing.Color.Silver;
            this.btnexport.FillPressColor = System.Drawing.Color.Black;
            this.btnexport.FillSelectedColor = System.Drawing.Color.Silver;
            this.btnexport.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnexport.Location = new System.Drawing.Point(438, 76);
            this.btnexport.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnexport.Name = "btnexport";
            this.btnexport.Size = new System.Drawing.Size(100, 35);
            this.btnexport.Symbol = 61563;
            this.btnexport.TabIndex = 4;
            this.btnexport.Text = "导出";
            this.btnexport.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnexport.Click += new System.EventHandler(this.btnexport_Click);
            // 
            // btnclear
            // 
            this.btnclear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclear.FillColor = System.Drawing.Color.Silver;
            this.btnclear.FillHoverColor = System.Drawing.Color.Gray;
            this.btnclear.FillPressColor = System.Drawing.Color.White;
            this.btnclear.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnclear.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnclear.ForeColor = System.Drawing.Color.Brown;
            this.btnclear.Location = new System.Drawing.Point(332, 76);
            this.btnclear.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnclear.Name = "btnclear";
            this.btnclear.RectColor = System.Drawing.Color.Black;
            this.btnclear.Size = new System.Drawing.Size(100, 35);
            this.btnclear.Symbol = 262189;
            this.btnclear.TabIndex = 4;
            this.btnclear.Text = "清空";
            this.btnclear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnupdate.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnupdate.Location = new System.Drawing.Point(226, 76);
            this.btnupdate.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(100, 35);
            this.btnupdate.Symbol = 61473;
            this.btnupdate.TabIndex = 4;
            this.btnupdate.Text = "修改";
            this.btnupdate.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndelete.FillColor = System.Drawing.Color.Tomato;
            this.btndelete.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btndelete.FillPressColor = System.Drawing.Color.Red;
            this.btndelete.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btndelete.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btndelete.Location = new System.Drawing.Point(120, 76);
            this.btndelete.MinimumSize = new System.Drawing.Size(1, 1);
            this.btndelete.Name = "btndelete";
            this.btndelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btndelete.Size = new System.Drawing.Size(100, 35);
            this.btndelete.Symbol = 61453;
            this.btndelete.TabIndex = 4;
            this.btndelete.Text = "删除";
            this.btndelete.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnadd
            // 
            this.btnadd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnadd.FillColor = System.Drawing.Color.MediumAquamarine;
            this.btnadd.FillHoverColor = System.Drawing.Color.Turquoise;
            this.btnadd.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnadd.FillSelectedColor = System.Drawing.Color.PaleTurquoise;
            this.btnadd.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnadd.Location = new System.Drawing.Point(14, 76);
            this.btnadd.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(100, 35);
            this.btnadd.TabIndex = 4;
            this.btnadd.Text = "添加";
            this.btnadd.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(1198, 20);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(182, 29);
            this.txtPhone.TabIndex = 3;
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(1092, 23);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(122, 23);
            this.uiLabel5.TabIndex = 2;
            this.uiLabel5.Text = "读者电话：";
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(908, 20);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.Size = new System.Drawing.Size(162, 29);
            this.txtPwd.TabIndex = 3;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(802, 23);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(122, 23);
            this.uiLabel4.TabIndex = 2;
            this.uiLabel4.Text = "读者密码：";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(1198, 76);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(178, 29);
            this.txtID.TabIndex = 3;
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel6.Location = new System.Drawing.Point(1092, 79);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(122, 23);
            this.uiLabel6.TabIndex = 2;
            this.uiLabel6.Text = "读者编号：";
            // 
            // txtAccount
            // 
            this.txtAccount.Location = new System.Drawing.Point(613, 20);
            this.txtAccount.Name = "txtAccount";
            this.txtAccount.Size = new System.Drawing.Size(178, 29);
            this.txtAccount.TabIndex = 3;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(507, 23);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(122, 23);
            this.uiLabel3.TabIndex = 2;
            this.uiLabel3.Text = "读者账号：";
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(313, 23);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(122, 23);
            this.uiLabel1.TabIndex = 2;
            this.uiLabel1.Text = "读者性别：";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(112, 20);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(195, 29);
            this.txtName.TabIndex = 3;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(6, 23);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(122, 23);
            this.uiLabel2.TabIndex = 2;
            this.uiLabel2.Text = "读者姓名：";
            // 
            // gcBorrowerInfo
            // 
            this.gcBorrowerInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcBorrowerInfo.Location = new System.Drawing.Point(0, 130);
            this.gcBorrowerInfo.MainView = this.gvBorrowerInfo;
            this.gcBorrowerInfo.Name = "gcBorrowerInfo";
            this.gcBorrowerInfo.Size = new System.Drawing.Size(1478, 695);
            this.gcBorrowerInfo.TabIndex = 1;
            this.gcBorrowerInfo.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBorrowerInfo});
            this.gcBorrowerInfo.Load += new System.EventHandler(this.gcBorrowerInfo_Load);
            // 
            // gvBorrowerInfo
            // 
            this.gvBorrowerInfo.GridControl = this.gcBorrowerInfo;
            this.gvBorrowerInfo.Name = "gvBorrowerInfo";
            this.gvBorrowerInfo.OptionsBehavior.Editable = false;
            this.gvBorrowerInfo.OptionsBehavior.ReadOnly = true;
            this.gvBorrowerInfo.OptionsPrint.PrintGroupFooter = false;
            this.gvBorrowerInfo.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvBorrowerInfo_RowClick);
            this.gvBorrowerInfo.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gvBorrowerInfo_CustomColumnDisplayText);
            // 
            // cbSex
            // 
            this.cbSex.FormattingEnabled = true;
            this.cbSex.Items.AddRange(new object[] {
            "男",
            "女"});
            this.cbSex.Location = new System.Drawing.Point(426, 20);
            this.cbSex.Name = "cbSex";
            this.cbSex.Size = new System.Drawing.Size(75, 30);
            this.cbSex.TabIndex = 5;
            // 
            // BorrowerInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gcBorrowerInfo);
            this.Controls.Add(this.panelControl1);
            this.Name = "BorrowerInfo";
            this.Size = new System.Drawing.Size(1478, 825);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcBorrowerInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBorrowerInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.GridControl gcBorrowerInfo;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBorrowerInfo;
        private System.Windows.Forms.TextBox txtName;
        private Sunny.UI.UILabel uiLabel2;
        private System.Windows.Forms.TextBox txtPwd;
        private Sunny.UI.UILabel uiLabel4;
        private System.Windows.Forms.TextBox txtAccount;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel1;
        private System.Windows.Forms.TextBox txtPhone;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UISymbolButton btnexport;
        private Sunny.UI.UISymbolButton btnclear;
        private Sunny.UI.UISymbolButton btnupdate;
        private Sunny.UI.UISymbolButton btndelete;
        private Sunny.UI.UISymbolButton btnadd;
        private System.Windows.Forms.TextBox txtID;
        private Sunny.UI.UILabel uiLabel6;
        private System.Windows.Forms.ComboBox cbSex;
    }
}
