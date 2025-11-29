namespace LibraryManage
{
    partial class DatedRead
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
            this.Line = new Sunny.UI.UILine();
            this.gcDated = new DevExpress.XtraGrid.GridControl();
            this.gvDated = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pc2 = new DevExpress.XtraEditors.PanelControl();
            this.btnexport = new Sunny.UI.UISymbolButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcDated)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDated)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pc2)).BeginInit();
            this.pc2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.pc2);
            this.panelControl1.Controls.Add(this.Line);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1285, 150);
            this.panelControl1.TabIndex = 0;
            // 
            // Line
            // 
            this.Line.BackColor = System.Drawing.Color.Transparent;
            this.Line.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Line.Font = new System.Drawing.Font("华文行楷", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Line.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.Line.Location = new System.Drawing.Point(2, 2);
            this.Line.MinimumSize = new System.Drawing.Size(1, 1);
            this.Line.Name = "Line";
            this.Line.Size = new System.Drawing.Size(1281, 146);
            this.Line.TabIndex = 1;
            // 
            // gcDated
            // 
            this.gcDated.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcDated.Location = new System.Drawing.Point(0, 150);
            this.gcDated.MainView = this.gvDated;
            this.gcDated.Name = "gcDated";
            this.gcDated.Size = new System.Drawing.Size(1285, 550);
            this.gcDated.TabIndex = 3;
            this.gcDated.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDated});
            // 
            // gvDated
            // 
            this.gvDated.GridControl = this.gcDated;
            this.gvDated.Name = "gvDated";
            this.gvDated.OptionsBehavior.Editable = false;
            this.gvDated.OptionsBehavior.ReadOnly = true;
            this.gvDated.OptionsPrint.PrintGroupFooter = false;
            // 
            // pc2
            // 
            this.pc2.Controls.Add(this.btnexport);
            this.pc2.Dock = System.Windows.Forms.DockStyle.Right;
            this.pc2.Location = new System.Drawing.Point(847, 2);
            this.pc2.Name = "pc2";
            this.pc2.Size = new System.Drawing.Size(436, 146);
            this.pc2.TabIndex = 2;
            // 
            // btnexport
            // 
            this.btnexport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnexport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnexport.FillHoverColor = System.Drawing.Color.Silver;
            this.btnexport.FillPressColor = System.Drawing.Color.Black;
            this.btnexport.FillSelectedColor = System.Drawing.Color.Silver;
            this.btnexport.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnexport.Location = new System.Drawing.Point(164, 55);
            this.btnexport.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnexport.Name = "btnexport";
            this.btnexport.Size = new System.Drawing.Size(100, 35);
            this.btnexport.Symbol = 61563;
            this.btnexport.TabIndex = 22;
            this.btnexport.Text = "导出";
            this.btnexport.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnexport.Click += new System.EventHandler(this.btnexport_Click);
            // 
            // DatedRead
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gcDated);
            this.Controls.Add(this.panelControl1);
            this.Name = "DatedRead";
            this.Size = new System.Drawing.Size(1285, 700);
            this.Load += new System.EventHandler(this.DatedRead_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcDated)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDated)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pc2)).EndInit();
            this.pc2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.GridControl gcDated;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDated;
        private Sunny.UI.UILine Line;
        private DevExpress.XtraEditors.PanelControl pc2;
        private Sunny.UI.UISymbolButton btnexport;
    }
}
