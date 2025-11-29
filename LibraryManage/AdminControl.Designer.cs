namespace LibraryManage
{
    partial class AdminControl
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
            this.cbSex = new System.Windows.Forms.ComboBox();
            this.cbRole = new System.Windows.Forms.ComboBox();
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
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.txtAccount = new System.Windows.Forms.TextBox();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.gcBook = new DevExpress.XtraGrid.GridControl();
            this.gvBook = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcBook)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBook)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.cbSex);
            this.panelControl1.Controls.Add(this.cbRole);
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
            this.panelControl1.Controls.Add(this.uiLabel7);
            this.panelControl1.Controls.Add(this.uiLabel6);
            this.panelControl1.Controls.Add(this.txtAccount);
            this.panelControl1.Controls.Add(this.uiLabel3);
            this.panelControl1.Controls.Add(this.uiLabel1);
            this.panelControl1.Controls.Add(this.txtName);
            this.panelControl1.Controls.Add(this.uiLabel2);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1493, 178);
            this.panelControl1.TabIndex = 0;
            // 
            // cbSex
            // 
            this.cbSex.FormattingEnabled = true;
            this.cbSex.Items.AddRange(new object[] {
            "男",
            "女"});
            this.cbSex.Location = new System.Drawing.Point(428, 37);
            this.cbSex.Name = "cbSex";
            this.cbSex.Size = new System.Drawing.Size(63, 30);
            this.cbSex.TabIndex = 6;
            // 
            // cbRole
            // 
            this.cbRole.FormattingEnabled = true;
            this.cbRole.Items.AddRange(new object[] {
            "系统管理员",
            "图书管理员"});
            this.cbRole.Location = new System.Drawing.Point(1111, 82);
            this.cbRole.Name = "cbRole";
            this.cbRole.Size = new System.Drawing.Size(182, 30);
            this.cbRole.TabIndex = 22;
            // 
            // btnexport
            // 
            this.btnexport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnexport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnexport.FillHoverColor = System.Drawing.Color.Silver;
            this.btnexport.FillPressColor = System.Drawing.Color.Black;
            this.btnexport.FillSelectedColor = System.Drawing.Color.Silver;
            this.btnexport.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnexport.Location = new System.Drawing.Point(456, 93);
            this.btnexport.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnexport.Name = "btnexport";
            this.btnexport.Size = new System.Drawing.Size(100, 35);
            this.btnexport.Symbol = 61563;
            this.btnexport.TabIndex = 21;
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
            this.btnclear.Location = new System.Drawing.Point(350, 93);
            this.btnclear.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnclear.Name = "btnclear";
            this.btnclear.RectColor = System.Drawing.Color.Black;
            this.btnclear.Size = new System.Drawing.Size(100, 35);
            this.btnclear.Symbol = 262189;
            this.btnclear.TabIndex = 20;
            this.btnclear.Text = "清空";
            this.btnclear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnupdate.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnupdate.Location = new System.Drawing.Point(244, 93);
            this.btnupdate.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(100, 35);
            this.btnupdate.Symbol = 61473;
            this.btnupdate.TabIndex = 19;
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
            this.btndelete.Location = new System.Drawing.Point(138, 93);
            this.btndelete.MinimumSize = new System.Drawing.Size(1, 1);
            this.btndelete.Name = "btndelete";
            this.btndelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btndelete.Size = new System.Drawing.Size(100, 35);
            this.btndelete.Symbol = 61453;
            this.btndelete.TabIndex = 18;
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
            this.btnadd.Location = new System.Drawing.Point(32, 93);
            this.btnadd.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(100, 35);
            this.btnadd.TabIndex = 17;
            this.btnadd.Text = "添加";
            this.btnadd.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(1209, 37);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(164, 29);
            this.txtPhone.TabIndex = 16;
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(1082, 40);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(137, 23);
            this.uiLabel5.TabIndex = 9;
            this.uiLabel5.Text = "管理员电话：";
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(914, 37);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.Size = new System.Drawing.Size(162, 29);
            this.txtPwd.TabIndex = 11;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(792, 40);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(137, 23);
            this.uiLabel4.TabIndex = 5;
            this.uiLabel4.Text = "管理员密码：";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(795, 82);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(178, 29);
            this.txtID.TabIndex = 13;
            // 
            // uiLabel7
            // 
            this.uiLabel7.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel7.Location = new System.Drawing.Point(668, 85);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(137, 23);
            this.uiLabel7.TabIndex = 8;
            this.uiLabel7.Text = "管理员编号：";
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel6.Location = new System.Drawing.Point(979, 85);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(137, 23);
            this.uiLabel6.TabIndex = 8;
            this.uiLabel6.Text = "管理员级别：";
            // 
            // txtAccount
            // 
            this.txtAccount.Location = new System.Drawing.Point(623, 37);
            this.txtAccount.Name = "txtAccount";
            this.txtAccount.Size = new System.Drawing.Size(163, 29);
            this.txtAccount.TabIndex = 14;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(497, 40);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(160, 23);
            this.uiLabel3.TabIndex = 7;
            this.uiLabel3.Text = "管理员账号：";
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(303, 40);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(138, 23);
            this.uiLabel1.TabIndex = 6;
            this.uiLabel1.Text = "管理员性别：";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(130, 37);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(171, 29);
            this.txtName.TabIndex = 12;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(5, 40);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(141, 23);
            this.uiLabel2.TabIndex = 10;
            this.uiLabel2.Text = "管理员姓名：";
            // 
            // gcBook
            // 
            this.gcBook.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcBook.Location = new System.Drawing.Point(0, 178);
            this.gcBook.MainView = this.gvBook;
            this.gcBook.Name = "gcBook";
            this.gcBook.Size = new System.Drawing.Size(1493, 622);
            this.gcBook.TabIndex = 2;
            this.gcBook.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBook});
            // 
            // gvBook
            // 
            this.gvBook.GridControl = this.gcBook;
            this.gvBook.Name = "gvBook";
            this.gvBook.OptionsBehavior.Editable = false;
            this.gvBook.OptionsBehavior.ReadOnly = true;
            this.gvBook.OptionsPrint.PrintGroupFooter = false;
            this.gvBook.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvBook_RowClick);
            this.gvBook.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gvBook_CustomColumnDisplayText);
            // 
            // AdminControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gcBook);
            this.Controls.Add(this.panelControl1);
            this.Name = "AdminControl";
            this.Size = new System.Drawing.Size(1493, 800);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcBook)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBook)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.GridControl gcBook;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBook;
        private Sunny.UI.UISymbolButton btnexport;
        private Sunny.UI.UISymbolButton btnclear;
        private Sunny.UI.UISymbolButton btnupdate;
        private Sunny.UI.UISymbolButton btndelete;
        private Sunny.UI.UISymbolButton btnadd;
        private System.Windows.Forms.TextBox txtPhone;
        private Sunny.UI.UILabel uiLabel5;
        private System.Windows.Forms.TextBox txtPwd;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel6;
        private System.Windows.Forms.TextBox txtAccount;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel1;
        private System.Windows.Forms.TextBox txtName;
        private Sunny.UI.UILabel uiLabel2;
        private System.Windows.Forms.ComboBox cbRole;
        private System.Windows.Forms.TextBox txtID;
        private Sunny.UI.UILabel uiLabel7;
        private System.Windows.Forms.ComboBox cbSex;
    }
}
