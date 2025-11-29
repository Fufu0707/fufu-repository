namespace LibraryManage
{
    partial class BackBook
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
            this.gcBackOrAgain = new DevExpress.XtraGrid.GridControl();
            this.gvBackOrAgain = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnupdate = new Sunny.UI.UISymbolButton();
            this.btndelete = new Sunny.UI.UISymbolButton();
            this.ubtnclear = new Sunny.UI.UISymbolButton();
            this.deAgain = new DevExpress.XtraEditors.DateEdit();
            this.uiLabel10 = new Sunny.UI.UILabel();
            this.uiLabel9 = new Sunny.UI.UILabel();
            this.BackDate = new DevExpress.XtraEditors.DateEdit();
            this.date = new DevExpress.XtraEditors.DateEdit();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.uiLabel14 = new Sunny.UI.UILabel();
            this.txtAgainNum = new System.Windows.Forms.TextBox();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.txtCardID = new System.Windows.Forms.TextBox();
            this.txtInNumber = new System.Windows.Forms.TextBox();
            this.txtBookName = new System.Windows.Forms.TextBox();
            this.txtBBID = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel11 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel8 = new Sunny.UI.UILabel();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            ((System.ComponentModel.ISupportInitialize)(this.gcBackOrAgain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBackOrAgain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.deAgain.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deAgain.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties.CalendarTimeProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // gcBackOrAgain
            // 
            this.gcBackOrAgain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcBackOrAgain.Location = new System.Drawing.Point(0, 305);
            this.gcBackOrAgain.MainView = this.gvBackOrAgain;
            this.gcBackOrAgain.Name = "gcBackOrAgain";
            this.gcBackOrAgain.Size = new System.Drawing.Size(1246, 391);
            this.gcBackOrAgain.TabIndex = 0;
            this.gcBackOrAgain.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBackOrAgain});
            this.gcBackOrAgain.Load += new System.EventHandler(this.gcBackOrAgain_Load);
            // 
            // gvBackOrAgain
            // 
            this.gvBackOrAgain.GridControl = this.gcBackOrAgain;
            this.gvBackOrAgain.Name = "gvBackOrAgain";
            this.gvBackOrAgain.OptionsBehavior.Editable = false;
            this.gvBackOrAgain.OptionsBehavior.ReadOnly = true;
            this.gvBackOrAgain.OptionsPrint.PrintGroupFooter = false;
            this.gvBackOrAgain.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvBackOrAgain_RowClick);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.Controls.Add(this.btnupdate);
            this.panelControl1.Controls.Add(this.btndelete);
            this.panelControl1.Controls.Add(this.ubtnclear);
            this.panelControl1.Controls.Add(this.deAgain);
            this.panelControl1.Controls.Add(this.uiLabel10);
            this.panelControl1.Controls.Add(this.uiLabel9);
            this.panelControl1.Controls.Add(this.BackDate);
            this.panelControl1.Controls.Add(this.date);
            this.panelControl1.Controls.Add(this.txtPrice);
            this.panelControl1.Controls.Add(this.uiLabel14);
            this.panelControl1.Controls.Add(this.txtAgainNum);
            this.panelControl1.Controls.Add(this.txtNumber);
            this.panelControl1.Controls.Add(this.txtCardID);
            this.panelControl1.Controls.Add(this.txtInNumber);
            this.panelControl1.Controls.Add(this.txtBookName);
            this.panelControl1.Controls.Add(this.txtBBID);
            this.panelControl1.Controls.Add(this.txtName);
            this.panelControl1.Controls.Add(this.txtID);
            this.panelControl1.Controls.Add(this.uiLabel4);
            this.panelControl1.Controls.Add(this.uiLabel11);
            this.panelControl1.Controls.Add(this.uiLabel3);
            this.panelControl1.Controls.Add(this.uiLabel2);
            this.panelControl1.Controls.Add(this.uiLabel8);
            this.panelControl1.Controls.Add(this.uiLabel7);
            this.panelControl1.Controls.Add(this.uiLabel6);
            this.panelControl1.Controls.Add(this.uiLabel5);
            this.panelControl1.Controls.Add(this.uiLabel1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1246, 305);
            this.panelControl1.TabIndex = 2;
            // 
            // btnupdate
            // 
            this.btnupdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnupdate.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnupdate.Location = new System.Drawing.Point(274, 225);
            this.btnupdate.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(100, 35);
            this.btnupdate.Symbol = 61473;
            this.btnupdate.TabIndex = 30;
            this.btnupdate.Text = "续借";
            this.btnupdate.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnupdate.Click += new System.EventHandler(this.btnAgain_Click);
            // 
            // btndelete
            // 
            this.btndelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndelete.FillColor = System.Drawing.Color.Tomato;
            this.btndelete.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btndelete.FillPressColor = System.Drawing.Color.Red;
            this.btndelete.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btndelete.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btndelete.ForeColor = System.Drawing.Color.Gray;
            this.btndelete.Location = new System.Drawing.Point(646, 137);
            this.btndelete.MinimumSize = new System.Drawing.Size(1, 1);
            this.btndelete.Name = "btndelete";
            this.btndelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btndelete.Size = new System.Drawing.Size(100, 35);
            this.btndelete.Symbol = 61528;
            this.btndelete.TabIndex = 29;
            this.btndelete.Text = "归还";
            this.btndelete.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btndelete.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // ubtnclear
            // 
            this.ubtnclear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnclear.FillColor = System.Drawing.Color.Silver;
            this.ubtnclear.FillHoverColor = System.Drawing.Color.Gray;
            this.ubtnclear.FillPressColor = System.Drawing.Color.White;
            this.ubtnclear.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ubtnclear.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnclear.ForeColor = System.Drawing.Color.Brown;
            this.ubtnclear.Location = new System.Drawing.Point(411, 137);
            this.ubtnclear.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnclear.Name = "ubtnclear";
            this.ubtnclear.RectColor = System.Drawing.Color.Black;
            this.ubtnclear.Size = new System.Drawing.Size(100, 35);
            this.ubtnclear.Symbol = 262189;
            this.ubtnclear.TabIndex = 21;
            this.ubtnclear.Text = "清空";
            this.ubtnclear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnclear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // deAgain
            // 
            this.deAgain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.deAgain.EditValue = null;
            this.deAgain.Location = new System.Drawing.Point(179, 171);
            this.deAgain.Name = "deAgain";
            this.deAgain.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.deAgain.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.deAgain.Properties.MaskSettings.Set("mask", "d");
            this.deAgain.Properties.ReadOnly = true;
            this.deAgain.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.deAgain.Size = new System.Drawing.Size(195, 28);
            this.deAgain.TabIndex = 27;
            // 
            // uiLabel10
            // 
            this.uiLabel10.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel10.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel10.Location = new System.Drawing.Point(35, 137);
            this.uiLabel10.Name = "uiLabel10";
            this.uiLabel10.Size = new System.Drawing.Size(122, 23);
            this.uiLabel10.TabIndex = 24;
            this.uiLabel10.Text = "续借数量：";
            // 
            // uiLabel9
            // 
            this.uiLabel9.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.uiLabel9.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel9.Location = new System.Drawing.Point(35, 174);
            this.uiLabel9.Name = "uiLabel9";
            this.uiLabel9.Size = new System.Drawing.Size(122, 23);
            this.uiLabel9.TabIndex = 25;
            this.uiLabel9.Text = "到续日期：";
            // 
            // BackDate
            // 
            this.BackDate.EditValue = null;
            this.BackDate.Location = new System.Drawing.Point(551, 90);
            this.BackDate.Name = "BackDate";
            this.BackDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BackDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.BackDate.Properties.ReadOnly = true;
            this.BackDate.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.BackDate.Size = new System.Drawing.Size(195, 28);
            this.BackDate.TabIndex = 21;
            // 
            // date
            // 
            this.date.EditValue = null;
            this.date.Location = new System.Drawing.Point(179, 90);
            this.date.Name = "date";
            this.date.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.date.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.date.Properties.ReadOnly = true;
            this.date.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.date.Size = new System.Drawing.Size(195, 28);
            this.date.TabIndex = 21;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(912, 22);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.ReadOnly = true;
            this.txtPrice.Size = new System.Drawing.Size(195, 29);
            this.txtPrice.TabIndex = 11;
            // 
            // uiLabel14
            // 
            this.uiLabel14.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel14.Location = new System.Drawing.Point(784, 25);
            this.uiLabel14.Name = "uiLabel14";
            this.uiLabel14.Size = new System.Drawing.Size(122, 23);
            this.uiLabel14.TabIndex = 6;
            this.uiLabel14.Text = "书籍价格：";
            // 
            // txtAgainNum
            // 
            this.txtAgainNum.Location = new System.Drawing.Point(179, 134);
            this.txtAgainNum.Name = "txtAgainNum";
            this.txtAgainNum.Size = new System.Drawing.Size(195, 29);
            this.txtAgainNum.TabIndex = 1;
            // 
            // txtNumber
            // 
            this.txtNumber.Location = new System.Drawing.Point(551, 55);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(195, 29);
            this.txtNumber.TabIndex = 1;
            // 
            // txtCardID
            // 
            this.txtCardID.Location = new System.Drawing.Point(912, 55);
            this.txtCardID.Name = "txtCardID";
            this.txtCardID.ReadOnly = true;
            this.txtCardID.Size = new System.Drawing.Size(195, 29);
            this.txtCardID.TabIndex = 1;
            // 
            // txtInNumber
            // 
            this.txtInNumber.Location = new System.Drawing.Point(179, 55);
            this.txtInNumber.Name = "txtInNumber";
            this.txtInNumber.ReadOnly = true;
            this.txtInNumber.Size = new System.Drawing.Size(195, 29);
            this.txtInNumber.TabIndex = 1;
            // 
            // txtBookName
            // 
            this.txtBookName.Location = new System.Drawing.Point(551, 19);
            this.txtBookName.Name = "txtBookName";
            this.txtBookName.ReadOnly = true;
            this.txtBookName.Size = new System.Drawing.Size(195, 29);
            this.txtBookName.TabIndex = 1;
            // 
            // txtBBID
            // 
            this.txtBBID.Location = new System.Drawing.Point(912, 134);
            this.txtBBID.Name = "txtBBID";
            this.txtBBID.ReadOnly = true;
            this.txtBBID.Size = new System.Drawing.Size(195, 29);
            this.txtBBID.TabIndex = 1;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(912, 90);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(195, 29);
            this.txtName.TabIndex = 1;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(179, 19);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(195, 29);
            this.txtID.TabIndex = 1;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(784, 58);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(122, 23);
            this.uiLabel4.TabIndex = 0;
            this.uiLabel4.Text = "借阅证号：";
            // 
            // uiLabel11
            // 
            this.uiLabel11.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel11.Location = new System.Drawing.Point(784, 137);
            this.uiLabel11.Name = "uiLabel11";
            this.uiLabel11.Size = new System.Drawing.Size(122, 23);
            this.uiLabel11.TabIndex = 0;
            this.uiLabel11.Text = "借还编号：";
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(35, 58);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(122, 23);
            this.uiLabel3.TabIndex = 0;
            this.uiLabel3.Text = "已借数量：";
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(784, 93);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(122, 23);
            this.uiLabel2.TabIndex = 0;
            this.uiLabel2.Text = "读者姓名：";
            // 
            // uiLabel8
            // 
            this.uiLabel8.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel8.Location = new System.Drawing.Point(408, 25);
            this.uiLabel8.Name = "uiLabel8";
            this.uiLabel8.Size = new System.Drawing.Size(122, 23);
            this.uiLabel8.TabIndex = 0;
            this.uiLabel8.Text = "书籍名称：";
            // 
            // uiLabel7
            // 
            this.uiLabel7.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel7.Location = new System.Drawing.Point(407, 93);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(122, 23);
            this.uiLabel7.TabIndex = 0;
            this.uiLabel7.Text = "归还日期：";
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel6.Location = new System.Drawing.Point(35, 93);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(122, 23);
            this.uiLabel6.TabIndex = 0;
            this.uiLabel6.Text = "借书日期：";
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(407, 58);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(122, 23);
            this.uiLabel5.TabIndex = 0;
            this.uiLabel5.Text = "归还数量：";
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(35, 25);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(122, 23);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "书籍编号：";
            // 
            // BackBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gcBackOrAgain);
            this.Controls.Add(this.panelControl1);
            this.Name = "BackBook";
            this.Size = new System.Drawing.Size(1246, 696);
            this.Load += new System.EventHandler(this.BackBook_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcBackOrAgain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBackOrAgain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.deAgain.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deAgain.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcBackOrAgain;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBackOrAgain;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.DateEdit BackDate;
        private DevExpress.XtraEditors.DateEdit date;
        private System.Windows.Forms.TextBox txtPrice;
        private Sunny.UI.UILabel uiLabel14;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.TextBox txtCardID;
        private System.Windows.Forms.TextBox txtInNumber;
        private System.Windows.Forms.TextBox txtBookName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtID;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel uiLabel1;
        private DevExpress.XtraEditors.DateEdit deAgain;
        private Sunny.UI.UILabel uiLabel10;
        private Sunny.UI.UILabel uiLabel9;
        private System.Windows.Forms.TextBox txtAgainNum;
        private System.Windows.Forms.TextBox txtBBID;
        private Sunny.UI.UILabel uiLabel11;
        private Sunny.UI.UISymbolButton ubtnclear;
        private Sunny.UI.UISymbolButton btndelete;
        private Sunny.UI.UISymbolButton btnupdate;
    }
}
