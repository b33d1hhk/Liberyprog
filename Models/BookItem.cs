namespace Liberyprog.Models
{
    /// <summary>
    /// Представляє книгу в системі бібліотеки.
    /// </summary>
    public struct BookItem
    {
        /// <summary>
        /// Gets or sets унікальний ідентифікатор книги.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets назву книги.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets автора книги.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets ціну (або заставну вартість) книги.
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether чи є книга бестселером.
        /// </summary>
        /// <value>Логічне значення: true, якщо бестселер; інакше — false.</value>
        public bool IsBestseller { get; set; }
    }
}