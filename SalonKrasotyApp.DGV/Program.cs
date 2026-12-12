using System;
using System.Drawing;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    static class Program
    {
        
        public static BeautyShopDBEntities db;

        
        public const string ImagesDir = "Товары салона красоты";

        
        public static Icon AppIcon;

        
        public static void ResetDb()
        {
            db = new BeautyShopDBEntities();
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try { AppIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { AppIcon = null; }

            try
            {
                db = new BeautyShopDBEntities();
                
                db.Database.Connection.Open();
                db.Database.Connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных BeautyShopDB.\n\n" +
                    "1) Выполните скрипт BeautyShopDB.sql в SQL Server Management Studio;\n" +
                    "2) В файле App.config укажите имя своего сервера в параметре data source.\n\n" +
                    "Подробности: " + ex.Message,
                    "Салон красоты", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainFrm());
        }
    }
}
