namespace LibraryManage
{
    partial class BookMan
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
            this.components = new System.ComponentModel.Container();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.treeList1 = new DevExpress.XtraTreeList.TreeList();
            this.gcSearchBook = new DevExpress.XtraGrid.GridControl();
            this.gvBook = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.Note = new Sunny.UI.UIRichTextBox();
            this.uiLabel9 = new Sunny.UI.UILabel();
            this.uiLabel10 = new Sunny.UI.UILabel();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.ubtnExport = new Sunny.UI.UISymbolButton();
            this.ubtnClear = new Sunny.UI.UISymbolButton();
            this.ubtnUpdate = new Sunny.UI.UISymbolButton();
            this.ubtnDelete = new Sunny.UI.UISymbolButton();
            this.ubtnAdd = new Sunny.UI.UISymbolButton();
            this.txtPlace = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtNum = new System.Windows.Forms.TextBox();
            this.txtPress = new System.Windows.Forms.TextBox();
            this.txtWriter = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel8 = new Sunny.UI.UILabel();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.dockPanel3 = new DevExpress.XtraBars.Docking.DockPanel();
            this.dockPanel3_Container = new DevExpress.XtraBars.Docking.ControlContainer();
            this.document1 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).BeginInit();
            this.splitContainerControl1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).BeginInit();
            this.splitContainerControl1.Panel2.SuspendLayout();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.treeList1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSearchBook)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBook)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.document1)).BeginInit();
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
            this.splitContainerControl1.Panel2.Controls.Add(this.gcSearchBook);
            this.splitContainerControl1.Panel2.Controls.Add(this.panelControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1534, 847);
            this.splitContainerControl1.SplitterPosition = 244;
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
            this.treeList1.Size = new System.Drawing.Size(244, 847);
            this.treeList1.TabIndex = 3;
            this.treeList1.FocusedNodeChanged += new DevExpress.XtraTreeList.FocusedNodeChangedEventHandler(this.treeList1_FocusedNodeChanged);
            this.treeList1.DoubleClick += new System.EventHandler(this.treeList1_DoubleClick);
            // 
            // gcSearchBook
            // 
            this.gcSearchBook.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcSearchBook.Location = new System.Drawing.Point(0, 295);
            this.gcSearchBook.MainView = this.gvBook;
            this.gcSearchBook.Name = "gcSearchBook";
            this.gcSearchBook.Size = new System.Drawing.Size(1275, 552);
            this.gcSearchBook.TabIndex = 2;
            this.gcSearchBook.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBook});
            this.gcSearchBook.Load += new System.EventHandler(this.gridControl1_Load);
            // 
            // gvBook
            // 
            this.gvBook.GridControl = this.gcSearchBook;
            this.gvBook.Name = "gvBook";
            this.gvBook.OptionsBehavior.Editable = false;
            this.gvBook.OptionsBehavior.ReadOnly = true;
            this.gvBook.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gridView1_RowClick);
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.ContentImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.panelControl1.Controls.Add(this.Note);
            this.panelControl1.Controls.Add(this.uiLabel9);
            this.panelControl1.Controls.Add(this.uiLabel10);
            this.panelControl1.Controls.Add(this.cbType);
            this.panelControl1.Controls.Add(this.ubtnExport);
            this.panelControl1.Controls.Add(this.ubtnClear);
            this.panelControl1.Controls.Add(this.ubtnUpdate);
            this.panelControl1.Controls.Add(this.ubtnDelete);
            this.panelControl1.Controls.Add(this.ubtnAdd);
            this.panelControl1.Controls.Add(this.txtPlace);
            this.panelControl1.Controls.Add(this.txtPrice);
            this.panelControl1.Controls.Add(this.txtNum);
            this.panelControl1.Controls.Add(this.txtPress);
            this.panelControl1.Controls.Add(this.txtWriter);
            this.panelControl1.Controls.Add(this.txtName);
            this.panelControl1.Controls.Add(this.txtID);
            this.panelControl1.Controls.Add(this.uiLabel4);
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
            this.panelControl1.Size = new System.Drawing.Size(1275, 295);
            this.panelControl1.TabIndex = 0;
            // 
            // Note
            // 
            this.Note.FillColor = System.Drawing.Color.White;
            this.Note.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Note.Location = new System.Drawing.Point(900, 23);
            this.Note.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Note.MinimumSize = new System.Drawing.Size(1, 1);
            this.Note.Name = "Note";
            this.Note.Padding = new System.Windows.Forms.Padding(2);
            this.Note.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Note.ShowText = false;
            this.Note.Size = new System.Drawing.Size(321, 159);
            this.Note.TabIndex = 29;
            this.Note.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel9
            // 
            this.uiLabel9.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel9.ForeColor = System.Drawing.Color.DarkGray;
            this.uiLabel9.Location = new System.Drawing.Point(755, 143);
            this.uiLabel9.Name = "uiLabel9";
            this.uiLabel9.Size = new System.Drawing.Size(138, 23);
            this.uiLabel9.TabIndex = 28;
            this.uiLabel9.Text = "简介(可不填)：";
            // 
            // uiLabel10
            // 
            this.uiLabel10.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel10.Location = new System.Drawing.Point(757, 23);
            this.uiLabel10.Name = "uiLabel10";
            this.uiLabel10.Size = new System.Drawing.Size(122, 23);
            this.uiLabel10.TabIndex = 28;
            this.uiLabel10.Text = "书籍简介：";
            // 
            // cbType
            // 
            this.cbType.FormattingEnabled = true;
            this.cbType.Location = new System.Drawing.Point(175, 111);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(195, 30);
            this.cbType.TabIndex = 27;
            // 
            // ubtnExport
            // 
            this.ubtnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnExport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ubtnExport.FillHoverColor = System.Drawing.Color.Silver;
            this.ubtnExport.FillPressColor = System.Drawing.Color.Black;
            this.ubtnExport.FillSelectedColor = System.Drawing.Color.Silver;
            this.ubtnExport.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnExport.Location = new System.Drawing.Point(457, 212);
            this.ubtnExport.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnExport.Name = "ubtnExport";
            this.ubtnExport.Size = new System.Drawing.Size(100, 35);
            this.ubtnExport.Symbol = 61563;
            this.ubtnExport.TabIndex = 26;
            this.ubtnExport.Text = "导出";
            this.ubtnExport.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnExport.Click += new System.EventHandler(this.btnExport_Click);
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
            this.ubtnClear.Location = new System.Drawing.Point(351, 212);
            this.ubtnClear.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnClear.Name = "ubtnClear";
            this.ubtnClear.RectColor = System.Drawing.Color.Black;
            this.ubtnClear.Size = new System.Drawing.Size(100, 35);
            this.ubtnClear.Symbol = 262189;
            this.ubtnClear.TabIndex = 25;
            this.ubtnClear.Text = "清空";
            this.ubtnClear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // ubtnUpdate
            // 
            this.ubtnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnUpdate.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnUpdate.Location = new System.Drawing.Point(245, 212);
            this.ubtnUpdate.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnUpdate.Name = "ubtnUpdate";
            this.ubtnUpdate.Size = new System.Drawing.Size(100, 35);
            this.ubtnUpdate.Symbol = 61473;
            this.ubtnUpdate.TabIndex = 24;
            this.ubtnUpdate.Text = "修改";
            this.ubtnUpdate.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // ubtnDelete
            // 
            this.ubtnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnDelete.FillColor = System.Drawing.Color.Tomato;
            this.ubtnDelete.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.ubtnDelete.FillPressColor = System.Drawing.Color.Red;
            this.ubtnDelete.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ubtnDelete.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnDelete.Location = new System.Drawing.Point(139, 212);
            this.ubtnDelete.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnDelete.Name = "ubtnDelete";
            this.ubtnDelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ubtnDelete.Size = new System.Drawing.Size(100, 35);
            this.ubtnDelete.Symbol = 61453;
            this.ubtnDelete.TabIndex = 23;
            this.ubtnDelete.Text = "删除";
            this.ubtnDelete.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // ubtnAdd
            // 
            this.ubtnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnAdd.FillColor = System.Drawing.Color.MediumAquamarine;
            this.ubtnAdd.FillHoverColor = System.Drawing.Color.Turquoise;
            this.ubtnAdd.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ubtnAdd.FillSelectedColor = System.Drawing.Color.PaleTurquoise;
            this.ubtnAdd.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnAdd.Location = new System.Drawing.Point(33, 212);
            this.ubtnAdd.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnAdd.Name = "ubtnAdd";
            this.ubtnAdd.Size = new System.Drawing.Size(100, 35);
            this.ubtnAdd.TabIndex = 22;
            this.ubtnAdd.Text = "添加";
            this.ubtnAdd.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtPlace
            // 
            this.txtPlace.Location = new System.Drawing.Point(554, 156);
            this.txtPlace.Name = "txtPlace";
            this.txtPlace.Size = new System.Drawing.Size(177, 29);
            this.txtPlace.TabIndex = 1;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(554, 111);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(177, 29);
            this.txtPrice.TabIndex = 1;
            // 
            // txtNum
            // 
            this.txtNum.Location = new System.Drawing.Point(554, 66);
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(177, 29);
            this.txtNum.TabIndex = 1;
            // 
            // txtPress
            // 
            this.txtPress.Location = new System.Drawing.Point(554, 19);
            this.txtPress.Name = "txtPress";
            this.txtPress.Size = new System.Drawing.Size(177, 29);
            this.txtPress.TabIndex = 1;
            // 
            // txtWriter
            // 
            this.txtWriter.Location = new System.Drawing.Point(175, 156);
            this.txtWriter.Name = "txtWriter";
            this.txtWriter.Size = new System.Drawing.Size(195, 29);
            this.txtWriter.TabIndex = 1;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(175, 66);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(195, 29);
            this.txtName.TabIndex = 1;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(175, 19);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(195, 29);
            this.txtID.TabIndex = 1;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(62, 159);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(122, 23);
            this.uiLabel4.TabIndex = 0;
            this.uiLabel4.Text = "作者：";
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(21, 114);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(122, 23);
            this.uiLabel3.TabIndex = 0;
            this.uiLabel3.Text = "书籍类型：";
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(21, 69);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(122, 23);
            this.uiLabel2.TabIndex = 0;
            this.uiLabel2.Text = "书籍名称：";
            // 
            // uiLabel8
            // 
            this.uiLabel8.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel8.Location = new System.Drawing.Point(412, 159);
            this.uiLabel8.Name = "uiLabel8";
            this.uiLabel8.Size = new System.Drawing.Size(122, 23);
            this.uiLabel8.TabIndex = 0;
            this.uiLabel8.Text = "书籍位置：";
            // 
            // uiLabel7
            // 
            this.uiLabel7.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel7.Location = new System.Drawing.Point(412, 114);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(122, 23);
            this.uiLabel7.TabIndex = 0;
            this.uiLabel7.Text = "书籍价格：";
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel6.Location = new System.Drawing.Point(412, 69);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(122, 23);
            this.uiLabel6.TabIndex = 0;
            this.uiLabel6.Text = "书籍数量：";
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(435, 22);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(122, 23);
            this.uiLabel5.TabIndex = 0;
            this.uiLabel5.Text = "出版社：";
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(21, 19);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(122, 23);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "书籍编号：";
            // 
            // dockPanel3
            // 
            this.dockPanel3.Dock = DevExpress.XtraBars.Docking.DockingStyle.Float;
            this.dockPanel3.ID = new System.Guid("b10b8da9-dea1-4d83-b871-443077a8d5b0");
            this.dockPanel3.Location = new System.Drawing.Point(0, 0);
            this.dockPanel3.Name = "dockPanel3";
            this.dockPanel3.Size = new System.Drawing.Size(200, 200);
            // 
            // dockPanel3_Container
            // 
            this.dockPanel3_Container.Location = new System.Drawing.Point(0, 0);
            this.dockPanel3_Container.Name = "dockPanel3_Container";
            this.dockPanel3_Container.Size = new System.Drawing.Size(200, 100);
            this.dockPanel3_Container.TabIndex = 0;
            // 
            // document1
            // 
            this.document1.Caption = "dockPanel3";
            this.document1.ControlName = "dockPanel3";
            this.document1.FloatLocation = new System.Drawing.Point(0, 0);
            this.document1.FloatSize = new System.Drawing.Size(200, 200);
            this.document1.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.True;
            this.document1.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
            this.document1.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
            // 
            // BookMan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "BookMan";
            this.Size = new System.Drawing.Size(1534, 847);
            this.Load += new System.EventHandler(this.BookMan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).EndInit();
            this.splitContainerControl1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).EndInit();
            this.splitContainerControl1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.treeList1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSearchBook)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBook)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.document1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraTreeList.TreeList treeList1;
        private DevExpress.XtraGrid.GridControl gcSearchBook;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBook;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraBars.Docking.DockPanel dockPanel3;
        private DevExpress.XtraBars.Docking.ControlContainer dockPanel3_Container;
        private DevExpress.XtraBars.Docking2010.Views.Tabbed.Document document1;
        private System.Windows.Forms.TextBox txtID;
        private Sunny.UI.UILabel uiLabel1;
        private System.Windows.Forms.TextBox txtPlace;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtNum;
        private System.Windows.Forms.TextBox txtPress;
        private System.Windows.Forms.TextBox txtWriter;
        private System.Windows.Forms.TextBox txtName;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UISymbolButton ubtnExport;
        private Sunny.UI.UISymbolButton ubtnClear;
        private Sunny.UI.UISymbolButton ubtnUpdate;
        private Sunny.UI.UISymbolButton ubtnDelete;
        private Sunny.UI.UISymbolButton ubtnAdd;
        private System.Windows.Forms.ComboBox cbType;
        private Sunny.UI.UIRichTextBox Note;
        private Sunny.UI.UILabel uiLabel10;
        private Sunny.UI.UILabel uiLabel9;
    }
}
