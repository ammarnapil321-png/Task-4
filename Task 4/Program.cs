using Task_4;

namespace Task_4
{
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public bool Availability { get; set; }
        public Book(string title, string author, string isbn)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            Availability = true;

        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Available: {Availability}");
            Console.WriteLine("==========================");
        }
    }
    class Library
    {
      private List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine("Book added successfully");
    }
    public Book SearchBook(string keyword)
    {
        foreach (Book book in books)
        {
            if (book.Title.Equals(keyword, StringComparison.OrdinalIgnoreCase) || book.Author.Equals(keyword, StringComparison.OrdinalIgnoreCase))
            {
                return book;
            }
        }
        return null;
    }
    public void BorrowBook(string title)
    {
        Book book = SearchBook(title);
        if (book != null && book.Availability)
        {
            book.Availability = false;
            Console.WriteLine("Book borrowed successfully");
        }
        else
        {
            Console.WriteLine("Book not available");
        }
    }

    public void ReturnBook(string title)
    {
        Book book = SearchBook(title);
        if (book != null && !book.Availability)
        {
            book.Availability = true;
            Console.WriteLine("Book returned successfully.\n");
        }
        else
        {
            Console.WriteLine("Book not found or already available.\n");
        }
    }

    public void DisplayAllBooks()
    {
          foreach (Book book in books)
          {
              book.DisplayInfo();
           }
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            Book book1 = new Book("World History", "Dr. Ahmed", "1");
            Book book2 = new Book("Ancient Civilizations", "Dr. Ali", "2");
            Book book3 = new Book("Geography of Africa", "Dr. Mona", "3");
            Book book4 = new Book("Maps and Exploration", "Dr. Sara", "4");

            library.AddBook(book1);
            library.AddBook(book2);
            library.AddBook(book3);
            library.AddBook(book4);

            Console.WriteLine("All Books in Library:");
            library.DisplayAllBooks();

            library.BorrowBook("Ancient Civilizations");

            Console.WriteLine("After Borrowing 'Ancient Civilizations':");
            library.DisplayAllBooks();

            library.ReturnBook("Ancient Civilizations");

            Console.WriteLine("After Returning 'Ancient Civilizations':");
            library.DisplayAllBooks();
        }
    }
}

