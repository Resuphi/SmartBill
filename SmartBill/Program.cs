using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Windows.Forms;
using SmartBill.Data;
using SmartBill.Data.AI;
using SmartBill.Data.Database;

namespace SmartBill
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5F);
            BonusSkins.Register();
            SkinManager.EnableFormSkins();
            UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Default);

            IVeriDeposu veriDeposu = new SqliteEfVeriDeposu("smartbill.db");
            IYapayZekaServisi aiServisi = new HibritYapayZekaServisi();

            Application.Run(new Form1(veriDeposu, aiServisi));
        }
    }
}
