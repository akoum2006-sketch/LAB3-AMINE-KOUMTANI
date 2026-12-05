namespace Lab3AmineKoumtani;

public sealed class Library
{
    private readonly List<Book> _books = new();
    private readonly Dictionary<string, LibraryMember> _members = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Loan> _loans = new();

    public string Name { get; }
    public IReadOnlyList<Book> Books => _books.AsReadOnly();
    public IReadOnlyList<LibraryMember> Members => _members.Values.ToList().AsReadOnly();
    public IReadOnlyList<Loan> Loans => _loans.AsReadOnly();

    public Library(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A library name is required.", nameof(name));
        }

        Name = name.Trim();
    }

    public Library(string name, IEnumerable<Book> initialBooks)
        : this(name)
    {
        ArgumentNullException.ThrowIfNull(initialBooks);

        foreach (Book book in initialBooks)
        {
            AddBook(book);
        }
    }

    public string AddBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);

        bool duplicateIsbn = !string.Equals(book.Isbn, "N/A", StringComparison.OrdinalIgnoreCase)
            && _books.Any(existing => string.Equals(existing.Isbn, book.Isbn, StringComparison.OrdinalIgnoreCase));

        if (duplicateIsbn)
        {
            throw new InvalidOperationException($"A book with ISBN {book.Isbn} is already in the catalogue.");
        }

        string catalogNumber = $"B{_books.Count + 1:000}";
        book.AssignCatalogNumber(catalogNumber);
        _books.Add(book);
        return catalogNumber;
    }

    public IReadOnlyList<Book> SearchBooks(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Books;
        }

        string searchTerm = query.Trim();
        return _books
            .Where(book =>
                book.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                || book.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                || book.Isbn.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                || book.Category.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public LibraryMember? FindMember(string memberId)
    {
        return _members.TryGetValue(memberId.Trim(), out LibraryMember? member) ? member : null;
    }

    public bool TryRegisterMember(string memberId, string fullName, out string message)
    {
        if (string.IsNullOrWhiteSpace(memberId) || string.IsNullOrWhiteSpace(fullName))
        {
            message = "Both a member ID and a name are required.";
            return false;
        }

        string normalizedId = memberId.Trim();
        if (_members.ContainsKey(normalizedId))
        {
            message = $"Member ID {normalizedId} is already registered.";
            return false;
        }

        _members.Add(normalizedId, new LibraryMember(normalizedId, fullName));
        message = $"Member {fullName.Trim()} was registered with ID {normalizedId}.";
        return true;
    }

    public bool TryBorrowBook(string memberId, string catalogNumber, out string message)
    {
        LibraryMember? member = FindMember(memberId);
        if (member is null)
        {
            message = $"No member was found with ID {memberId}.";
            return false;
        }

        Book? book = _books.FirstOrDefault(item =>
            string.Equals(item.CatalogNumber, catalogNumber.Trim(), StringComparison.OrdinalIgnoreCase));

        if (book is null)
        {
            message = $"No book was found with catalogue number {catalogNumber}.";
            return false;
        }

        if (!member.CanBorrow())
        {
            message = $"{member.FullName} already has the maximum of {LibraryMember.MaximumActiveLoans} active loans.";
            return false;
        }

        if (!book.TryBorrow())
        {
            message = $"{book.Title} is already on loan.";
            return false;
        }

        Loan loan = new(book, member);
        member.AddLoan(loan);
        _loans.Add(loan);
        message = $"{book.Title} was borrowed by {member.FullName}. It is due on {loan.DueDate:yyyy-MM-dd}.";
        return true;
    }

    public bool TryReturnBook(string memberId, string catalogNumber, out string message)
    {
        LibraryMember? member = FindMember(memberId);
        if (member is null)
        {
            message = $"No member was found with ID {memberId}.";
            return false;
        }

        Loan? loan = member.ActiveLoans.FirstOrDefault(activeLoan =>
            string.Equals(activeLoan.Book.CatalogNumber, catalogNumber.Trim(), StringComparison.OrdinalIgnoreCase));

        if (loan is null)
        {
            message = $"Member {member.FullName} has no active loan for {catalogNumber}.";
            return false;
        }

        loan.MarkReturned();
        loan.Book.Return();
        member.RemoveLoan(loan);

        decimal fine = loan.CalculateFine();
        message = fine > 0m
            ? $"{loan.Book.Title} was returned. Late fee: ${fine:0.00}."
            : $"{loan.Book.Title} was returned on time. No late fee is due.";
        return true;
    }
}
