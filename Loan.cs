namespace Lab3AmineKoumtani;

public sealed class Loan
{
    public const int StandardLoanPeriodDays = 14;
    public const decimal StandardDailyFine = 0.50m;

    public Book Book { get; }
    public LibraryMember Borrower { get; }
    public DateTime BorrowedOn { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnedOn { get; private set; }
    public bool IsActive => ReturnedOn is null;

    public Loan(Book book, LibraryMember borrower)
        : this(book, borrower, DateTime.Today, StandardLoanPeriodDays)
    {
    }

    public Loan(Book book, LibraryMember borrower, DateTime borrowedOn, int loanPeriodDays)
    {
        Book = book ?? throw new ArgumentNullException(nameof(book));
        Borrower = borrower ?? throw new ArgumentNullException(nameof(borrower));

        if (loanPeriodDays <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(loanPeriodDays), "Loan period must be at least one day.");
        }

        BorrowedOn = borrowedOn.Date;
        DueDate = BorrowedOn.AddDays(loanPeriodDays);
    }

    public bool IsOverdue(DateTime? dateToCheck = null)
    {
        DateTime effectiveDate = ReturnedOn ?? dateToCheck ?? DateTime.Today;
        return effectiveDate.Date > DueDate.Date;
    }

    public decimal CalculateFine(DateTime? dateToCheck = null)
    {
        DateTime effectiveDate = ReturnedOn ?? dateToCheck ?? DateTime.Today;
        int overdueDays = Math.Max(0, (effectiveDate.Date - DueDate.Date).Days);
        return overdueDays * StandardDailyFine;
    }

    internal bool MarkReturned(DateTime? returnedOn = null)
    {
        if (!IsActive)
        {
            return false;
        }

        ReturnedOn = (returnedOn ?? DateTime.Today).Date;
        return true;
    }
}
