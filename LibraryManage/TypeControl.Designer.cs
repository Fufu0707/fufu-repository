namespace LibraryManage
{
    partial class TypeControl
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
            this.ubtnClear = new Sunny.UI.UISymbolButton();
            this.ubtnUpdate = new Sunny.UI.UISymbolButton();
            this.ubtnDelete = new Sunny.UI.UISymbolButton();
            this.ubtnType = new Sunny.UI.UISymbolButton();
            this.txtType = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel7 = new Sunny.UI.UILabel();
            this.gcType = new DevExpress.XtraGrid.GridControl();
            this.gvType = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.uiSymbolLabel1 = new Sunny.UI.UISymbolLabel();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvType)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.panelControl1.Appearance.Options.UseBackColor = true;
            this.panelControl1.ContentImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.panelControl1.Controls.Add(this.uiSymbolLabel1);
            this.panelControl1.Controls.Add(this.ubtnClear);
            this.panelControl1.Controls.Add(this.ubtnUpdate);
            this.panelControl1.Controls.Add(this.ubtnDelete);
            this.panelControl1.Controls.Add(this.ubtnType);
            this.panelControl1.Controls.Add(this.txtType);
            this.panelControl1.Controls.Add(this.txtId);
            this.panelControl1.Controls.Add(this.uiLabel3);
            this.panelControl1.Controls.Add(this.uiLabel7);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1191, 137);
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
            this.ubtnClear.Location = new System.Drawing.Point(411, 68);
            this.ubtnClear.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnClear.Name = "ubtnClear";
            this.ubtnClear.RectColor = System.Drawing.Color.Black;
            this.ubtnClear.Size = new System.Drawing.Size(100, 35);
            this.ubtnClear.Symbol = 262189;
            this.ubtnClear.TabIndex = 25;
            this.ubtnClear.Text = "清空";
            this.ubtnClear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnClear.Click += new System.EventHandler(this.ubtnClear_Click);
            // 
            // ubtnUpdate
            // 
            this.ubtnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnUpdate.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnUpdate.Location = new System.Drawing.Point(305, 68);
            this.ubtnUpdate.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnUpdate.Name = "ubtnUpdate";
            this.ubtnUpdate.Size = new System.Drawing.Size(100, 35);
            this.ubtnUpdate.Symbol = 61473;
            this.ubtnUpdate.TabIndex = 24;
            this.ubtnUpdate.Text = "修改";
            this.ubtnUpdate.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnUpdate.Click += new System.EventHandler(this.ubtnUpdate_Click);
            // 
            // ubtnDelete
            // 
            this.ubtnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnDelete.FillColor = System.Drawing.Color.Tomato;
            this.ubtnDelete.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.ubtnDelete.FillPressColor = System.Drawing.Color.Red;
            this.ubtnDelete.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ubtnDelete.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnDelete.Location = new System.Drawing.Point(199, 68);
            this.ubtnDelete.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnDelete.Name = "ubtnDelete";
            this.ubtnDelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ubtnDelete.Size = new System.Drawing.Size(100, 35);
            this.ubtnDelete.Symbol = 61453;
            this.ubtnDelete.TabIndex = 23;
            this.ubtnDelete.Text = "删除";
            this.ubtnDelete.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnDelete.Click += new System.EventHandler(this.ubtnDelete_Click);
            // 
            // ubtnType
            // 
            this.ubtnType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnType.FillColor = System.Drawing.Color.HotPink;
            this.ubtnType.FillHoverColor = System.Drawing.Color.DeepPink;
            this.ubtnType.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.ubtnType.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ubtnType.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnType.Location = new System.Drawing.Point(93, 68);
            this.ubtnType.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnType.Name = "ubtnType";
            this.ubtnType.Size = new System.Drawing.Size(100, 35);
            this.ubtnType.Symbol = 61525;
            this.ubtnType.TabIndex = 22;
            this.ubtnType.Text = "添加";
            this.ubtnType.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnType.Click += new System.EventHandler(this.uNewType_Click_1);
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(159, 16);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(177, 29);
            this.txtType.TabIndex = 1;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(550, 16);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(177, 29);
            this.txtId.TabIndex = 1;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(31, 19);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(122, 23);
            this.uiLabel3.TabIndex = 0;
            this.uiLabel3.Text = "书籍类型：";
            // 
            // uiLabel7
            // 
            this.uiLabel7.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel7.Location = new System.Drawing.Point(422, 19);
            this.uiLabel7.Name = "uiLabel7";
            this.uiLabel7.Size = new System.Drawing.Size(122, 23);
            this.uiLabel7.TabIndex = 0;
            this.uiLabel7.Text = "类型编号：";
            // 
            // gcType
            // 
            this.gcType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcType.Location = new System.Drawing.Point(0, 137);
            this.gcType.MainView = this.gvType;
            this.gcType.Name = "gcType";
            this.gcType.Size = new System.Drawing.Size(1191, 476);
            this.gcType.TabIndex = 3;
            this.gcType.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvType});
            this.gcType.Load += new System.EventHandler(this.gcType_Load);
            // 
            // gvType
            // 
            this.gvType.GridControl = this.gcType;
            this.gvType.Name = "gvType";
            this.gvType.OptionsBehavior.Editable = false;
            this.gvType.OptionsBehavior.ReadOnly = true;
            this.gvType.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvType_RowClick);
            // 
            // uiSymbolLabel1
            // 
            this.uiSymbolLabel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiSymbolLabel1.ForeColor = System.Drawing.Color.Gray;
            this.uiSymbolLabel1.Location = new System.Drawing.Point(550, 51);
            this.uiSymbolLabel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiSymbolLabel1.Name = "uiSymbolLabel1";
            this.uiSymbolLabel1.Size = new System.Drawing.Size(369, 35);
            this.uiSymbolLabel1.Symbol = 559290;
            this.uiSymbolLabel1.TabIndex = 26;
            this.uiSymbolLabel1.Text = "Tips：添加时，与类型编号无关";
            // 
            // TypeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gcType);
            this.Controls.Add(this.panelControl1);
            this.Name = "TypeControl";
            this.Size = new System.Drawing.Size(1191, 613);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvType)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private Sunny.UI.UISymbolButton ubtnClear;
        private Sunny.UI.UISymbolButton ubtnUpdate;
        private Sunny.UI.UISymbolButton ubtnDelete;
        private Sunny.UI.UISymbolButton ubtnType;
        private Sunny.UI.UILabel uiLabel3;
        private System.Windows.Forms.TextBox txtId;
        private Sunny.UI.UILabel uiLabel7;
        private DevExpress.XtraGrid.GridControl gcType;
        private DevExpress.XtraGrid.Views.Grid.GridView gvType;
        private System.Windows.Forms.TextBox txtType;
        private Sunny.UI.UISymbolLabel uiSymbolLabel1;
    }
}
