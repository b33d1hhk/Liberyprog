namespace Liberyprog.Data
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using Liberyprog.Models;

    /// <summary>
    /// Клас для роботи з файловою системою та зберігання даних бібліотеки у форматі CSV.
    /// </summary>
    public static class FileStorage
    {
        /// <summary>
        /// Шлях до файлу з книгами.
        /// </summary>
        private static string booksPath = "books.csv";

        /// <summary>
        /// Шлях до файлу з користувачами.
        /// </summary>
        private static string usersPath = "users.csv";

        /// <summary>
        /// Gets шлях до файлу з користувачами.
        /// </summary>
        public static string UsersPath => usersPath;

        /// <summary>
        /// Gets шлях до файлу з книгами.
        /// </summary>
        public static string BooksPath => booksPath;

        /// <summary>
        /// Перевіряє наявність файлів даних і створює їх з відповідними заголовками за потреби.
        /// </summary>
        public static void CheckAndCreateFiles()
        {
            if (!File.Exists(usersPath))
            {
                File.WriteAllText(usersPath, "Id,Email,PasswordHash" + Environment.NewLine);
            }

            if (!File.Exists(booksPath))
            {
                // Заголовки: ID, Назва, Автор, Ціна, Чи є бестселером
                File.WriteAllText(booksPath, "Id,Title,Author,Price,IsBestseller" + Environment.NewLine);
            }
        }

        /// <summary>
        /// Генерує новий унікальний ID на основі останнього запису у файлі.
        /// </summary>
        /// <param name="path">Шлях до файлу CSV.</param>
        /// <returns>Новий цілочисельний ідентифікатор.</returns>
        public static int GenerateNewId(string path)
        {
            if (!File.Exists(path)) return 1;

            var lines = File.ReadAllLines(path);
            if (lines.Length <= 1) return 1;

            int maxId = 0;
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length > 0 && int.TryParse(parts[0], out int currentId))
                {
                    if (currentId > maxId) maxId = currentId;
                }
            }

            return maxId + 1;
        }

        /// <summary>
        /// Зчитує всі книги з CSV файлу.
        /// </summary>
        /// <returns>Список об'єктів BookItem.</returns>
        public static List<BookItem> ReadAllItems()
        {
            List<BookItem> items = new List<BookItem>();
            if (!File.Exists(booksPath)) return items;

            string[] lines = File.ReadAllLines(booksPath);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length < 5) continue;

                try
                {
                    items.Add(new BookItem
                    {
                        Id = int.Parse(parts[0]),
                        Title = parts[1],
                        Author = parts[2],
                        Price = double.Parse(parts[3]),
                        IsBestseller = bool.Parse(parts[4]),
                    });
                }
                catch
                {
                    continue;
                }
            }

            return items;
        }

        /// <summary>
        /// Перезаписує файл книг актуальним списком.
        /// </summary>
        /// <param name="items">Список книг для збереження.</param>
        public static void SaveAllItems(List<BookItem> items)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Id,Title,Author,Price,IsBestseller");

            foreach (var item in items)
            {
                sb.AppendLine($"{item.Id},{item.Title},{item.Author},{item.Price},{item.IsBestseller}");
            }

            File.WriteAllText(booksPath, sb.ToString());
        }
    }
}