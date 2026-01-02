using System;
using System.Windows.Forms;

namespace SayıTahminOyunu61
{
    static class Program
    {
        // Veritabanı bağlantısı
        public static string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=SayiTahminDb;Integrated Security=True TrustServerCertificate=True";

        // Giriş yapan kullanıcının ID'si
        public static int CurrentUserId;

        // Şifreleme metodu
        public static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                var builder = new System.Text.StringBuilder();
                foreach (var b in bytes) { builder.Append(b.ToString("x2")); }
                return builder.ToString();
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}