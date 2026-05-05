namespace Liberyprog.Security
{
    using System;
    using System.IO;
    using System.Security.Cryptography;
    using System.Text;
    using Liberyprog.Data;

    public static class AuthService
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public static bool Login()
        {
            Console.Clear();
            Console.WriteLine("=== ВХІД ===");
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            string hashInput = HashPassword(pass);
            if (!File.Exists(FileStorage.UsersPath)) return false;

            string[] lines = File.ReadAllLines(FileStorage.UsersPath);
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length >= 3 && parts[1] == email && parts[2] == hashInput)
                {
                    return true;
                }
            }
            Console.WriteLine("Невірний вхід.");
            Console.ReadLine();
            return false;
        }

        public static void Register()
        {
            Console.Clear();
            Console.WriteLine("=== РЕЄСТРАЦІЯ ===");
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            int newId = FileStorage.GenerateNewId(FileStorage.UsersPath);
            string hash = HashPassword(pass);
            File.AppendAllText(FileStorage.UsersPath, $"{newId},{email},{hash}" + Environment.NewLine);
            Console.WriteLine("Успішно!");
            Console.ReadLine();
        }
    }
}