namespace Lab3AmineKoumtani;

public sealed class LibraryMember
{
    public const int MaximumActiveLoans = 3;

    private readonly List<Loan> _activeLoans = new();

    public string MemberId { get; }
    public string FullName { get; }
    public IReadOnlyList<Loan> ActiveLoans => _activeLoans.AsReadOnly();

    public LibraryMember(string memberId, string fullName)
    {
        if (string.IsNullOrWhiteSpace(memberId))
        {
            throw new ArgumentException("A member ID is required.", nameof(memberId));
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("A member name is required.", nameof(fullName));
        }

        MemberId = memberId.Trim();
        FullName = fullName.Trim();
    }

    public bool CanBorrow()
    {
        return _activeLoans.Count < MaximumActiveLoans;
    }

    internal void AddLoan(Loan loan)
    {
        _activeLoans.Add(loan);
    }

    internal bool RemoveLoan(Loan loan)
    {
        return _activeLoans.Remove(loan);
    }
}
