// SOLID Principles
// 1. Single Responsibility Principle (SRP)

// Each class in the system has a single responsibility.
// For example:
// Book, Member, and Reservation classes are responsible only for holding data.
// Repository classes such as BookRepository and MemberRepository handle data storage and retrieval from JSON files.
// LibraryService contains business logic such as registering members, borrowing, and returning books.

// 2. Open/Closed Principle (OCP)
// The system is designed to be open for extension but closed for modification.
// New types of users (Member, Admin) can be added by extending the User class.

// 3. Liskov Substitution Principle (LSP)
// Derived classes can replace their base classes without affecting system behavior.
// For example:
// The Member class inherits from User and can be used anywhere a User is expected.

// 4. Interface Segregation Principle (ISP)
// The system uses a generic interface IRepository<T> instead of large, complex interfaces.
// Each repository implements only the methods it needs:
// GetAll
// GetById
// Add
// Update
// Delete
// This keeps the design clean and avoids forcing classes to implement unnecessary methods.

// 5. Dependency Inversion Principle (DIP)
// High-level modules do not depend on low-level modules; both depend on abstractions.
// For example:
// ReservationService depends on IRepository<T> instead of concrete repository classes.
// This allows changing the data source (e.g., from JSON to a database) without modifying business logic.
// This improves flexibility, testability, and scalability of the system.


//Class diagram
// +-------------------+
// |       User        |
// +-------------------+
// | Id                |
// | FullName          |
// | UserName          |
// | Role              |
// +-------------------+

//           ▲
//           |
// +-------------------+
// |      Member       |
// +-------------------+
// | Email             |
// | IsActive          |
// | BorrowedBookIds   |
// +-------------------+

// +-------------------+
// |       Book        |
// +-------------------+
// | Id                |
// | Title             |
// | Author            |
// | Category          |
// | ISBN              |
// | IsAvailable       |
// +-------------------+

// +-------------------+
// |   Reservation     |
// +-------------------+
// | Id                |
// | BookId            |
// | MemberId          |
// | ReservedAt        |
// +-------------------+

// +------------------------+
// |   IRepository<T>       |
// +------------------------+
// | GetAll()               |
// | GetById()              |
// | Add()                  |
// | Update()               |
// | Delete()               |
// +------------------------+

//         ▲
//         |
// +-------------------+     +-------------------+     +------------------------+
// | BookRepository    |     | MemberRepository  |     | ReservationRepository  |
// +-------------------+     +-------------------+     +------------------------+

// +-------------------+
// |  LibraryService   |
// +-------------------+
// | RegisterMember()  |
// | AddBook()         |
// | BorrowBook()      |
// | ReturnBook()      |
// +-------------------+



using System.Xml.Linq;
using Management_Library.Application.Services;
using Management_Library.Data.Repositories;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;
using static System.Reflection.Metadata.BlobBuilder;

namespace Management_Library.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var userRepo = new UserRepository();
            var authService = new AuthService(userRepo);
            User currentUser = null;

            var libraryService = new LibraryService();
            var reportService = new ReportService();
            var borrowService = new BorrowService();
            var reservationService = new ReservationService();


            while (true)
            {
                //I prefer to login first then each member will has a permission
                Console.WriteLine("\n===== Library Menu =====");
                Console.WriteLine("1. login");
                Console.WriteLine("2. exit");

                Console.Write("Choose: ");
                var input = Console.ReadLine();

                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("❌ Invalid input, try again.");
                    continue; // 🔥 not return
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Admin: {userName: 'adminTest' , password: 'Test1234'}");
                        Console.WriteLine("Member: {userName: 'memberTest' , password: 'Test1234'}");

                        Console.Write("User Name: ");
                        var userName = Console.ReadLine();

                        Console.Write("Password: ");
                        var password = Console.ReadLine();
                        try
                        {
                            currentUser = authService.Login(userName, password);
                            Console.WriteLine($"Welcome {currentUser.Role}");
                            if (currentUser.Role == "Admin")
                                ShowAdminMenu(libraryService, reportService);
                            else
                                ShowMemberMenu(currentUser, borrowService, reservationService);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case 2:
                        return;
                }

            }
        }


        static void ShowAdminMenu(ILibraryService libraryService, IReportGenerator reportService)
        {
            while (true)
            {
                Console.WriteLine("\n===== Admin Menu =====");
                Console.WriteLine("1. Manage Books");
                Console.WriteLine("2. Manage Members");
                Console.WriteLine("3. Reports");
                Console.WriteLine("4. Exit");
                Console.Write("Choose: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("❌ Invalid input, try again.");
                    continue; // 🔥 not return
                }

                switch (choice)
                {
                    case 1: ManageBooks(libraryService); break;
                    case 2: ManageMembers(libraryService); break;
                    case 3: DisplayReports(reportService); break;
                    case 4: return;
                }
            }
        }

        #region ManageBooks
        static void ManageBooks(ILibraryService libraryService)
        {
            var listBooks = (List<Book> books) =>
            {
                books.ForEach(book => Console.WriteLine($"{book.ID}, Title: {book.Title}"));
            };


            while (true)
            {
                Console.WriteLine("\n===== Manage Books Menu =====");
                Console.WriteLine("1. Add a new book");
                Console.WriteLine("2. Update book details");
                Console.WriteLine("3. Remove a book");
                Console.WriteLine("4. View all books");
                Console.WriteLine("5. Search books by title, author, category, or ISBN");
                Console.WriteLine("6. Exit");
                Console.Write("Choose: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("❌ Invalid input, try again.");
                    continue; // 🔥 not return
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Book Title: ");
                        string title = Console.ReadLine();

                        Console.Write("Book Author: ");
                        string author = Console.ReadLine();

                        Console.Write("Book Category: ");
                        string category = Console.ReadLine();

                        Console.Write("Book ISBN: ");
                        string isbn = Console.ReadLine();

                        Console.Write("Book Publication Year: ");
                        int publicationYear = int.Parse(Console.ReadLine());
                        libraryService.AddBook(new Book(title, author, isbn, category, publicationYear));
                        Console.Write("Added the book successfully");
                        break;

                    case 2:
                        while (true)
                        {
                            Console.WriteLine("Choose Book to Update:");
                            List<Book> books = libraryService.GetAllBooks();
                            listBooks(books);

                            Console.Write("Choose: ");
                            var bookIdInput = Console.ReadLine();
                            if (!int.TryParse(bookIdInput, out int bookId))
                            {
                                Console.WriteLine("❌ Invalid input, try again.");
                                continue; // 🔥 not return
                            }

                            Book book = books.Find(b => b.ID == bookId);
                            Console.WriteLine($"Choosen Book Data is Id: {book.ID}, Title: {book.Title},Author: {book.Author} , Category: {book.Category}");

                            Console.Write("Book Title: ");
                            book.Title = Console.ReadLine();

                            Console.Write("Book Author: ");
                            book.Author = Console.ReadLine();

                            Console.Write("Book Category: ");
                            book.Category = Console.ReadLine();

                            libraryService.UpdateBook(book);
                            Console.WriteLine("Updated the book successfully");
                            break;
                        }
                        break;
                    case 3:
                        Console.WriteLine("Choose Book to Delete:");
                        List<Book> Lbooks = libraryService.GetAllBooks();
                        listBooks(Lbooks);

                        Console.Write("Choose: ");
                        var deleteBookIdInput = Console.ReadLine();
                        if (!int.TryParse(deleteBookIdInput, out int deletebookId))
                        {
                            Console.WriteLine("❌ Invalid input, try again.");
                            continue; // 🔥 not return
                        }
                        libraryService.RemoveBook(deletebookId);
                        Console.WriteLine("Deleted the book successfully");
                        break;

                    case 4:
                        Console.WriteLine("All Books");
                        libraryService.GetAllBooks().ForEach(book =>
                        Console.WriteLine($"Book: {book.ID}, Title: {book.Title},Author: {book.Author} , ISBN: {book.ISBN}")
                        );
                        break;

                    case 5:
                        Console.Write("Enter the Search Text: ");
                        String searchText = Console.ReadLine();
                        List<Book> filteredBooks = libraryService.BookSearch(searchText);

                        filteredBooks.ForEach(book =>
                            Console.WriteLine($"Book: {book.ID}, Title: {book.Title},Author: {book.Author} , ISBN: {book.ISBN}")
                        );
                        break;
                    case 6:
                        return;
                }
            }
        }
        #endregion


        #region ManageMembers
        static void ManageMembers(ILibraryService libraryService)
        {
            var listMembers = (List<Member> members) =>
            {
                members.ForEach(member => Console.WriteLine($"{member.ID}, Full Name: {member.FullName}"));
            };


            while (true)
            {
                Console.WriteLine("\n===== Manage Member Menu =====");
                Console.WriteLine("1. Register a new member");
                Console.WriteLine("2. Update member information");
                Console.WriteLine("3. Deactivate a member");
                Console.WriteLine("4. View member borrowing history");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("❌ Invalid input, try again.");
                    continue; // 🔥 not return
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Full Name: ");
                        string fullName = Console.ReadLine();

                        Console.Write("User Name: ");
                        string userName = Console.ReadLine();

                        Console.Write("Email: ");
                        string email = Console.ReadLine();

                        libraryService.RegisterMember(new Member(fullName, userName, email));
                        Console.Write("Added the member successfully");
                        break;

                    case 2:
                        while (true)
                        {
                            Console.WriteLine("Choose Member to Update:");
                            List<Member> members = libraryService.GetAllMembers();
                            listMembers(members);

                            Console.Write("Choose: ");
                            var memberIdInput = Console.ReadLine();
                            if (!int.TryParse(memberIdInput, out int memberId))
                            {
                                Console.WriteLine("❌ Invalid input, try again.");
                                continue; // 🔥 not return
                            }

                            Member member = members.Find(b => b.ID == memberId);
                            Console.WriteLine($"Choosen Member Data is Id: {member.ID}, Full Name: {member.FullName},Email: {member.Email} , Is Active: {member.IsActive}");
                            //I assumed that update fullName only as Email and userName must be unique data and to update them we need to handle multiple cases 

                            Console.Write("Full Name: ");
                            member.FullName = Console.ReadLine();
                            libraryService.UpdateMember(member);
                            Console.WriteLine("Updated the Member successfully");
                            break;
                        }
                        break;
                    case 3:
                        Console.WriteLine("Choose Member to Deactivate:");
                        List<Member> lMembers = libraryService.GetAllMembers();
                        listMembers(lMembers);

                        Console.Write("Choose: ");
                        var deactivateMemberIdInput = Console.ReadLine();
                        if (!int.TryParse(deactivateMemberIdInput, out int deactivateMemberId))
                        {
                            Console.WriteLine("❌ Invalid input, try again.");
                            continue; // 🔥 not return
                        }
                        libraryService.DeactivateMember(deactivateMemberId);
                        Console.WriteLine("Deactivated the Member successfully");
                        break;

                    case 4:
                        Console.WriteLine("Choose Member to view his borrowing history:");
                        List<Member> lBMembers = libraryService.GetAllMembers();
                        listMembers(lBMembers);

                        Console.Write("Choose: ");
                        var lBMemberIdInput = Console.ReadLine();
                        if (!int.TryParse(lBMemberIdInput, out int lBMemberId))
                        {
                            Console.WriteLine("❌ Invalid input, try again.");
                            continue; // 🔥 not return
                        }

                        libraryService.ViewMemberBorrowingHistory(lBMemberId).ForEach(b =>
                        Console.WriteLine($"Book: {b.BookName}, Member Name: {b.MemberName}, Borrow Date: {b.BorrowDate}, Due Date: {b.DueDate},Return Date: {b.ReturnDate} , Member Name: {b.MemberName}")
                        );
                        break;
                    case 5:
                        return;
                }
            }
        }
        #endregion


        #region DisplayReports
        static void DisplayReports(IReportGenerator reportService)
        {
            while (true)
            {
                Console.WriteLine("\n===== Report Menu =====");
                Console.WriteLine("1. Get Active Members");
                Console.WriteLine("2. Get Borrowed Books");
                Console.WriteLine("3. Get Over Due Books");
                Console.WriteLine("4. Get Total Collected Fines");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("❌ Invalid input, try again.");
                    continue; // 🔥 not return
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Active Members");
                        reportService.GetActiveMembers().ForEach(m => Console.WriteLine($"Full Name: {m.FullName}, Email: {m.Email}"));
                        break;
                    case 2:
                        Console.WriteLine("Borrowed Books");
                        reportService.GetBorrowedBooks().ForEach(b => Console.WriteLine($"Title: {b.Title}, Author: {b.Author}, Category: {b.Category}"));
                        break;
                    case 3:
                        Console.WriteLine("Over Due Books");
                        reportService.GetOverDueBooks().ForEach(b => Console.WriteLine($"Title: {b.Title}, Author: {b.Author}, Category: {b.Category}"));
                        break;
                    case 4:
                        Console.Write("Total Collected Fines is: ");
                        double totalFine = reportService.GetTotalCollectedFines();
                        Console.WriteLine(totalFine);
                        break;

                    case 5: return;
                }

            }

        }
        #endregion


        #region ShowMemberMenu
        static void ShowMemberMenu(User currentUser, IBorrowService borrowService, IReservationService reservationService)
        {
            var displayAvailableBooks = (List<Book> books) =>
            {
                books.ForEach(b => Console.WriteLine($"{b.ID}. Title: {b.Title}, Author: {b.Author}, Categor: {b.Category}"));

            };

            while (true)
            {
                Console.WriteLine("\n===== Member Menu =====");
                Console.WriteLine("1. Borrow Book");
                Console.WriteLine("2. Return Book");
                Console.WriteLine("3. Reserve Book");
                Console.WriteLine("4. Exit");
                Console.Write("Choose: ");
                var input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("❌ Invalid input, try again.");
                    continue; // 🔥 not return
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Choose from the available books");
                        var availableBooks = borrowService.GetAvailableBooks();
                        displayAvailableBooks(availableBooks);
                        Console.Write("Choose: ");

                        var bookIdinput = Console.ReadLine();
                        if (!int.TryParse(bookIdinput, out int bookId))
                        {
                            Console.WriteLine("❌ Invalid input, try again.");
                            continue; // 🔥 not return
                        }

                        borrowService.BorrowBook(bookId, currentUser.ID);
                        ; break;
                    case 2:
                        Console.Write("Write the book Id that you want to return: ");
                        var returnedBookIdInput = Console.ReadLine();
                        if (!int.TryParse(returnedBookIdInput, out int returnedBookId))
                        {
                            Console.WriteLine("❌ Invalid input, try again.");
                            continue; // 🔥 not return
                        }

                        borrowService.ReturnBorrowedBook(returnedBookId, currentUser.ID);
                        ; break;

                    case 3:
                        Console.WriteLine("Choose from the available books");
                        var lAvailableBooks = borrowService.GetAvailableBooks();
                        displayAvailableBooks(lAvailableBooks);
                        Console.Write("Choose: ");

                        var reserveBookIdinput = Console.ReadLine();
                        if (!int.TryParse(reserveBookIdinput, out int reserveBookId))
                        {
                            Console.WriteLine("❌ Invalid input, try again.");
                            continue; // 🔥 not return
                        }
                        reservationService.ReserveBook(reserveBookId, currentUser.ID);
                        ; break;
                    case 4: return;
                }
            }
        }
        #endregion
    }
}
