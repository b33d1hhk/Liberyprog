namespace Liberyprog.Logic
{
    using Liberyprog.Data;
    using Liberyprog.Models;
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// Клас, що містить бізнес-логіку управління книгами в бібліотеці Liberyprog.
    /// </summary>
    public static class BookLogic
    {
        /// <summary>
        /// Додає нову книгу до системи.
        /// </summary>
        public static void AddItem()
        {
            Console.Clear();
            BookItem item = default;
            item.Id = FileStorage.GenerateNewId(FileStorage.BooksPath);

            Console.Write("Введіть назву книги: ");
            item.Title = Console.ReadLine().Replace(",", " ");

            Console.Write("Введіть автора книги: ");
            item.Author = Console.ReadLine().Replace(",", " ");

            double price;
            do
            {
                Console.Write("Введіть ціну (грн): ");
            }
            while (!double.TryParse(Console.ReadLine(), out price));
            item.Price = price;

            Console.Write("Це бестселер? (так/ні): ");
            string p = Console.ReadLine().ToLower();
            item.IsBestseller = p == "так" || p == "+";

            string line = $"{item.Id},{item.Title},{item.Author},{item.Price},{item.IsBestseller}";
            File.AppendAllText(FileStorage.BooksPath, line + Environment.NewLine);

            Console.WriteLine("\nКнигу успішно додано!");
            Pause();
        }

        /// <summary>
        /// Виводить список усіх книг у вигляді таблиці.
        /// </summary>
        public static void PrintItems()
        {
            var items = FileStorage.ReadAllItems();
            if (items.Count == 0)
            {
                Console.WriteLine("Бібліотека порожня.");
                return;
            }

            Console.WriteLine("{0,-5} | {1,-20} | {2,-15} | {3,-10} | {4,-10}", "ID", "Назва", "Автор", "Ціна", "Бестселер");
            Console.WriteLine(new string('-', 70));

            foreach (var item in items)
            {
                Console.WriteLine(
                    "{0,-5} | {1,-20} | {2,-15} | {3,-10} | {4,-10}",
                    item.Id,
                    item.Title.Length > 18 ? item.Title.Substring(0, 15) + "..." : item.Title,
                    item.Author,
                    item.Price,
                    item.IsBestseller ? "Так" : "Ні");
            }
        }

        /// <summary>
        /// Реалізує купівлю книги з нарахуванням випадкової знижки (5-30%).
        /// </summary>
        public static void BuyBook()
        {
            PrintItems();
            Console.Write("\nВведіть ID книги для покупки: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var items = FileStorage.ReadAllItems();
                var book = items.Find(x => x.Id == id);

                if (book.Id != 0)
                {
                    Random rng = new Random();
                    int discountPercent = rng.Next(5, 31); // Рандом від 5 до 30
                    double finalPrice = book.Price * (1 - (discountPercent / 100.0));

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nВІТАЄМО! Ваша персональна знижка: {discountPercent}%");
                    Console.WriteLine($"Ціна без знижки: {book.Price} грн");
                    Console.WriteLine($"Ціна до сплати: {Math.Round(finalPrice, 2)} грн");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("Книгу з таким ID не знайдено.");
                }
            }
            Pause();
        }

        public static void DeleteItem()
        {
            PrintItems();
            Console.Write("\nВведіть ID книги для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var items = FileStorage.ReadAllItems();
                int initialCount = items.Count;
                items.RemoveAll(x => x.Id == id);

                if (items.Count < initialCount)
                {
                    FileStorage.SaveAllItems(items);
                    Console.WriteLine("Книгу видалено.");
                }
                else
                {
                    Console.WriteLine("Книгу з таким ID не знайдено.");
                }
            }
            Pause();
        }

        public static void SearchItem()
        {
            Console.Clear();
            Console.Write("Введіть назву або автора для пошуку: ");
            string query = Console.ReadLine().ToLower();

            var items = FileStorage.ReadAllItems();
            bool found = false;

            foreach (var item in items)
            {
                if (item.Title.ToLower().Contains(query) || item.Author.ToLower().Contains(query))
                {
                    Console.WriteLine($"ID: {item.Id} | \"{item.Title}\" - {item.Author} ({item.Price} грн)");
                    found = true;
                }
            }

            if (!found) Console.WriteLine("Нічого не знайдено.");
            Pause();
        }

        private static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter для продовження...");
            Console.ReadLine();
        }
    }
}