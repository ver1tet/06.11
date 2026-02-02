using System;
using System.Collections.Generic;

namespace ConsoleApp14
{
    // 1


    class Book : IDisposable
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }

        public Book(string title, string author, int year, int pages)
        {
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;

            Console.WriteLine("Book created: " + Title);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, Year: {Year}, Pages: {Pages}");
        }

        ~Book()
        {
            Console.WriteLine("Finalizer called for book: " + Title);
        }

        public void Dispose()
        {
            Console.WriteLine("Dispose called for book: " + Title);
            GC.SuppressFinalize(this);
        }
    }


    //2

    class Library : IDisposable
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("Book added to library");
        }

        public void ShowAllBooks()
        {
            Console.WriteLine("Books in library:");
            foreach (var book in books)
            {
                book.ShowInfo();
            }
        }

        public void Dispose()
        {
            Console.WriteLine("Dispose called for library");

            foreach (var book in books)
            {
                book.Dispose();
            }

            books.Clear();
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {

            Book book1 = new Book("1984", "George Orwell", 1949, 328);
            book1.ShowInfo();
            book1.Dispose();

            Console.WriteLine();



            using (Library library = new Library())
            {
                library.AddBook(new Book("Dune", "Frank Herbert", 1965, 412));
                library.AddBook(new Book("The Hobbit", "J.R.R. Tolkien", 1937, 310));

                library.ShowAllBooks();
            }

            Console.WriteLine();
            Console.WriteLine("End of program");


            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.ReadLine();
        }
    }
}
