using System.Globalization;

namespace Lab3AmineKoumtani;

internal class Program
{
    private static void Main(string[] args)
    {
        Library library = CreateSampleLibrary();

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine($"Welcome to {library.Name}!");
        Console.WriteLine("A small object-oriented library demonstration.\n");

        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            Console.Write("Choose an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ShowBooks(library); break;
                case "2": SearchBooks(library); break;
                case "3": AddBook(library); break;
                case "4": RegisterMember(library); break;
                case "5": BorrowBook(library); break;
                case "6": ReturnBook(library); break;
                case "7": ShowMembers(library); break;
                case "0": isRunning = false; break;
                default: Console.WriteLine("Please choose a number from 0 to 7."); break;
            }

            if (isRunning)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        Console.WriteLine("Thank you for visiting. Goodbye!");
    }

    private static Library CreateSampleLibrary()
    {
        List<Book> sampleBooks = new()
        {
            new Book("The Hobbit", "J.R.R. Tolkien", "9780547928227", BookCategory.Fantasy, 1937, 12.99m),
            new Book("Le Petit Prince", "Antoine de Saint-Exupéry", "9782070408504", BookCategory.Classics, 1943, 8.50m),
            new Book("Atomic Habits", "James Clear", "9780735211292", BookCategory.Nonfiction, 2018, 19.99m),
            new Book("A Brief History of Time", "Stephen Hawking", "9780553380163", BookCategory.Science, 1988, 16.50m),
            new Book("Pride and Prejudice", "Jane Austen", "9780141439518", BookCategory.Classics, 1813, 9.25m),
            new Book("Clean Code", "Robert C. Martin", "9780132350884", BookCategory.Technology, 2008, 34.99m),
            new Book("The Name of the Rose", "Umberto Eco", "9780156001311", BookCategory.Mystery, 1980, 14.75m)
        };

        Library library = new("Efrei Community Library", sampleBooks);
        library.TryRegisterMember("M001", "Amine Koumtani", out _);
        library.TryRegisterMember("M002", "Sara Benali", out _);
        return library;
    }

    private static void PrintMenu()
    {
        Console.WriteLine("========== LIBRARY MENU ==========");
        Console.WriteLine("1. Show all books");
        Console.WriteLine("2. Search for a book");
        Console.WriteLine("3. Add a book");
        Console.WriteLine("4. Register a member");
        Console.WriteLine("5. Borrow a book");
        Console.WriteLine("6. Return a book");
        Console.WriteLine("7. Show members and active loans");
        Console.WriteLine("0. Exit");
        Console.WriteLine("==================================");
    }

    private static void ShowBooks(Library library)
    {
        Console.WriteLine("\nBOOK CATALOGUE");
        foreach (Book book in library.Books)
        {
            Console.WriteLine(book.GetSummary());
        }
    }

    private static void SearchBooks(Library library)
    {
        Console.Write("Enter a title, author, ISBN, or category: ");
        string query = Console.ReadLine() ?? string.Empty;
        IReadOnlyList<Book> results = library.SearchBooks(query);

        Console.WriteLine($"\nFound {results.Count} book(s):");
        foreach (Book book in results)
        {
            Console.WriteLine(book.GetSummary());
        }
    }

    private static void AddBook(Library library)
    {
        Console.WriteLine("\nADD A BOOK");
        string title = ReadRequired("Title: ");
        string author = ReadRequired("Author: ");
        Console.Write("ISBN (or press Enter if unknown): ");
        string isbn = Console.ReadLine() ?? string.Empty;

        Console.WriteLine($"Categories: {string.Join(", ", Enum.GetNames<BookCategory>())}");
        BookCategory category = ReadCategory();
        int year = ReadInteger("Publication year: ", 0, DateTime.Now.Year);
        decimal price = ReadPrice();

        try
        {
            Book book = new(title, author, isbn, category, year, price);
            string catalogNumber = library.AddBook(book);
            Console.WriteLine($"Book added with catalogue number {catalogNumber}.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Book was not added: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Book was not added: {ex.Message}");
        }
    }

    private static void RegisterMember(Library library)
    {
        Console.WriteLine("\nREGISTER A MEMBER");
        string memberId = ReadRequired("Member ID: ");
        string fullName = ReadRequired("Full name: ");
        library.TryRegisterMember(memberId, fullName, out string message);
        Console.WriteLine(message);
    }

    private static void BorrowBook(Library library)
    {
        Console.WriteLine("\nBORROW A BOOK");
        Console.Write("Member ID (sample IDs: M001, M002): ");
        string memberId = Console.ReadLine() ?? string.Empty;
        Console.Write("Catalogue number (for example B001): ");
        string catalogNumber = Console.ReadLine() ?? string.Empty;
        library.TryBorrowBook(memberId, catalogNumber, out string message);
        Console.WriteLine(message);
    }

    private static void ReturnBook(Library library)
    {
        Console.WriteLine("\nRETURN A BOOK");
        Console.Write("Member ID: ");
        string memberId = Console.ReadLine() ?? string.Empty;
        Console.Write("Catalogue number: ");
        string catalogNumber = Console.ReadLine() ?? string.Empty;
        library.TryReturnBook(memberId, catalogNumber, out string message);
        Console.WriteLine(message);
    }

    private static void ShowMembers(Library library)
    {
        Console.WriteLine("\nMEMBERS AND ACTIVE LOANS");
        foreach (LibraryMember member in library.Members)
        {
            Console.WriteLine($"{member.MemberId} — {member.FullName} ({member.ActiveLoans.Count}/{LibraryMember.MaximumActiveLoans} loans)");
            foreach (Loan loan in member.ActiveLoans)
            {
                string overdueLabel = loan.IsOverdue() ? "OVERDUE" : "On time";
                decimal fine = loan.CalculateFine();
                Console.WriteLine($"  {loan.Book.CatalogNumber} {loan.Book.Title} | due {loan.DueDate:yyyy-MM-dd} | {overdueLabel} | estimated fee ${fine:0.00}");
            }
        }
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("This field cannot be empty.");
        }
    }

    private static BookCategory ReadCategory()
    {
        while (true)
        {
            Console.Write("Category: ");
            string input = Console.ReadLine() ?? string.Empty;
            if (Enum.TryParse(input, true, out BookCategory category)
                && Enum.IsDefined(typeof(BookCategory), category))
            {
                return category;
            }

            Console.WriteLine("Please enter one of the categories shown above.");
        }
    }

    private static int ReadInteger(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Enter a whole number from {minimum} to {maximum}.");
        }
    }

    private static decimal ReadPrice()
    {
        while (true)
        {
            Console.Write("Price (for example 12.50): ");
            string input = Console.ReadLine() ?? string.Empty;
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price)
                || decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out price))
            {
                if (price >= 0m)
                {
                    return price;
                }
            }

            Console.WriteLine("Enter a valid price that is zero or greater.");
        }
    }
}
