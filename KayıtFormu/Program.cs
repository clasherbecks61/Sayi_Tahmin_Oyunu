using System;
using System.Windows.Forms;

// DİKKAT: Buradaki ismin projenle aynı olduğundan emin ol
namespace SayıTahminOyunu61
{
    static class Program
    {
        // Bu satır olmazsa veritabanı hatası alırsın
        public static string ConnectionString = "Data Source=.;Initial Catalog=OyunDB;Integrated Security=True";

        public static int CurrentUserId;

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