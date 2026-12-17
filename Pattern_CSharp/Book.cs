using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Класс, описывающий книгу.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Название книги.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Автор книги.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Год издания книги.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Создаёт новый экземпляр книги.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        public Book(string title, string author, int year)
        {
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Название книги не может быть пустым");
            }
            if (string.IsNullOrEmpty(author))
            {
                throw new ArgumentException("Автор книги не может быть пустым");
            }
            if (year <= 0)
            {
                throw new ArgumentException("Год издания должен быть больше нуля");
            }

            Title = title;
            Author = author;
            Year = year;
        }

        /// <summary>
        /// Возвращает строковое описание книги.
        /// </summary>
        /// <returns>Строка с информацией о книге.</returns>
        public override string ToString()
        {
            return $"{Title}, выпущена {Author}, издана {Year}";
        }
    }
}
