namespace LibraryManage
{
    partial class BorrowBOOK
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
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.treeList1 = new DevExpress.XtraTreeList.TreeList();
            this.gcBorrow = new DevExpress.XtraGrid.GridControl();
            this.gvBook = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.ubtnClear = new Sunny.UI.UISymbolButton();
            this.ubtnBorrow = new Sunny.UI.UISymbolButton();
            this.BackDate = new DevExpress.XtraEditors.DateEdit();
            this.date = new DevExpress.XtraEditors.DateEdit();
            this.btnFind = new Sunny.UI.UIButton();
            this.Note = new Sunny.UI.UIRichTextBox();
            this.txtAdress = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtBookNum = new System.Windows.Forms.TextBox();
            this.uiLabel10 = new Sunny.UI.UILabel();
            this.uiLabel11 = new Sunny.UI.UILabel();
            this.uiLabel13 = new Sunny.UI.UILabel();
            this.uiLabel14 = new Sunny.UI.UILabel();
            this.uiLabel15 = new Sunny.UI.UILabel();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.txtCardID = new System.Windows.Forms.TextBox();
            this.txtState = new System.Windows.Forms.TextBox();
            this.txtType = new System.Windows.Forms.TextBox();
            this.txtSex = new System.Windows.Forms.TextBox();
            this.txtBookName = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel8 = new Sunny.UI.UILabel();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.uiLabel9 = new Sunny.UI.UILabel();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).BeginInit();
            this.splitContainerControl1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).BeginInit();
            this.splitContainerControl1.Panel2.SuspendLayout();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.treeList1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcBorrow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBook)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties.CalendarTimeProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            // 
            // splitContainerControl1.Panel1
            // 
            this.splitContainerControl1.Panel1.Controls.Add(this.treeList1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            // 
            // splitContainerControl1.Panel2
            // 
            this.splitContainerControl1.Panel2.Controls.Add(this.gcBorrow);
            this.splitContainerControl1.Panel2.Controls.Add(this.panelControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1320, 779);
            this.splitContainerControl1.SplitterPosition = 194;
            this.splitContainerControl1.TabIndex = 0;
            // 
            // treeList1
            // 
            this.treeList1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeList1.Location = new System.Drawing.Point(0, 0);
            this.treeList1.Name = "treeList1";
            this.treeList1.OptionsBehavior.Editable = false;
            this.treeList1.OptionsPrint.PrintHorzLines = false;
            this.treeList1.OptionsPrint.PrintVertLines = false;
            this.treeList1.OptionsView.ShowIndicator = false;
            this.treeList1.Size = new System.Drawing.Size(194, 779);
            this.treeList1.TabIndex = 4;
            this.treeList1.FocusedNodeChanged += new DevExpress.XtraTreeList.FocusedNodeChangedEventHandler(this.treeList1_FocusedNodeChanged);
            this.treeList1.DoubleClick += new System.EventHandler(this.treeList1_DoubleClick);
            // 
            // gcBorrow
            // 
            this.gcBorrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcBorrow.Location = new System.Drawing.Point(0, 317);
            this.gcBorrow.MainView = this.gvBook;
            this.gcBorrow.Name = "gcBorrow";
            this.gcBorrow.Size = new System.Drawing.Size(1111, 462);
            this.gcBorrow.TabIndex = 2;
            this.gcBorrow.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBook});
            this.gcBorrow.Load += new System.EventHandler(this.gcBorrow_Load);
            // 
            // gvBook
            // 
            this.gvBook.GridControl = this.gcBorrow;
            this.gvBook.Name = "gvBook";
            this.gvBook.OptionsBehavior.Editable = false;
            this.gvBook.OptionsBehavior.ReadOnly = true;
            this.gvBook.OptionsPrint.PrintFooter = false;
            this.gvBook.OptionsPrint.PrintGroupFooter = false;
            this.gvBook.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvBook_RowClick);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.Controls.Add(this.ubtnClear);
            this.panelControl1.Controls.Add(this.ubtnBorrow);
            this.panelControl1.Controls.Add(this.BackDate);
            this.panelControl1.Controls.Add(this.date);
            this.panelControl1.Controls.Add(this.btnFind);
            this.panelControl1.Controls.Add(this.Note);
            this.panelControl1.Controls.Add(this.txtAdress);
            this.panelControl1.Controls.Add(this.txtPrice);
            this.panelControl1.Controls.Add(this.txtBookNum);
            this.panelControl1.Controls.Add(this.uiLabel10);
            this.panelControl1.Controls.Add(this.uiLabel11);
            this.panelControl1.Controls.Add(this.uiLabel13);
            this.panelControl1.Controls.Add(this.uiLabel14);
            this.panelControl1.Controls.Add(this.uiLabel15);
            this.panelControl1.Controls.Add(this.txtNumber);
            this.panelControl1.Controls.Add(this.txtCardID);
            this.panelControl1.Controls.Add(this.txtState);
            this.panelControl1.Controls.Add(this.txtType);
            this.panelControl1.Controls.Add(this.txtSex);
            this.panelControl1.Controls.Add(this.txtBookName);
            this.panelControl1.Controls.Add(this.txtName);
            this.panelControl1.Controls.Add(this.txtID);
            this.panelControl1.Controls.Add(this.uiLabel4);
            this.panelControl1.Controls.Add(this.uiLabel3);
            this.panelControl1.Controls.Add(this.uiLabel2);
            this.panelControl1.Controls.Add(this.uiLabel8);
            this.panelControl1.Controls.Add(this.uiLabel7);
            this.panelControl1.Controls.Add(this.uiLabel9);
            this.panelControl1.Controls.Add(this.uiLabel6);
            this.panelControl1.Controls.Add(this.uiLabel5);
            this.panelControl1.Controls.Add(this.uiLabel1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1111, 317);
            this.panelControl1.TabIndex = 1;
            // 
            // ubtnClear
            // 
            this.ubtnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnClear.FillColor = System.Drawing.Color.Silver;
            this.ubtnClear.FillHoverColor = System.Drawing.Color.Gray;
            this.ubtnClear.FillPressColor = System.Drawing.Color.White;
            this.ubtnClear.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ubtnClear.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnClear.ForeColor = System.Drawing.Color.Brown;
            this.ubtnClear.Location = new System.Drawing.Point(414, 248);
            this.ubtnClear.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnClear.Name = "ubtnClear";
            this.ubtnClear.RectColor = System.Drawing.Color.Black;
            this.ubtnClear.Size = new System.Drawing.Size(100, 35);
            this.ubtnClear.Symbol = 262189;
            this.ubtnClear.TabIndex = 26;
            this.ubtnClear.Text = "清空";
            this.ubtnClear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // ubtnBorrow
            // 
            this.ubtnBorrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnBorrow.FillColor = System.Drawing.Color.MediumAquamarine;
            this.ubtnBorrow.FillHoverColor = System.Drawing.Color.Turquoise;
            this.ubtnBorrow.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ubtnBorrow.FillSelectedColor = System.Drawing.Color.PaleTurquoise;
            this.ubtnBorrow.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnBorrow.Location = new System.Drawing.Point(413, 176);
            this.ubtnBorrow.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnBorrow.Name = "ubtnBorrow";
            this.ubtnBorrow.Size = new System.Drawing.Size(100, 35);
            this.ubtnBorrow.TabIndex = 23;
            this.ubtnBorrow.Text = "借阅";
            this.ubtnBorrow.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            // 
            // BackDate
            // 
            this.BackDate.EditValue = null;
            this.BackDate.Location = new System.Drawing.Point(180, 214);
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
            this.date.Location = new System.Drawing.Point(180, 173);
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
            // btnFind
            // 
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFind.Location = new System.Drawing.Point(904, 137);
            this.btnFind.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(177, 35);
            this.btnFind.TabIndex = 20;
            this.btnFind.Text = "查找书籍";
            this.btnFind.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // Note
            // 
            this.Note.FillColor = System.Drawing.Color.White;
            this.Note.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Note.Location = new System.Drawing.Point(552, 137);
            this.Note.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Note.MinimumSize = new System.Drawing.Size(1, 1);
            this.Note.Name = "Note";
            this.Note.Padding = new System.Windows.Forms.Padding(2);
            this.Note.ReadOnly = true;
            this.Note.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Note.ShowText = false;
            this.Note.Size = new System.Drawing.Size(321, 159);
            this.Note.TabIndex = 16;
            this.Note.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtAdress
            // 
            this.txtAdress.Location = new System.Drawing.Point(904, 94);
            this.txtAdress.Name = "txtAdress";
            this.txtAdress.ReadOnly = true;
            this.txtAdress.Size = new System.Drawing.Size(177, 29);
            this.txtAdress.TabIndex = 10;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(904, 61);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.ReadOnly = true;
            this.txtPrice.Size = new System.Drawing.Size(177, 29);
            this.txtPrice.TabIndex = 11;
            // 
            // txtBookNum
            // 
            this.txtBookNum.Location = new System.Drawing.Point(904, 25);
            this.txtBookNum.Name = "txtBookNum";
            this.txtBookNum.ReadOnly = true;
            this.txtBookNum.Size = new System.Drawing.Size(177, 29);
            this.txtBookNum.TabIndex = 12;
            // 
            // uiLabel10
            // 
            this.uiLabel10.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel10.Location = new System.Drawing.Point(409, 137);
            this.uiLabel10.Name = "uiLabel10";
            this.uiLabel10.Size = new System.Drawing.Size(122, 23);
            this.uiLabel10.TabIndex = 3;
            this.uiLabel10.Text = "书籍简介：";
            // 
            // uiLabel11
            // 
            this.uiLabel11.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel11.Location = new System.Drawing.Point(410, 100);
            this.uiLabel11.Name = "uiLabel11";
            this.uiLabel11.Size = new System.Drawing.Size(122, 23);
            this.uiLabel11.TabIndex = 3;
            this.uiLabel11.Text = "书籍类型：";
            // 
            // uiLabel13
            // 
            this.uiLabel13.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel13.Location = new System.Drawing.Point(776, 97);
            this.uiLabel13.Name = "uiLabel13";
            this.uiLabel13.Size = new System.Drawing.Size(122, 23);
            this.uiLabel13.TabIndex = 5;
            this.uiLabel13.Text = "书籍位置：";
            // 
            // uiLabel14
            // 
            this.uiLabel14.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel14.Location = new System.Drawing.Point(776, 64);
            this.uiLabel14.Name = "uiLabel14";
            this.uiLabel14.Size = new System.Drawing.Size(122, 23);
            this.uiLabel14.TabIndex = 6;
            this.uiLabel14.Text = "书籍价格：";
            // 
            // uiLabel15
            // 
            this.uiLabel15.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel15.Location = new System.Drawing.Point(776, 31);
            this.uiLabel15.Name = "uiLabel15";
            this.uiLabel15.Size = new System.Drawing.Size(122, 23);
            this.uiLabel15.TabIndex = 7;
            this.uiLabel15.Text = "书籍数量：";
            // 
            // txtNumber
            // 
            this.txtNumber.Location = new System.Drawing.Point(180, 137);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(195, 29);
            this.txtNumber.TabIndex = 1;
            // 
            // txtCardID
            // 
            this.txtCardID.Location = new System.Drawing.Point(180, 28);
            this.txtCardID.Name = "txtCardID";
            this.txtCardID.ReadOnly = true;
            this.txtCardID.Size = new System.Drawing.Size(195, 29);
            this.txtCardID.TabIndex = 1;
            // 
            // txtState
            // 
            this.txtState.Location = new System.Drawing.Point(180, 254);
            this.txtState.Name = "txtState";
            this.txtState.ReadOnly = true;
            this.txtState.Size = new System.Drawing.Size(195, 29);
            this.txtState.TabIndex = 1;
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(552, 97);
            this.txtType.Name = "txtType";
            this.txtType.ReadOnly = true;
            this.txtType.Size = new System.Drawing.Size(195, 29);
            this.txtType.TabIndex = 1;
            // 
            // txtSex
            // 
            this.txtSex.Location = new System.Drawing.Point(180, 97);
            this.txtSex.Name = "txtSex";
            this.txtSex.ReadOnly = true;
            this.txtSex.Size = new System.Drawing.Size(195, 29);
            this.txtSex.TabIndex = 1;
            // 
            // txtBookName
            // 
            this.txtBookName.Location = new System.Drawing.Point(552, 64);
            this.txtBookName.Name = "txtBookName";
            this.txtBookName.ReadOnly = true;
            this.txtBookName.Size = new System.Drawing.Size(195, 29);
            this.txtBookName.TabIndex = 1;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(180, 64);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(195, 29);
            this.txtName.TabIndex = 1;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(552, 28);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(195, 29);
            this.txtID.TabIndex = 1;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(36, 31);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(122, 23);
            this.uiLabel4.TabIndex = 0;
            this.uiLabel4.Text = "借阅证号：";
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(36, 100);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(122, 23);
            this.uiLabel3.TabIndex = 0;
            this.uiLabel3.Text = "读者性别：";
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(36, 67);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(122, 23);
            this.uiLabel2.TabIndex = 0;
            this.uiLabel2.Text = "读者姓名：";
            // 
            // uiLabel8
            // 
            this.uiLabel8.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel8.Location = new System.Drawing.Point(409, 67);
            this.uiLabel8.Name = "uiLabel8";
            this.uiLabel8.Size = new System.Drawing.Size(122, 23);
            this.uiLabel8.TabIndex = 0;
            this.uiLabel8.Text = "书籍名称：";
            // 
            // uiLabel7
            // 
            this.uiLabel7.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel7.Location = new System.Drawing.Point(36, 217);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(122, 23);
            this.uiLabel7.TabIndex = 0;
            this.uiLabel7.Text = "应还日期：";
            // 
            // uiLabel9
            // 
            this.uiLabel9.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel9.Location = new System.Drawing.Point(36, 254);
            this.uiLabel9.Name = "uiLabel9";
            this.uiLabel9.Size = new System.Drawing.Size(122, 23);
            this.uiLabel9.TabIndex = 0;
            this.uiLabel9.Text = "借阅详情：";
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel6.Location = new System.Drawing.Point(36, 176);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(122, 23);
            this.uiLabel6.TabIndex = 0;
            this.uiLabel6.Text = "借书日期：";
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(36, 137);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(122, 23);
            this.uiLabel5.TabIndex = 0;
            this.uiLabel5.Text = "借书数量：";
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(410, 31);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(122, 23);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "书籍编号：";
            // 
            // BorrowBOOK
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "BorrowBOOK";
            this.Size = new System.Drawing.Size(1320, 779);
            this.Load += new System.EventHandler(this.BorrowBOOK_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).EndInit();
            this.splitContainerControl1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).EndInit();
            this.splitContainerControl1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.treeList1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcBorrow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBook)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.date.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraTreeList.TreeList treeList1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.GridControl gcBorrow;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBook;
        private System.Windows.Forms.TextBox txtCardID;
        private System.Windows.Forms.TextBox txtSex;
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
        private Sunny.UI.UILabel uiLabel9;
        private System.Windows.Forms.TextBox txtAdress;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtBookNum;
        private Sunny.UI.UILabel uiLabel11;
        private Sunny.UI.UILabel uiLabel13;
        private Sunny.UI.UILabel uiLabel14;
        private Sunny.UI.UILabel uiLabel15;
        private Sunny.UI.UIRichTextBox Note;
        private Sunny.UI.UILabel uiLabel10;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.TextBox txtBookName;
        private Sunny.UI.UIButton btnFind;
        private DevExpress.XtraEditors.DateEdit BackDate;
        private DevExpress.XtraEditors.DateEdit date;
        private Sunny.UI.UISymbolButton ubtnBorrow;
        private Sunny.UI.UISymbolButton ubtnClear;
    }
}
