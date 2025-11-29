using DevExpress.XtraWaitForm;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;

namespace LibraryManage
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 注册皮肤
            DevExpress.UserSkins.BonusSkins.Register();
            SkinManager.EnableFormSkins();

            // 设置皮肤（例如 "Office 2019 Colorful"）
            UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

            Application.Run(new Login());
        }

    }
}
