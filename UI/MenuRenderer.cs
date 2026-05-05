namespace Liberyprog.UI // Має бути UI, а не Security
{
    using System;
    using System.Threading; // Додано для Thread.Sleep
    using Liberyprog.Logic;

    public static class MenuRenderer
    {
        public static void RunMainMenu()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=============================================");
                Console.WriteLine("    ВІТАЄМО В ІНФОРМАЦІЙНІЙ СИСТЕМІ БІБЛІОТЕКИ");
                Console.WriteLine("=============================================");
                Console.ResetColor();

                Console.WriteLine("\n ГОЛОВНЕ МЕНЮ:");
                Console.WriteLine("1-6. (В розробці)");
                Console.WriteLine("7. УПРАВЛІННЯ КАТАЛОГОМ КНИГ (CSV)");
                Console.WriteLine("8. Вихід з акаунту");

                Console.Write("\nВиберіть опцію (1-8): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "7":
                        BookManagementMenu();
                        break;
                    case "8":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("\nЦей розділ знаходиться в розробці.");
                        Console.WriteLine("Натисніть Enter для повернення...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        public static void BookManagementMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== УПРАВЛІННЯ КАТАЛОГОМ КНИГ ===");
                Console.ResetColor();
                Console.WriteLine("1. Додати нову книгу");
                Console.WriteLine("2. Переглянути весь каталог");
                Console.WriteLine("3. Видалити книгу за ID");
                Console.WriteLine("4. Пошук книги (назва/автор)");
                Console.WriteLine("5. Придбати книгу (ЗНИЖКА!)");
                Console.WriteLine("0. Назад");
                Console.Write("\nВаш вибір: ");

                string subChoice = Console.ReadLine();
                switch (subChoice)
                {
                    case "1":
                        BookLogic.AddItem();
                        break;
                    case "2":
                        Console.Clear();
                        BookLogic.PrintItems();
                        Console.WriteLine("\nНатисніть Enter...");
                        Console.ReadLine();
                        break;
                    case "3":
                        BookLogic.DeleteItem();
                        break;
                    case "4":
                        BookLogic.SearchItem();
                        break;
                    case "5":
                        BookLogic.BuyBook();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        Thread.Sleep(1000); // Тепер працюватиме
                        break;
                }
            }
        }
    }
}