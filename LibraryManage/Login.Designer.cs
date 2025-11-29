namespace LibraryManage
{
    partial class Login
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.ubtnRegister = new Sunny.UI.UISymbolButton();
            this.ubtnLogin = new Sunny.UI.UISymbolButton();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.txtPwd = new Sunny.UI.UITextBox();
            this.txtName = new Sunny.UI.UITextBox();
            this.uiAvatar1 = new Sunny.UI.UIAvatar();
            this.welcomeWizardPage1 = new DevExpress.XtraWizard.WelcomeWizardPage();
            this.wizardPage1 = new DevExpress.XtraWizard.WizardPage();
            this.completionWizardPage1 = new DevExpress.XtraWizard.CompletionWizardPage();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.ubtnRegister);
            this.uiGroupBox1.Controls.Add(this.ubtnLogin);
            this.uiGroupBox1.Controls.Add(this.uiLabel1);
            this.uiGroupBox1.Controls.Add(this.txtPwd);
            this.uiGroupBox1.Controls.Add(this.txtName);
            this.uiGroupBox1.Controls.Add(this.uiAvatar1);
            this.uiGroupBox1.FillColor = System.Drawing.Color.White;
            this.uiGroupBox1.FillColor2 = System.Drawing.Color.Transparent;
            this.uiGroupBox1.Font = new System.Drawing.Font("幼圆", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.Location = new System.Drawing.Point(748, 120);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 196, 0, 0);
            this.uiGroupBox1.Radius = 50;
            this.uiGroupBox1.RectColor = System.Drawing.Color.Black;
            this.uiGroupBox1.Size = new System.Drawing.Size(301, 453);
            this.uiGroupBox1.TabIndex = 0;
            this.uiGroupBox1.Text = "用户登录";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiGroupBox1.TitleTop = 180;
            // 
            // ubtnRegister
            // 
            this.ubtnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnRegister.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.ubtnRegister.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnRegister.ForeColor = System.Drawing.SystemColors.GrayText;
            this.ubtnRegister.ForeHoverColor = System.Drawing.Color.Brown;
            this.ubtnRegister.ForePressColor = System.Drawing.Color.Firebrick;
            this.ubtnRegister.ForeSelectedColor = System.Drawing.Color.Gainsboro;
            this.ubtnRegister.Location = new System.Drawing.Point(149, 358);
            this.ubtnRegister.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnRegister.Name = "ubtnRegister";
            this.ubtnRegister.Radius = 25;
            this.ubtnRegister.RectColor = System.Drawing.Color.Black;
            this.ubtnRegister.Size = new System.Drawing.Size(90, 35);
            this.ubtnRegister.Symbol = 61694;
            this.ubtnRegister.SymbolColor = System.Drawing.Color.MediumSlateBlue;
            this.ubtnRegister.TabIndex = 6;
            this.ubtnRegister.Text = "注册";
            this.ubtnRegister.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // ubtnLogin
            // 
            this.ubtnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ubtnLogin.FillColor = System.Drawing.Color.AntiqueWhite;
            this.ubtnLogin.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnLogin.ForeColor = System.Drawing.Color.Black;
            this.ubtnLogin.ForeHoverColor = System.Drawing.Color.PeachPuff;
            this.ubtnLogin.ForePressColor = System.Drawing.Color.Moccasin;
            this.ubtnLogin.ForeSelectedColor = System.Drawing.Color.DarkOrange;
            this.ubtnLogin.Location = new System.Drawing.Point(53, 358);
            this.ubtnLogin.MinimumSize = new System.Drawing.Size(1, 1);
            this.ubtnLogin.Name = "ubtnLogin";
            this.ubtnLogin.Radius = 25;
            this.ubtnLogin.RectColor = System.Drawing.Color.Black;
            this.ubtnLogin.Size = new System.Drawing.Size(90, 35);
            this.ubtnLogin.Symbol = 361485;
            this.ubtnLogin.SymbolColor = System.Drawing.Color.Teal;
            this.ubtnLogin.TabIndex = 6;
            this.ubtnLogin.Text = "登录";
            this.ubtnLogin.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ubtnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // uiLabel1
            // 
            this.uiLabel1.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.uiLabel1.Location = new System.Drawing.Point(155, 407);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(110, 22);
            this.uiLabel1.TabIndex = 5;
            this.uiLabel1.Text = "忘记密码？";
            this.uiLabel1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.uiLabel1_MouseClick);
            // 
            // txtPwd
            // 
            this.txtPwd.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPwd.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtPwd.Location = new System.Drawing.Point(53, 289);
            this.txtPwd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPwd.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.Padding = new System.Windows.Forms.Padding(5);
            this.txtPwd.PasswordChar = '*';
            this.txtPwd.ShowText = false;
            this.txtPwd.Size = new System.Drawing.Size(185, 39);
            this.txtPwd.TabIndex = 3;
            this.txtPwd.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPwd.Watermark = "  请输入密码";
            // 
            // txtName
            // 
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtName.Location = new System.Drawing.Point(53, 230);
            this.txtName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtName.Name = "txtName";
            this.txtName.Padding = new System.Windows.Forms.Padding(5);
            this.txtName.ShowText = false;
            this.txtName.Size = new System.Drawing.Size(185, 36);
            this.txtName.TabIndex = 3;
            this.txtName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtName.Watermark = "  请输入账户";
            // 
            // uiAvatar1
            // 
            this.uiAvatar1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiAvatar1.ForeColor = System.Drawing.Color.White;
            this.uiAvatar1.Image = global::LibraryManage.Properties.Resources.图书馆;
            this.uiAvatar1.Location = new System.Drawing.Point(105, 51);
            this.uiAvatar1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiAvatar1.Name = "uiAvatar1";
            this.uiAvatar1.Radius = 50;
            this.uiAvatar1.Size = new System.Drawing.Size(85, 84);
            this.uiAvatar1.Symbol = 62144;
            this.uiAvatar1.TabIndex = 0;
            this.uiAvatar1.Text = "uiAvatar1";
            // 
            // welcomeWizardPage1
            // 
            this.welcomeWizardPage1.Name = "welcomeWizardPage1";
            this.welcomeWizardPage1.Size = new System.Drawing.Size(0, 0);
            // 
            // wizardPage1
            // 
            this.wizardPage1.Name = "wizardPage1";
            this.wizardPage1.Size = new System.Drawing.Size(1062, 452);
            // 
            // completionWizardPage1
            // 
            this.completionWizardPage1.Name = "completionWizardPage1";
            this.completionWizardPage1.Size = new System.Drawing.Size(785, 468);
            // 
            // Login
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1110, 700);
            this.ControlBoxForeColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.uiGroupBox1);
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IconImage = ((System.Drawing.Image)(resources.GetObject("$this.IconImage")));
            this.Name = "Login";
            this.RectColor = System.Drawing.Color.Transparent;
            this.ShowRect = false;
            this.Text = "东北石油大学图书馆管理系统";
            this.TitleColor = System.Drawing.Color.Transparent;
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 1422, 893);
            this.uiGroupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UIAvatar uiAvatar1;
        private Sunny.UI.UITextBox txtName;
        private Sunny.UI.UITextBox txtPwd;
        private DevExpress.XtraWizard.WelcomeWizardPage welcomeWizardPage1;
        private DevExpress.XtraWizard.WizardPage wizardPage1;
        private DevExpress.XtraWizard.CompletionWizardPage completionWizardPage1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UISymbolButton ubtnLogin;
        private Sunny.UI.UISymbolButton ubtnRegister;
    }
}

