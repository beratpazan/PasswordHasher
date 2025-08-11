using System;
using BCrypt.Net; // BCrypt.Net.Core paketini eklediğinizden emin olun.

namespace PasswordHasher
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lütfen hashlemek istediğiniz şifreyi girin:");
            string password = Console.ReadLine();

            // Şifreyi hash'le. WorkFactor ne kadar yüksekse o kadar güvenli ama o kadar yavaş olur.
            // Genellikle 10-12 arası değerler kullanılır.
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, 12);

            Console.WriteLine("\nHashlenmiş Şifreniz:");
            Console.WriteLine(hashedPassword);
            Console.WriteLine("\nBu hash'i veritabanınıza kopyalayabilirsiniz.");
            Console.ReadKey(); // Konsolun kapanmaması için
        }
    }
}