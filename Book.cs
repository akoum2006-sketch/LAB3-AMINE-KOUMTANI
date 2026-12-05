namespace Lab3AmineKoumtani;

public enum BookCategory
{
    General,
    Fiction,
    Mystery,
    Fantasy,
    Science,
    Technology,
    History,
    Classics,
    Nonfiction
}

public sealed class Book
{
    public string CatalogNumber { get; private set; } = "Not catalogued";
    public string Title { get; }
    public string Author { get; }
    public string Isbn { get; }
    public BookCategory Category { get; }
    public int PublicationYear { get; }
    public decimal Price { get; }
    public bool IsAvailable { get; private set; } = true;

    // Short constructor: useful when only the essential information is known.
    public Book(string title, string author)
        : this(title, author, "N/A", BookCategory.General, DateTime.Now.Year, 0m)
    {
    }

    // Medium constructor: adds an ISBN, while reusing the full constructor.
    public Book(string title, string author, string isbn)
        : this(title, author, isbn, BookCategory.General, DateTime.Now.Year, 0m)
    {
    }

    // Full constructor: initializes every book detail in one place.
    public Book(
        string title,
        string author,
        string isbn,
        BookCategory category,
        int publicationYear,
        decimal price)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A book title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("An author is required.", nameof(author));
        }

        if (!Enum.IsDefined(typeof(BookCategory), category))
        {
            throw new ArgumentOutOfRangeException(nameof(category), "Choose a valid book category.");
        }

        if (publicationYear < 0 || publicationYear > DateTime.Now.Year)
        {
            throw new ArgumentOutOfRangeException(nameof(publicationYear), "Enter a valid publication year.");
        }

        if (price < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        }

        Title = title.Trim();
        Author = author.Trim();
        Isbn = string.IsNullOrWhiteSpace(isbn) ? "N/A" : isbn.Trim();
        Category = category;
        PublicationYear = publicationYear;
        Price = price;
    }

    public bool TryBorrow()
    {
        if (!IsAvailable)
        {
            return false;
        }

        IsAvailable = false;
        return true;
    }

    public void Return()
    {
        IsAvailable = true;
    }

    public string GetSummary()
    {
        string status = IsAvailable ? "Available" : "On loan";
        return $"[{CatalogNumber}] {Title} — {Author} | {Category} | {PublicationYear} | ISBN: {Isbn} | ${Price:0.00} | {status}";
    }

    internal void AssignCatalogNumber(string catalogNumber)
    {
        if (CatalogNumber != "Not catalogued")
        {
            throw new InvalidOperationException("This book is already in a catalogue.");
        }

        CatalogNumber = catalogNumber;
    }
}
