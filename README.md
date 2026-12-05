# Lab 3 — Amine Koumtani

## Library Management Console App

A small object-oriented C# console application for a library. It demonstrates data types, classes, properties, methods, constructor overloading, encapsulation, and relationships between objects.

## Run the application

Install the .NET 8 SDK, then run this command from the repository root:

```bash
dotnet run
```

Open `Lab3AmineKoumtani.csproj` in Visual Studio or VS Code to explore the project. The app uses the classic `Program` class and `Main` method structure from the course instructions. The project files are at the repository root so the teacher can open the project directly.

## What the app can do

- Show a starter catalogue of books.
- Search by title, author, ISBN, or category.
- Add a book using a guided form.
- Register and select library members.
- Borrow and return books with availability checks.
- Enforce a three-book borrowing limit per member.
- Show active loans, due dates, overdue status, and a simple late fee estimate.

All sample data is created in memory when the app starts; no database or external package is needed.

## Classes and UML

```mermaid
classDiagram
    class Program {
        +Main(string[] args) void
    }
    class Library {
        -List~Book~ books
        -Dictionary~string, LibraryMember~ members
        -List~Loan~ loans
        +AddBook(Book) string
        +SearchBooks(string) IReadOnlyList~Book~
        +TryRegisterMember(string, string, out string) bool
        +TryBorrowBook(string, string, out string) bool
        +TryReturnBook(string, string, out string) bool
    }
    class Book {
        +CatalogNumber string
        +Title string
        +Author string
        +Isbn string
        +Category BookCategory
        +PublicationYear int
        +Price decimal
        +IsAvailable bool
        +TryBorrow() bool
        +Return() void
        +GetSummary() string
    }
    class LibraryMember {
        +MemberId string
        +FullName string
        +ActiveLoans IReadOnlyList~Loan~
        +CanBorrow() bool
    }
    class Loan {
        +Book Book
        +Borrower LibraryMember
        +BorrowedOn DateTime
        +DueDate DateTime
        +ReturnedOn DateTime?
        +IsOverdue(DateTime?) bool
        +CalculateFine(decimal, DateTime?) decimal
    }
    class BookCategory {
        <<enumeration>>
        General
        Fiction
        Mystery
        Fantasy
        Science
        Technology
        History
        Classics
        Nonfiction
    }
    Library "1" o-- "many" Book : catalogue
    Library "1" o-- "many" LibraryMember : registers
    Library "1" o-- "many" Loan : records
    Loan "many" --> "1" Book : concerns
    Loan "many" --> "1" LibraryMember : borrowed by
    Book --> BookCategory : classified as
```

### Design notes

- `Book` has three overloaded constructors. Short forms delegate to the full constructor with `this(...)`.
- `Library` assigns a catalogue number when a book is added, so books without an ISBN can still be loaned safely.
- `LibraryMember` owns their active loans. The `Library` checks member and book rules before changing state.
- `Loan` connects a `Book` and a `LibraryMember` and calculates a sample late fee of $0.50 per overdue day.
- Properties use private setters where only the class or library should change the value.

## Suggested presentation

1. Explain the `Book` class and show how its three constructors reuse the full constructor.
2. Point out the data types: `string`, `int`, `decimal`, `bool`, `DateTime`, nullable `DateTime?`, enum, and collections.
3. Demonstrate searching and adding a book.
4. Borrow one book, try borrowing it again, then show the availability check.
5. Return the book and show the due date and late fee method.
6. Use the UML diagram to explain that a `Loan` links one book to one member.

### Questions you may be asked

- **Why use `decimal` for price and fines?** It represents decimal amounts more appropriately than binary floating-point types.
- **Why make `IsAvailable` read-only from outside?** It protects the book's state so borrowing and returning go through its methods.
- **What is constructor overloading?** Several constructors share a class name but accept different parameter lists.
- **Why use an enum for category?** It limits categories to a known set of values.
- **What happens when a member reaches the loan limit?** The library refuses the loan and explains the reason without changing the catalogue.

## Project structure

```text
.
├── Lab3AmineKoumtani.csproj
├── Program.cs
├── Book.cs
├── Library.cs
├── LibraryMember.cs
├── Loan.cs
└── README.md
```

