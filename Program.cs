namespace Liberyprog
{
    using System;
    using System.Text;
    using Liberyprog.Data;
    using Liberyprog.Security; // Виправлено: Liberyprog замість Libraryprog
    using Liberyprog.UI;       // Виправлено: Liberyprog замість Libraryprog

    /// <summary>
    /// Головний клас програми, що забезпечує точку входу в систему бібліотеки.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Головний метод програми.
        /// </summary>
        /// <param name="args">Аргументи командного рядка.</param>
        private static void Main(string[] args)
        {
            // Налаштування кодування для коректного відображення кирилиці
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Перевірка та створення файлів бази даних
            FileStorage.CheckAndCreateFiles();

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== ВІТАЄМО В СИСТЕМІ БІБЛІОТЕКИ ===");
                Console.ResetColor();
                Console.WriteLine("1. Вхід | 2. Реєстрація | 3. Вихід");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    if (AuthService.Login())
                    {
                        MenuRenderer.RunMainMenu();
                    }
                }
                else if (choice == "2")
                {
                    AuthService.Register();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Дякуємо за використання системи! До побачення.");
                    break;
                }
            }
        }
    }
}