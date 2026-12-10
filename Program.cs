// CINELECT :]

using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using Spectre.Console;

class Program
{
    static List<HistoricalSale> historicalSales = new List<HistoricalSale>();
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<User> users = FileHandler.LoadUsers();

        if (users.Count == 0)
        {
            FileHandler.SaveUser(new User("admin", "admin123", "Admin", 0));
            FileHandler.SaveUser(new User("staff1", "staff123", "Staff", 1));
            FileHandler.SaveUser(new User("manager1", "manager123", "Manager", 1));
            FileHandler.SaveUser(new User("customer1", "cust123", "Customer", 1));

            users = FileHandler.LoadUsers();
        }

        if (!users.Exists(u => u.Username == "manager2"))
        {
            User manager2 = new User("manager2", "manager123", "Manager", 2);
            FileHandler.SaveUser(manager2);
            users.Add(manager2);
        }

        if (!users.Exists(u => u.Username == "staff2"))
        {
            User staff2 = new User("staff2", "staff123", "Staff", 2);
            FileHandler.SaveUser(staff2);
            users.Add(staff2);
        }

        List<Branch> branches = FileHandler.LoadBranches();

        if (branches.Count == 0)
        {
            FileHandler.SaveBranch(new Branch(1, "Cinelect Center Cebu", "Cebu City"));
            FileHandler.SaveBranch(new Branch(2, "Cinelect Central Bloc", "Cebu City"));
            branches = FileHandler.LoadBranches();
        }

        if (!branches.Exists(b => b.BranchID == 2))
        {
            FileHandler.SaveBranch(new Branch(2, "Cinelect Central Bloc", "Cebu City"));
            branches = FileHandler.LoadBranches();
        }

        Movie[] movies = FileHandler.LoadMovies();

        Screening[] screenings = FileHandler.LoadScreenings(movies);

        List<Reservation> reservations = FileHandler.LoadReservations(screenings);

        historicalSales = FileHandler.LoadHistoricalSales();

        int nextBookingID = 1001;

        foreach (Reservation reservation in reservations)
        {
            if (reservation.BookingID >= nextBookingID)
            {
                nextBookingID = reservation.BookingID + 1;
            }
        }

        while (true)
        {
            User currentUser;

            if (!Login(users, out currentUser))
            {
                continue;
            }

            switch (currentUser.Role)
            {
                case "Admin":
                    AdminMenu(ref movies, ref screenings, reservations, users);
                    break;

                case "Manager":
                    ManagerMenu(
                        movies,
                        screenings,
                        reservations,
                        currentUser.BranchID,
                        users
                    );
                    break;

                case "Staff":
                    StaffMenu(
                        movies,
                        screenings,
                        reservations,
                        currentUser.BranchID,
                        ref nextBookingID,
                        currentUser.Username
                    );
                    break;

                case "Customer":
                    CustomerMenu(
                        movies,
                        screenings,
                        reservations,
                        currentUser,
                        ref nextBookingID,
                        branches
                    );
                    break;

                default:
                    Console.WriteLine("Invalid user role.");
                    Pause();
                    break;
            }
        }

    }

    static bool Login(List<User> users, out User loggedInUser)
    {
        while (true)
        {
            Console.Clear();

            var menuText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
                "[bold #D4AF65]WELCOME[/]\n\n" +
                "[#E8D9C0][[1]]   Login[/]\n" +
                "[#E8D9C0][[2]]   Create Customer Account[/]\n" +
                "[#E8D9C0][[3]]   Exit[/]"
            );

            var menuPanel = new Panel(menuText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(menuPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Console.Clear();

                var loginText = new Markup(
                    "[bold #D4AF65]★ CINELECT LOGIN ★[/]\n\n" +
                    "[#E8D9C0]Please enter your credentials.[/]"
                );

                var loginPanel = new Panel(loginText)
                {
                    Border = BoxBorder.Rounded,
                    BorderStyle = new Style(Color.Grey),
                    Padding = new Padding(4, 2),
                    Expand = false
                };

                AnsiConsole.Write(
                    new Align(loginPanel, HorizontalAlignment.Center)
                );

                Console.WriteLine();
                Console.Write("Username: ");
                string username = Console.ReadLine() ?? "";

                Console.Write("Password: ");
                string password = Console.ReadLine() ?? "";

                foreach (User user in users)
                {
                    if (user.Username == username &&
                        user.Password == password)
                    {
                        loggedInUser = user;

                        AnsiConsole.MarkupLine(
                            "\n[bold #D4AF65]Login successful![/]");

                        AnsiConsole.MarkupLine(
                            "[#E8D9C0]Welcome, " +
                            Markup.Escape(user.Username) + "[/]");

                        AnsiConsole.MarkupLine(
                            "[#E8D9C0]Role: " +
                            Markup.Escape(user.Role) + "[/]");

                        Pause();
                        return true;
                    }
                }

                AnsiConsole.MarkupLine(
                    "\n[bold red]Invalid username or password.[/]");

                Pause();
            }
            else if (choice == "2")
            {
                RegisterCustomer(users);
            }
            else if (choice == "3")
            {
                AnsiConsole.MarkupLine(
                    "\n[bold #D4AF65]Thank you for using CINELECT![/]");

                Environment.Exit(0);
            }
            else
            {
                AnsiConsole.MarkupLine(
                    "\n[bold red]Invalid choice.[/]");

                Pause();
            }
        }
    }

    static void RegisterCustomer(List<User> users)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ CREATE CUSTOMER ACCOUNT ★[/]\n\n" +
            "[#E8D9C0]Register an account to start booking movie tickets.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #E8D9C0]CUSTOMER ACCOUNT DETAILS[/]"
        );

        Console.WriteLine(new string('-', 72));

        AnsiConsole.Markup("[#E8D9C0]Enter Username: [/]");
        string username = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Username cannot be empty.[/]"
            );
            Pause();
            return;
        }

        if (users.Exists(u => u.Username.Equals(
            username, StringComparison.OrdinalIgnoreCase)))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Username already exists.[/]"
            );
            Pause();
            return;
        }

        AnsiConsole.Markup("[#E8D9C0]Enter Password: [/]");
        string password = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(password))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Password cannot be empty.[/]"
            );
            Pause();
            return;
        }

        AnsiConsole.Markup("[#E8D9C0]Confirm Password: [/]");
        string confirmPassword = Console.ReadLine() ?? "";

        if (password != confirmPassword)
        {
            AnsiConsole.MarkupLine(
                "\n[red]Passwords do not match.[/]"
            );
            Pause();
            return;
        }

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #E8D9C0]SELECT YOUR BRANCH[/]"
        );

        Console.WriteLine(new string('-', 72));

        AnsiConsole.MarkupLine(
            "[#D4AF65][[1]][/] [#E8D9C0]Cinelect Center Cebu[/]"
        );

        AnsiConsole.MarkupLine(
            "[#D4AF65][[2]][/] [#E8D9C0]Cinelect Central Bloc[/]"
        );

        Console.WriteLine();

        AnsiConsole.Markup("[#E8D9C0]Enter Choice: [/]");
        string branchInput = Console.ReadLine() ?? "";

        if (!int.TryParse(branchInput, out int branchID) ||
            (branchID != 1 && branchID != 2))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Invalid branch selection.[/]"
            );
            Pause();
            return;
        }

        User newUser = new User(
            username, password, "Customer", branchID
        );

        FileHandler.SaveUser(newUser);
        users.Add(newUser);

        string branchName = branchID == 1
            ? "Cinelect Center Cebu"
            : "Cinelect Central Bloc";

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ ACCOUNT CREATED SUCCESSFULLY! ★[/]"
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Username:[/] " +
            "[bold #D4AF65]" + Markup.Escape(username) + "[/]"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Role:[/] [bold #D4AF65]Customer[/]"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Branch:[/] " +
            "[bold #D4AF65]" + Markup.Escape(branchName) + "[/]"
        );

        Pause();
    }

    static void CreateManagerAccount(List<User> users)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ CREATE BRANCH MANAGER ★[/]\n\n" +
            "[#E8D9C0]Create an account for a new branch manager.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        Console.WriteLine("MANAGER ACCOUNT DETAILS");
        Console.WriteLine(new string('-', 60));

        Console.Write("Enter Username: ");
        string username = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("\nUsername cannot be empty.");
            Pause();
            return;
        }

        if (users.Exists(u => u.Username.Equals(username,
            StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("\nUsername already exists.");
            Pause();
            return;
        }

        Console.Write("Enter Password: ");
        string password = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("\nPassword cannot be empty.");
            Pause();
            return;
        }

        Console.Write("Confirm Password: ");
        string confirmPassword = Console.ReadLine() ?? "";

        if (password != confirmPassword)
        {
            Console.WriteLine("\nPasswords do not match.");
            Pause();
            return;
        }

        Console.WriteLine();
        Console.WriteLine("ASSIGN CINEMA BRANCH");
        Console.WriteLine(new string('-', 60));

        Console.WriteLine("[1] Cinelect Center Cebu");
        Console.WriteLine("[2] Cinelect Central Bloc");
        Console.Write("\nChoice: ");

        string branchInput = Console.ReadLine() ?? "";

        if (!int.TryParse(branchInput, out int branchID) ||
            (branchID != 1 && branchID != 2))
        {
            Console.WriteLine("\nInvalid branch selection.");
            Pause();
            return;
        }

        User newManager = new User(username, password, "Manager", branchID);

        FileHandler.SaveUser(newManager);
        users.Add(newManager);

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ BRANCH MANAGER ACCOUNT CREATED! ★[/]");

        Console.WriteLine("Username: " + username);
        Console.WriteLine("Role: Manager");
        Console.WriteLine("Branch: " +
            (branchID == 1 ? "Cinelect Center Cebu" : "Cinelect Central Bloc"));

        Console.WriteLine(new string('-', 60));

        Pause();
    }

    static void CreateStaffAccount(List<User> users, int branchID)
    {
        Console.Clear();

        string branchName = branchID == 1
            ? "Cinelect Center Cebu"
            : "Cinelect Central Bloc";

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ CREATE STAFF / CASHIER ★[/]\n\n" +
            "[#E8D9C0]Create an account for a new staff member.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #E8D9C0]STAFF ACCOUNT DETAILS[/]"
        );

        Console.WriteLine(new string('-', 72));

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Assigned Branch:[/] [bold #D4AF65]" +
            Markup.Escape(branchName) + "[/]"
        );

        Console.WriteLine();

        AnsiConsole.Markup("[#E8D9C0]Enter Username: [/]");
        string username = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Username cannot be empty.[/]"
            );
            Pause();
            return;
        }

        if (users.Exists(u => u.Username.Equals(
            username, StringComparison.OrdinalIgnoreCase)))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Username already exists.[/]"
            );
            Pause();
            return;
        }

        AnsiConsole.Markup("[#E8D9C0]Enter Password: [/]");
        string password = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(password))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Password cannot be empty.[/]"
            );
            Pause();
            return;
        }

        AnsiConsole.Markup("[#E8D9C0]Confirm Password: [/]");
        string confirmPassword = Console.ReadLine() ?? "";

        if (password != confirmPassword)
        {
            AnsiConsole.MarkupLine(
                "\n[red]Passwords do not match.[/]"
            );
            Pause();
            return;
        }

        User newStaff = new User(
            username, password, "Staff", branchID
        );

        FileHandler.SaveUser(newStaff);
        users.Add(newStaff);

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ STAFF ACCOUNT CREATED SUCCESSFULLY! ★[/]"
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Username:[/] " +
            "[bold #D4AF65]" + Markup.Escape(username) + "[/]"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Role:[/] [bold #D4AF65]Staff / Cashier[/]"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Branch:[/] " +
            "[bold #D4AF65]" + Markup.Escape(branchName) + "[/]"
        );

        Pause();
    }

    static void AdminDashboard(
    Movie[] movies,
    Screening[] screenings,
    List<Reservation> reservations)
    {
        Console.Clear();

        int totalMovies = movies.Length;
        int totalScreenings = screenings.Length;
        int totalReservations = reservations.Count;

        int paidReservations = reservations.Count(
            r => r.PaymentStatus == "Paid");

        int pendingReservations = reservations.Count(
            r => r.PaymentStatus == "Pending");

        decimal totalRevenue = reservations
            .Where(r => r.PaymentStatus == "Paid")
            .Sum(r => r.Price);

        Console.WriteLine("==================================");
        Console.WriteLine("         CINELECT DASHBOARD");
        Console.WriteLine("==================================");
        Console.WriteLine();

        Console.WriteLine("MOVIE & SCREENING OVERVIEW");
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Total Movies       : {totalMovies}");
        Console.WriteLine($"Total Screenings   : {totalScreenings}");
        Console.WriteLine();

        Console.WriteLine("RESERVATION OVERVIEW");
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Total Reservations : {totalReservations}");
        Console.WriteLine($"Paid Reservations  : {paidReservations}");
        Console.WriteLine($"Pending Payments   : {pendingReservations}");
        Console.WriteLine();

        Console.WriteLine("FINANCIAL OVERVIEW");
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Total Revenue      : PHP {totalRevenue:N2}");
        Console.WriteLine();

        Console.WriteLine("==================================");
        Console.WriteLine("Press any key to return...");
        Console.ReadKey();
    }

    static void AdminMenu(ref Movie[] movies, ref Screening[] screenings,
                          List<Reservation> reservations,
                          List<User> users)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            var content = new Panel(
                new Markup(
                    "[bold #D4AF65]★ CINELECT ★[/]\n" +
                    "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
                    "[#D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n\n" +
                    "[bold #D4AF65]ADMIN PANEL[/]\n" +
                    "[#E8D9C0]Welcome, Administrator![/]\n\n" +

                    "[bold #D4AF65]SYSTEM MANAGEMENT[/]\n\n" +
                    "[#E8D9C0][[1]][/]   Admin Dashboard\n" +
                    "[#E8D9C0][[2]][/]   View Movies\n" +
                    "[#E8D9C0][[3]][/]   View Screenings\n" +
                    "[#E8D9C0][[4]][/]   View All Reservations\n" +
                    "[#E8D9C0][[5]][/]   View Sales Reports\n" +
                    "[#E8D9C0][[6]][/]   View 3-Year Sales Chart\n" +
                    "[#E8D9C0][[7]][/]   Create Branch Manager Account\n" +
                    "[#E8D9C0][[8]][/]   Manage Movies\n" +
                    "[#E8D9C0][[9]][/]   Manage Screenings\n\n" +

                    "[#D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n" +
                    "[#E8D9C0][[10]][/]  Logout"
                ))
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2)
            };

            AnsiConsole.Write(
                new Align(
                    content,
                    HorizontalAlignment.Center,
                    VerticalAlignment.Middle
                )
            );

            Console.WriteLine();
            Console.Write("                         Enter choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AdminDashboard(movies, screenings, reservations);
                    break;

                case "2":
                    BrowseMovies(movies);
                    break;

                case "3":
                    BrowseScreenings(screenings);
                    break;

                case "4":
                    ViewAllReservations(reservations);
                    break;

                case "5":
                    SalesReportMenu(reservations, null);
                    break;

                case "6":
                    DemoSalesChart(reservations);
                    DemoBranchSalesChart(reservations);

                    Console.WriteLine();
                    AnsiConsole.MarkupLine("[grey]Data source: historical_sales.txt[/]");
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return...");
                    Console.ReadKey();
                    break;

                case "7":
                    CreateManagerAccount(users);
                    break;

                case "8":
                    MovieManagementMenu(ref movies, screenings, reservations);
                    break;

                case "9":
                    ManageScreenings(ref screenings, movies, reservations);
                    break;

                case "10":
                    running = false;
                    break;

                default:
                    AnsiConsole.MarkupLine("[bold red]Invalid choice.[/]");
                    Pause();
                    break;
            }
        }
    }

    static void MovieManagementMenu(
        ref Movie[] movies,
        Screening[] screenings,
        List<Reservation> reservations)
    {
        while (true)
        {
            Console.Clear();

            var menuText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
                "[bold #D4AF65]★ MOVIE MANAGEMENT ★[/]\n\n" +
                "[#E8D9C0]Manage the movies available in your cinemas.[/]\n\n" +
                "[#E8D9C0][[1]]   Add Movie[/]\n" +
                "[#E8D9C0][[2]]   Edit Movie[/]\n" +
                "[#E8D9C0][[3]]   Remove Movie[/]\n\n" +
                "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n" +
                "[#E8D9C0][[4]]   Back[/]"
            );

            var menuPanel = new Panel(menuText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(menuPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();
            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddMovie(ref movies);
                    break;

                case "2":
                    EditMovie(ref movies);
                    break;

                case "3":
                    RemoveMovie(ref movies, screenings, reservations);
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("\nInvalid choice!");
                    Pause();
                    break;
            }
        }
    }

    static void AddMovie(ref Movie[] movies)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ ADD NEW MOVIE ★[/]\n\n" +
            "[#E8D9C0]Enter the details of the movie you want to add.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();
        Console.WriteLine("MOVIE INFORMATION");
        Console.WriteLine(new string('-', 60));

        Console.Write("Enter Movie Title: ");
        string title = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("\nMovie title cannot be empty.");
            Pause();
            return;
        }

        Console.Write("Enter Genre: ");
        string genre = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(genre))
        {
            Console.WriteLine("\nGenre cannot be empty.");
            Pause();
            return;
        }

        Console.Write("Enter Duration (minutes): ");

        if (!int.TryParse(Console.ReadLine(), out int duration) ||
            duration <= 0)
        {
            Console.WriteLine("\nInvalid duration!");
            Pause();
            return;
        }

        Console.Write("Enter Ticket Price (PHP): ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price) ||
            price <= 0)
        {
            Console.WriteLine("\nInvalid price!");
            Pause();
            return;
        }

        Movie newMovie = new Movie(title, genre, duration, price);

        Array.Resize(ref movies, movies.Length + 1);
        movies[movies.Length - 1] = newMovie;

        FileHandler.SaveMovies(movies);

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ MOVIE ADDED SUCCESSFULLY! ★[/]");

        Console.WriteLine("Movie Title: " + title);
        Console.WriteLine("Genre: " + genre);
        Console.WriteLine("Duration: " + duration + " minutes");
        Console.WriteLine("Ticket Price: PHP " + price.ToString("F2"));

        Console.WriteLine(new string('-', 60));
        Console.WriteLine("The movie has been saved to movies.txt.");

        Pause();
    }
    static void EditMovie(ref Movie[] movies)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ EDIT MOVIE ★[/]\n\n" +
            "[#E8D9C0]Select a movie to update its information.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        if (movies.Length == 0)
        {
            Console.WriteLine("No movies available.");
            Pause();
            return;
        }

        Console.WriteLine("AVAILABLE MOVIES");
        Console.WriteLine(new string('-', 60));

        for (int i = 0; i < movies.Length; i++)
        {
            Console.WriteLine($"[{i + 1}] {movies[i].Title}");
        }

        Console.WriteLine(new string('-', 60));

        Console.Write("\nSelect movie number to edit: ");

        if (!int.TryParse(Console.ReadLine(), out int choice) ||
            choice < 1 || choice > movies.Length)
        {
            Console.WriteLine("\nInvalid selection!");
            Pause();
            return;
        }

        Movie selectedMovie = movies[choice - 1];

        Console.Clear();

        var editText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ MOVIE INFORMATION ★[/]\n\n" +
            "[#E8D9C0]Leave a field blank to keep its current value.[/]"
        );

        var editPanel = new Panel(editText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(editPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        Console.WriteLine("CURRENT MOVIE DETAILS");
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("Title: " + selectedMovie.Title);
        Console.WriteLine("Genre: " + selectedMovie.Genre);
        Console.WriteLine("Duration: " + selectedMovie.Duration + " minutes");
        Console.WriteLine("Ticket Price: PHP " + selectedMovie.Price.ToString("F2"));
        Console.WriteLine(new string('-', 60));

        Console.WriteLine("\nENTER NEW DETAILS");

        Console.Write("New Title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("New Genre: ");
        string genre = Console.ReadLine() ?? "";

        Console.Write("New Duration (minutes): ");
        string durationInput = Console.ReadLine() ?? "";

        Console.Write("New Price (PHP): ");
        string priceInput = Console.ReadLine() ?? "";

        if (!string.IsNullOrWhiteSpace(title))
            selectedMovie.Title = title.Trim();

        if (!string.IsNullOrWhiteSpace(genre))
            selectedMovie.Genre = genre.Trim();

        if (!string.IsNullOrWhiteSpace(durationInput))
        {
            if (!int.TryParse(durationInput, out int duration) ||
                duration <= 0)
            {
                Console.WriteLine("\nInvalid duration!");
                Pause();
                return;
            }

            selectedMovie.Duration = duration;
        }

        if (!string.IsNullOrWhiteSpace(priceInput))
        {
            if (!decimal.TryParse(priceInput, out decimal price) ||
                price <= 0)
            {
                Console.WriteLine("\nInvalid price!");
                Pause();
                return;
            }

            selectedMovie.Price = price;
        }

        FileHandler.SaveMovies(movies);

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ MOVIE UPDATED SUCCESSFULLY! ★[/]");

        Console.WriteLine("Updated Movie Details:");
        Console.WriteLine("Title: " + selectedMovie.Title);
        Console.WriteLine("Genre: " + selectedMovie.Genre);
        Console.WriteLine("Duration: " + selectedMovie.Duration + " minutes");
        Console.WriteLine("Ticket Price: PHP " + selectedMovie.Price.ToString("F2"));

        Console.WriteLine(new string('-', 60));

        Pause();
    }

    static void RemoveMovie(
        ref Movie[] movies,
        Screening[] screenings,
        List<Reservation> reservations)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ REMOVE MOVIE ★[/]\n\n" +
            "[#E8D9C0]Select a movie you wish to remove.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        if (movies.Length == 0)
        {
            Console.WriteLine("No movies available.");
            Pause();
            return;
        }

        Console.WriteLine("AVAILABLE MOVIES");
        Console.WriteLine(new string('-', 60));

        for (int i = 0; i < movies.Length; i++)
        {
            Console.WriteLine($"[{i + 1}] {movies[i].Title}");
        }

        Console.WriteLine(new string('-', 60));

        Console.Write("\nSelect movie number to remove: ");

        if (!int.TryParse(Console.ReadLine(), out int choice) ||
            choice < 1 || choice > movies.Length)
        {
            Console.WriteLine("\nInvalid selection!");
            Pause();
            return;
        }

        Movie selectedMovie = movies[choice - 1];

        foreach (Screening screening in screenings)
        {
            if (screening.Movie == selectedMovie)
            {
                Console.WriteLine("\nThis movie cannot be removed!");
                Console.WriteLine("It still has scheduled screenings.");
                Pause();
                return;
            }
        }

        foreach (Reservation reservation in reservations)
        {
            if (reservation.Screening.Movie == selectedMovie)
            {
                Console.WriteLine("\nThis movie cannot be removed!");
                Console.WriteLine("It has existing reservation records.");
                Pause();
                return;
            }
        }

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("SELECTED MOVIE");
        Console.WriteLine("Title: " + selectedMovie.Title);
        Console.WriteLine("Genre: " + selectedMovie.Genre);
        Console.WriteLine("Duration: " + selectedMovie.Duration + " minutes");
        Console.WriteLine("Ticket Price: PHP " + selectedMovie.Price.ToString("F2"));
        Console.WriteLine(new string('-', 60));

        Console.Write(
            "\nAre you sure you want to remove this movie? (Y/N): ");

        string confirmation = (Console.ReadLine() ?? "").Trim();

        if (!confirmation.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nRemoval cancelled.");
            Pause();
            return;
        }

        List<Movie> updatedMovies = movies.ToList();
        updatedMovies.RemoveAt(choice - 1);

        movies = updatedMovies.ToArray();

        FileHandler.SaveMovies(movies);

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ MOVIE REMOVED SUCCESSFULLY! ★[/]");

        Console.WriteLine("Removed Movie: " + selectedMovie.Title);

        Console.WriteLine(new string('-', 60));

        Pause();
    }

    static void ManageScreenings(
        ref Screening[] screenings,
        Movie[] movies,
        List<Reservation> reservations)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            var menuText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
                "[bold #D4AF65]★ SCREENING MANAGEMENT ★[/]\n\n" +
                "[#E8D9C0]Manage movie schedules across cinema branches.[/]"
            );

            var menuPanel = new Panel(menuText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(menuPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();

            Console.WriteLine("[1] Add Screening");
            Console.WriteLine("[2] View Screenings");
            Console.WriteLine("[3] Remove Screening");
            Console.WriteLine("[4] Return to Admin Menu");

            Console.WriteLine();
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddScreening(ref screenings, movies);
                    break;

                case "2":
                    BrowseScreenings(screenings);
                    break;

                case "3":
                    RemoveScreening(ref screenings, reservations);
                    break;

                case "4":
                    running = false;
                    break;

                default:
                    Console.WriteLine("\nInvalid choice.");
                    Pause();
                    break;
            }
        }
    }

    static bool HasScheduleConflict(
    Screening[] screenings,
    int branchID,
    int cinemaRoom,
    DateTime newStart,
    DateTime newEnd)
    {
        foreach (Screening screening in screenings)
        {
            if (screening.BranchID == branchID &&
                screening.CinemaRoom == cinemaRoom)
            {
                if (DateTime.TryParse(
                    screening.Date + " " + screening.Time,
                    out DateTime existingStart))
                {
                    DateTime existingEnd = existingStart.AddMinutes(
                        screening.Movie.Duration
                    );

                    if (newStart < existingEnd &&
                        existingStart < newEnd)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    static void AddScreening(ref Screening[] screenings, Movie[] movies)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ ADD SCREENING ★[/]\n\n" +
            "[#E8D9C0]Schedule a movie at a selected branch and cinema room.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        if (movies.Length == 0)
        {
            Console.WriteLine("No movies available. Please add a movie first.");
            Pause();
            return;
        }

        Console.WriteLine("AVAILABLE MOVIES");
        Console.WriteLine(new string('-', 60));

        for (int i = 0; i < movies.Length; i++)
        {
            Console.WriteLine(
                $"[{i + 1}] {movies[i].Title} - PHP {movies[i].Price:F2}");
        }

        Console.WriteLine(new string('-', 60));

        Console.Write("\nSelect Movie: ");

        if (!int.TryParse(Console.ReadLine(), out int movieChoice) ||
            movieChoice < 1 || movieChoice > movies.Length)
        {
            Console.WriteLine("\nInvalid movie selection.");
            Pause();
            return;
        }

        Movie selectedMovie = movies[movieChoice - 1];

        Console.WriteLine();

        Console.WriteLine("AVAILABLE BRANCHES");
        Console.WriteLine("[1] Cinelect Center Cebu");
        Console.WriteLine("[2] Cinelect Central Bloc");

        Console.Write("\nSelect Branch: ");

        if (!int.TryParse(Console.ReadLine(), out int branchID) ||
            branchID < 1 || branchID > 2)
        {
            Console.WriteLine("\nInvalid branch selection.");
            Pause();
            return;
        }

        string branchName = branchID == 1
            ? "Cinelect Center Cebu"
            : "Cinelect Central Bloc";

        Console.WriteLine();

        Console.Write("Enter Cinema Room (1-3): ");

        if (!int.TryParse(Console.ReadLine(), out int cinemaRoom) ||
            cinemaRoom < 1 || cinemaRoom > 3)
        {
            Console.WriteLine("\nInvalid cinema room.");
            Pause();
            return;
        }

        Console.WriteLine();

        Console.Write("Enter Screening Date (yyyy-MM-dd): ");

        string dateInput = Console.ReadLine() ?? "";

        if (!DateTime.TryParseExact(
            dateInput,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime screeningDate))
        {
            Console.WriteLine("\nInvalid date format.");
            Pause();
            return;
        }

        Console.WriteLine();

        Console.Write("Enter Screening Time (e.g., 7:00 PM): ");

        string timeInput = Console.ReadLine() ?? "";

        if (!DateTime.TryParse(timeInput, out DateTime screeningTime))
        {
            Console.WriteLine("\nInvalid time.");
            Pause();
            return;
        }

        if (screeningDate.Date < DateTime.Today)
        {
            Console.WriteLine("\nYou cannot schedule a screening in the past.");
            Pause();
            return;
        }

        if (screeningDate.Date == DateTime.Today &&
            screeningTime.TimeOfDay <= DateTime.Now.TimeOfDay)
        {
            Console.WriteLine("\nYou cannot schedule a screening at a past time today.");
            Pause();
            return;
        }

        string formattedDate = screeningDate.ToString("yyyy-MM-dd");
        string formattedTime = screeningTime.ToString("hh:mm tt");

        DateTime newStart = screeningDate.Date.Add(
            screeningTime.TimeOfDay
        );

        DateTime newEnd = newStart.AddMinutes(
            selectedMovie.Duration
        );

        if (HasScheduleConflict(
            screenings,
            branchID,
            cinemaRoom,
            newStart,
            newEnd))
        {
            Console.WriteLine("\nSchedule conflict detected!");
            Console.WriteLine("Another movie is scheduled in this room during that time.");
            Pause();
            return;
        }

        int nextScreeningID = 1;

        foreach (Screening screening in screenings)
        {
            if (screening.ScreeningID >= nextScreeningID)
            {
                nextScreeningID = screening.ScreeningID + 1;
            }
        }

        Screening newScreening = new Screening(
            nextScreeningID,
            selectedMovie,
            formattedDate,
            formattedTime,
            cinemaRoom,
            branchID
        );

        Array.Resize(ref screenings, screenings.Length + 1);
        screenings[screenings.Length - 1] = newScreening;

        FileHandler.SaveScreenings(screenings);

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ SCREENING ADDED SUCCESSFULLY! ★[/]");

        Console.WriteLine("Screening ID: " + newScreening.ScreeningID);
        Console.WriteLine("Movie: " + newScreening.Movie.Title);
        Console.WriteLine("Date: " + newScreening.Date);
        Console.WriteLine("Time: " + newScreening.Time);
        Console.WriteLine("Cinema Room: " + newScreening.CinemaRoom);
        Console.WriteLine("Branch: " + branchName);

        Console.WriteLine(new string('-', 60));

        Pause();
    }

    static void RemoveScreening(
        ref Screening[] screenings,
        List<Reservation> reservations)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ REMOVE SCREENING ★[/]\n\n" +
            "[#E8D9C0]Select a screening schedule you wish to remove.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        if (screenings.Length == 0)
        {
            Console.WriteLine("No screenings available.");
            Pause();
            return;
        }

        Console.WriteLine("[bold #D4AF65]SCREENING SCHEDULE[/]");
        Console.WriteLine(new string('-', 133));

        Console.WriteLine(
            "{0,-6} {1,-50} {2,-13} {3,-13} {4,-9} {5,-22} {6,-12}",
            "ID", "Movie Title", "Date", "Time", "Room", "Branch", "Status"
        );

        Console.WriteLine(new string('-', 133));

        foreach (Screening screening in screenings)
        {
            string branchName = screening.BranchID == 1
                ? "Center Cebu"
                : screening.BranchID == 2
                    ? "Central Bloc"
                    : "Unknown";

            string movieTitle = screening.Movie.Title;

            if (movieTitle.Length > 47)
                movieTitle = movieTitle.Substring(0, 44) + "...";

            Console.WriteLine(
                "{0,-6} {1,-50} {2,-13} {3,-13} {4,-9} {5,-22} {6,-12}",
                screening.ScreeningID,
                movieTitle,
                screening.Date,
                screening.Time,
                screening.CinemaRoom,
                branchName,
                screening.GetScreeningStatus()
            );
        }

        Console.WriteLine(new string('-', 133));

        Console.Write("\nEnter Screening ID to remove: ");

        if (!int.TryParse(Console.ReadLine(), out int screeningID))
        {
            Console.WriteLine("\nInvalid Screening ID.");
            Pause();
            return;
        }

        int index = -1;

        for (int i = 0; i < screenings.Length; i++)
        {
            if (screenings[i].ScreeningID == screeningID)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine("\nScreening not found.");
            Pause();
            return;
        }

        Screening selectedScreening = screenings[index];

        foreach (Reservation reservation in reservations)
        {
            if (reservation.Screening.ScreeningID == screeningID)
            {
                Console.WriteLine(
                    "\nThis screening has existing reservations and cannot be removed."
                );

                Pause();
                return;
            }
        }

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("SELECTED SCREENING");
        Console.WriteLine("Movie: " + selectedScreening.Movie.Title);
        Console.WriteLine("Date: " + selectedScreening.Date);
        Console.WriteLine("Time: " + selectedScreening.Time);
        Console.WriteLine("Cinema Room: " + selectedScreening.CinemaRoom);
        Console.WriteLine("Screening ID: " + selectedScreening.ScreeningID);
        Console.WriteLine(new string('-', 60));

        Console.Write("\nConfirm removal? (Y/N): ");

        string confirmation = (Console.ReadLine() ?? "").Trim();

        if (!confirmation.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nRemoval cancelled.");
            Pause();
            return;
        }

        for (int i = index; i < screenings.Length - 1; i++)
        {
            screenings[i] = screenings[i + 1];
        }

        Array.Resize(ref screenings, screenings.Length - 1);

        FileHandler.SaveScreenings(screenings);

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ SCREENING REMOVED SUCCESSFULLY! ★[/]");

        Console.WriteLine("Removed Screening ID: " + screeningID);

        Console.WriteLine(new string('-', 60));

        Pause();
    }

    static void BranchManagerDashboard(
        Screening[] screenings,
        List<Reservation> reservations,
        int branchID,
        string branchName)
    {
        Console.Clear();

        // Get only this branch's records
        Screening[] branchScreenings =
            GetBranchScreenings(screenings, branchID);

        List<Reservation> branchReservations =
            GetBranchReservations(reservations, branchID);

        int totalScreenings = branchScreenings.Length;

        int totalReservations = branchReservations.Count;

        int paidReservations = branchReservations.Count(
            r => r.PaymentStatus == "Paid");

        int pendingReservations = branchReservations.Count(
            r => r.PaymentStatus == "Pending");

        decimal totalRevenue = branchReservations
            .Where(r => r.PaymentStatus == "Paid")
            .Sum(r => r.Price);

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ BRANCH MANAGER DASHBOARD ★[/]\n\n" +
            "[#E8D9C0]Overview of your branch's screening, reservation, and revenue records.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine("[bold #D4AF65]BRANCH INFORMATION[/]");
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("Assigned Branch: " + branchName);
        Console.WriteLine();

        AnsiConsole.MarkupLine("[bold #D4AF65]SCREENING OVERVIEW[/]");
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("Total Screenings       : " + totalScreenings);
        Console.WriteLine();

        AnsiConsole.MarkupLine("[bold #D4AF65]RESERVATION OVERVIEW[/]");
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("Total Reservations     : " + totalReservations);
        Console.WriteLine("Paid Reservations      : " + paidReservations);
        Console.WriteLine("Pending Payments       : " + pendingReservations);
        Console.WriteLine();

        AnsiConsole.MarkupLine("[bold #D4AF65]FINANCIAL OVERVIEW[/]");
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("Branch Revenue         : PHP " + totalRevenue.ToString("N2"));

        Console.WriteLine();
        Console.WriteLine(new string('-', 60));
        Console.WriteLine("Press any key to return...");
        Console.ReadKey();
    }

    static void ManagerMenu(Movie[] movies, Screening[] screenings,
                            List<Reservation> reservations, int branchID,
                            List<User> users)
    {
        string branchName;

        if (branchID == 1)
            branchName = "Cinelect Center Cebu";
        else if (branchID == 2)
            branchName = "Cinelect Central Bloc";
        else
            branchName = "Unknown Branch";

        bool running = true;

        while (running)
        {
            Console.Clear();

            var menuText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
                "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n\n" +
                "[bold #D4AF65]BRANCH MANAGER PANEL[/]\n" +
                "[#E8D9C0]Assigned Branch: " +
                Markup.Escape(branchName) + "[/]\n\n" +
                "[bold #D4AF65]BRANCH MANAGEMENT[/]\n\n" +
                "[#E8D9C0][[1]]   Branch Dashboard[/]\n" +
                "[#E8D9C0][[2]]   View Movies[/]\n" +
                "[#E8D9C0][[3]]   View Screenings[/]\n" +
                "[#E8D9C0][[4]]   View Branch Reservations[/]\n" +
                "[#E8D9C0][[5]]   View Sales Reports[/]\n" +
                "[#E8D9C0][[6]]   Create Staff/Cashier Account[/]\n\n" +
                "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n" +
                "[#E8D9C0][[7]]   Logout[/]"
            );

            var menuPanel = new Panel(menuText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(menuPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    BranchManagerDashboard(
                        screenings,
                        reservations,
                        branchID,
                        branchName
                    );
                    break;

                case "2":
                    BrowseMovies(movies);
                    break;

                case "3":
                    BrowseScreenings(
                        GetBranchScreenings(screenings, branchID));
                    break;

                case "4":
                    ViewReservations(
                        GetBranchReservations(reservations, branchID), branchName);
                    break;

                case "5":
                    SalesReportMenu(
                        GetBranchReservations(reservations, branchID),
                        branchID
                    );
                    break;

                case "6":
                    CreateStaffAccount(users, branchID);
                    break;

                case "7":
                    running = false;
                    break;

                default:
                    AnsiConsole.MarkupLine("[bold red]Invalid choice.[/]");
                    Pause();
                    break;
            }
        }
    }

    static void StaffMenu(Movie[] movies, Screening[] screenings,
                          List<Reservation> reservations,
                          int branchID, ref int nextBookingID,
                          string staffUsername)
    {
        string branchName;

        if (branchID == 1)
            branchName = "Cinelect Center Cebu";
        else if (branchID == 2)
            branchName = "Cinelect Central Bloc";
        else
            branchName = "Unknown Branch";

        bool running = true;

        while (running)
        {
            Console.Clear();

            // STAFF / CASHIER MENU
            var menuText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
                "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n\n" +
                "[bold #D4AF65]STAFF / CASHIER PANEL[/]\n" +
                "[#E8D9C0]Assigned Branch: " +
                Markup.Escape(branchName) + "[/]\n\n" +
                "[bold #D4AF65]CINEMA OPERATIONS[/]\n\n" +
                "[#E8D9C0][[1]]   View Movies[/]\n" +
                "[#E8D9C0][[2]]   View Screenings[/]\n" +
                "[#E8D9C0][[3]]   Process Reservation[/]\n" +
                "[#E8D9C0][[4]]   View Reservations[/]\n" +
                "[#E8D9C0][[5]]   Process Walk-in Payment[/]\n\n" +
                "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n" +
                "[#E8D9C0][[6]]   Logout[/]"
            );

            var menuPanel = new Panel(menuText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(menuPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    BrowseMovies(movies);
                    break;

                case "2":
                    BrowseScreenings(
                        GetBranchScreenings(screenings, branchID));
                    break;

                case "3":
                    ReserveTickets(
                        GetBranchScreenings(screenings, branchID),
                        reservations,
                        ref nextBookingID,
                        "",
                        true,
                        staffUsername
                    );
                    break;

                case "4":
                    ViewReservations(
                        GetBranchReservations(reservations, branchID), branchName);
                    break;

                case "5":
                    ProcessWalkInPayment(
                        reservations,
                        branchID,
                        staffUsername
                    );
                    break;

                case "6":
                    running = false;
                    break;

                default:
                    AnsiConsole.MarkupLine("[bold red]Invalid choice.[/]");
                    Pause();
                    break;
            }
        }
    }

    static bool TryGetReservationDate(
    Reservation reservation,
    out DateTime screeningDate)
    {
        return DateTime.TryParseExact(
            reservation.Screening.Date,
            new[] { "yyyy-MM-dd", "MMMM d, yyyy" },
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out screeningDate);
    }

    static void DemoSalesChart(List<Reservation> reservations)
    {
        Console.Clear();

        AnsiConsole.Write(
            new Rule("[bold #D4AF65]CINELECT SALES HISTORY[/]").Centered());

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Historical figures are simulated sample data. New sales come from paid reservations.[/]");

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]GOLD = REVENUE[/]    [bold #78AFA8]TEAL = TICKETS SOLD[/]");

        Console.WriteLine();

        var paidReservations = reservations
            .Where(r => r.PaymentStatus == "Paid")
            .Where(r => TryGetReservationDate(r, out _))
            .ToList();

        List<int> years = historicalSales
            .Select(s => s.Date.Year)
            .Concat(paidReservations.Select(r =>
            {
                TryGetReservationDate(r, out DateTime date);
                return date.Year;
            }))
            .Where(y => y >= 2024)
            .Append(DateTime.Now.Year)
            .Distinct()
            .OrderBy(y => y)
            .ToList();

        var revenueChart = new BarChart()
            .Width(60)
            .Label("[bold #D4AF65]Total Revenue per Year (PHP)[/]")
            .CenterLabel();

        foreach (int year in years)
        {
            decimal historicalRevenue = historicalSales
                .Where(s => s.Date.Year == year)
                .Sum(s => s.Amount);

            decimal actualRevenue = paidReservations
                .Where(r =>
                {
                    TryGetReservationDate(r, out DateTime date);
                    return date.Year == year;
                })
                .Sum(r => r.Price);

            decimal totalRevenue = historicalRevenue + actualRevenue;

            revenueChart.AddItem(
                year.ToString(),
                (double)totalRevenue,
                Color.FromHex("#D4AF65"));
        }

        AnsiConsole.Write(revenueChart);

        Console.WriteLine();

        var ticketChart = new BarChart()
            .Width(60)
            .Label("[bold #78AFA8]Tickets Sold per Year[/]")
            .CenterLabel();

        foreach (int year in years)
        {
            int historicalTickets = historicalSales
                .Count(s => s.Date.Year == year);

            int actualTickets = paidReservations
                .Count(r =>
                {
                    TryGetReservationDate(r, out DateTime date);
                    return date.Year == year;
                });

            int totalTickets = historicalTickets + actualTickets;

            ticketChart.AddItem(
                year.ToString(),
                totalTickets,
                Color.FromHex("#78AFA8"));
        }

        AnsiConsole.Write(ticketChart);

        Console.WriteLine();
    }

    static void DemoBranchSalesChart(List<Reservation> reservations)
    {
        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]BRANCH REVENUE COMPARISON[/]");

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]GOLD = CINELECT CENTER CEBU[/]    [bold #78AFA8]TEAL = CINELECT CENTRAL BLOC[/]");

        Console.WriteLine();

        var paidReservations = reservations
            .Where(r => r.PaymentStatus == "Paid")
            .Where(r => TryGetReservationDate(r, out _))
            .ToList();

        List<int> years = historicalSales
            .Select(s => s.Date.Year)
            .Concat(paidReservations.Select(r =>
            {
                TryGetReservationDate(r, out DateTime date);
                return date.Year;
            }))
            .Where(y => y >= 2024)
            .Append(DateTime.Now.Year)
            .Distinct()
            .OrderBy(y => y)
            .ToList();

        var mainBranchChart = new BarChart()
            .Width(60)
            .Label("[bold #D4AF65]Cinelect Center Cebu Revenue (PHP)[/]")
            .CenterLabel();

        foreach (int year in years)
        {
            decimal historicalRevenue = historicalSales
                .Where(s => s.BranchID == 1 && s.Date.Year == year)
                .Sum(s => s.Amount);

            decimal actualRevenue = paidReservations
                .Where(r =>
                {
                    TryGetReservationDate(r, out DateTime date);
                    return r.BranchID == 1 && date.Year == year;
                })
                .Sum(r => r.Price);

            mainBranchChart.AddItem(
                year.ToString(),
                (double)(historicalRevenue + actualRevenue),
                Color.FromHex("#D4AF65"));
        }

        AnsiConsole.Write(mainBranchChart);

        Console.WriteLine();

        var cebuBranchChart = new BarChart()
            .Width(60)
            .Label("[bold #78AFA8]Cinelect Central Bloc Revenue (PHP)[/]")
            .CenterLabel();

        foreach (int year in years)
        {
            decimal historicalRevenue = historicalSales
                .Where(s => s.BranchID == 2 && s.Date.Year == year)
                .Sum(s => s.Amount);

            decimal actualRevenue = paidReservations
                .Where(r =>
                {
                    TryGetReservationDate(r, out DateTime date);
                    return r.BranchID == 2 && date.Year == year;
                })
                .Sum(r => r.Price);

            cebuBranchChart.AddItem(
                year.ToString(),
                (double)(historicalRevenue + actualRevenue),
                Color.FromHex("#78AFA8"));
        }

        AnsiConsole.Write(cebuBranchChart);
    }

    static void CustomerMenu(
        Movie[] movies,
        Screening[] screenings,
        List<Reservation> reservations,
        User currentUser,
        ref int nextBookingID,
        List<Branch> branches)
    {
        int selectedBranchID = SelectCustomerBranch(branches);

        if (selectedBranchID == 0)
            return;

        bool running = true;

        while (running)
        {
            Console.Clear();

            Branch selectedBranch = branches.Find(
                b => b.BranchID == selectedBranchID
            );

            var menuText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
                "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n\n" +
                "[bold #D4AF65]CUSTOMER PANEL[/]\n" +
                "[#E8D9C0]Welcome, " +
                Markup.Escape(currentUser.Username) + "[/]\n\n" +
                "[bold #D4AF65]SELECTED CINEMA[/]\n" +
                "[#E8D9C0]" +
                Markup.Escape(selectedBranch.BranchName) + "[/]\n" +
                "[#E8D9C0]" +
                Markup.Escape(selectedBranch.Location) + "[/]\n\n" +
                "[#E8D9C0][[1]]   Browse Movies[/]\n" +
                "[#E8D9C0][[2]]   View Screenings[/]\n" +
                "[#E8D9C0][[3]]   Reserve Tickets[/]\n" +
                "[#E8D9C0][[4]]   View Reservations[/]\n" +
                "[#E8D9C0][[5]]   Cancel Booking[/]\n" +
                "[#E8D9C0][[6]]   Pay for Reservation[/]\n" +
                "[#E8D9C0][[7]]   Change Cinema Branch[/]\n\n" +
                "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n" +
                "[#E8D9C0][[8]]   Logout[/]"
            );

            var menuPanel = new Panel(menuText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(menuPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    BrowseMovies(
                        GetBranchMovies(screenings, selectedBranchID)
                    );
                    break;

                case "2":
                    BrowseScreenings(
                        GetBranchScreenings(screenings, selectedBranchID)
                    );
                    break;

                case "3":
                    ReserveTickets(
                        GetBranchScreenings(screenings, selectedBranchID),
                        reservations,
                        ref nextBookingID,
                        currentUser.Username
                    );
                    break;

                case "4":
                    ViewReservations(
                        GetCustomerReservations(
                            reservations,
                            currentUser.Username
                        ),
                        "MY RESERVATIONS");
                    break;
                case "5":
                    CancelBooking(reservations, currentUser.Username);
                    break;

                case "6":
                    ProcessPayment(reservations, currentUser.Username);
                    break;

                case "7":
                    selectedBranchID = SelectCustomerBranch(branches);

                    if (selectedBranchID == 0)
                        running = false;

                    break;

                case "8":
                    running = false;
                    break;

                default:
                    AnsiConsole.MarkupLine("[bold red]Invalid choice.[/]");
                    Pause();
                    break;
            }
        }
    }

    static int SelectCustomerBranch(List<Branch> branches)
    {
        while (true)
        {
            Console.Clear();

            var menuText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
                "[bold #D4AF65]CHOOSE YOUR CINEMA[/]\n\n" +
                "[bold #D4AF65]AVAILABLE BRANCHES[/]\n\n" +
                "[#E8D9C0]Select a branch below.[/]"
            );

            var menuPanel = new Panel(menuText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(menuPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();

            foreach (Branch branch in branches)
            {
                Console.WriteLine(
                    $"[{branch.BranchID}] {branch.BranchName}"
                );
                Console.WriteLine(
                    $"    Location: {branch.Location}"
                );
                Console.WriteLine();
            }

            Console.WriteLine("[0] Return to Login");
            Console.Write("\nSelect your preferred branch: ");

            if (int.TryParse(Console.ReadLine(), out int branchID))
            {
                if (branchID == 0)
                    return 0;

                Branch selectedBranch = branches.Find(
                    b => b.BranchID == branchID
                );

                if (selectedBranch != null)
                    return selectedBranch.BranchID;
            }

            AnsiConsole.MarkupLine(
                "\n[bold red]Invalid branch selection.[/]");

            Pause();
        }
    }

    static Screening[] GetBranchScreenings(
    Screening[] screenings, int branchID)
    {
        List<Screening> branchScreenings = new List<Screening>();

        foreach (Screening screening in screenings)
        {
            if (screening.BranchID == branchID)
            {
                branchScreenings.Add(screening);
            }
        }

        return branchScreenings.ToArray();
    }

    static List<Reservation> GetBranchReservations(
        List<Reservation> reservations, int branchID)
    {
        List<Reservation> branchReservations =
            new List<Reservation>();

        foreach (Reservation reservation in reservations)
        {

            if (reservation.BranchID == branchID)
            {
                branchReservations.Add(reservation);
            }
        }

        return branchReservations;
    }

    static Movie[] GetBranchMovies(
    Screening[] screenings,
    int branchID)
    {
        List<Movie> branchMovies = new List<Movie>();

        foreach (Screening screening in screenings)
        {
            if (screening.BranchID == branchID &&
                !branchMovies.Contains(screening.Movie))
            {
                branchMovies.Add(screening.Movie);
            }
        }

        return branchMovies.ToArray();
    }

    static List<Reservation> GetCustomerReservations(
    List<Reservation> reservations,
    string username)
    {
        List<Reservation> customerReservations =
            new List<Reservation>();

        foreach (Reservation reservation in reservations)
        {
            if (reservation.CustomerUsername == username)
            {
                customerReservations.Add(reservation);
            }
        }

        return customerReservations;
    }

    static void BrowseMovies(Movie[] movies)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ NOW SHOWING ★[/]\n\n" +
            "[#E8D9C0]Browse the movies currently available.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]AVAILABLE MOVIES[/]"
        );

        Console.WriteLine(new string('-', 133));

        Console.WriteLine(
            "{0,-5} {1,-72} {2,-20} {3,-15} {4,-10}",
            "No.", "Movie Title", "Genre", "Duration", "Price"
        );

        Console.WriteLine(new string('-', 133));

        for (int i = 0; i < movies.Length; i++)
        {
            Console.WriteLine(
                "{0,-5} {1,-72} {2,-20} {3,-15} PHP {4,-7:F2}",
                i + 1,
                movies[i].Title,
                movies[i].Genre,
                movies[i].Duration + " min",
                movies[i].Price
            );
        }

        Console.WriteLine(new string('-', 133));

        Console.WriteLine("[0] Return to Main Menu");
        Console.Write("\nEnter your choice: ");

        string choice = Console.ReadLine() ?? "";

        if (choice == "0")
        {
            return;
        }

        if (int.TryParse(choice, out int selection) &&
            selection >= 1 && selection <= movies.Length)
        {
            Movie selectedMovie = movies[selection - 1];

            Console.Clear();

            var detailsText = new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
                "[bold #D4AF65]★ MOVIE DETAILS ★[/]"
            );

            var detailsPanel = new Panel(detailsText)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(4, 2),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(detailsPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();

            Console.WriteLine("MOVIE TITLE : " + selectedMovie.Title);
            Console.WriteLine("GENRE       : " + selectedMovie.Genre);
            Console.WriteLine("DURATION    : " + selectedMovie.Duration + " minutes");
            Console.WriteLine("TICKET PRICE: PHP " + selectedMovie.Price.ToString("F2"));

            Console.WriteLine("\n" + new string('-', 133));

            Console.WriteLine("To book this movie, select Reserve Tickets");
            Console.WriteLine("from the Customer Menu.");

        }
        else
        {
            Console.WriteLine("\nInvalid movie selection.");
        }

        Pause();
    }

    static void BrowseScreenings(Screening[] screenings)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ SCREENING SCHEDULE ★[/]\n\n" +
            "[#E8D9C0]View available screenings across our cinema branches.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]SCREENING LIST[/]"
        );

        Console.WriteLine(new string('-', 133));

        Console.WriteLine(
            "{0,-6} {1,-50} {2,-13} {3,-13} {4,-9} {5,-22} {6,-12}",
            "ID",
            "Movie Title",
            "Date",
            "Time",
            "Room",
            "Branch",
            "Status"
        );

        Console.WriteLine(new string('-', 133));

        foreach (Screening screening in screenings)
        {
            string branchName = screening.BranchID == 1
                ? "Center Cebu"
                : screening.BranchID == 2
                    ? "Central Bloc"
                    : "Unknown";

            string movieTitle = screening.Movie.Title;

            if (movieTitle.Length > 47)
                movieTitle = movieTitle.Substring(0, 44) + "...";

            Console.WriteLine(
                "{0,-6} {1,-50} {2,-13} {3,-13} {4,-9} {5,-22} {6,-12}",
                screening.ScreeningID,
                movieTitle,
                screening.Date,
                screening.Time,
                screening.CinemaRoom,
                branchName,
                screening.GetScreeningStatus()
            );
        }

        Console.WriteLine(new string('-', 133));

        Console.WriteLine("[0] Return to Main Menu");

        Pause();
    }

    static bool TryGetScreeningStart(
    Screening screening,
    out DateTime screeningStart)
    {
        string schedule = screening.Date + " " + screening.Time;

        return DateTime.TryParse(
            schedule,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out screeningStart
        );
    }

    static void ReserveTickets(
        Screening[] screenings,
        List<Reservation> reservations,
        ref int nextBookingID,
        string customerUsername,
        bool isWalkIn = false,
        string processedBy = "")
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ RESERVE TICKETS ★[/]\n\n" +
            "[#E8D9C0]Select a screening and reserve your preferred seat.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]AVAILABLE SCREENINGS[/]"
        );

        Console.WriteLine(new string('-', 133));

        Console.WriteLine(
            "{0,-6} {1,-50} {2,-14} {3,-14} {4,-10} {5,-23} {6,-10}",
            "ID", "Movie Title", "Date", "Time",
            "Room", "Branch", "Status"
        );

        Console.WriteLine(new string('-', 133));

        foreach (Screening screening in screenings)
        {
            screening.DisplayScreening();
        }

        Console.WriteLine(new string('-', 133));
        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[#D4AF65][[0]][/] [#E8D9C0]Return to Previous Menu[/]"
        );

        Console.WriteLine();

        AnsiConsole.Markup("[#E8D9C0]Select a Screening ID: [/]");
        string input = Console.ReadLine() ?? "";

        if (input == "0")
            return;

        if (int.TryParse(input, out int selectedID))
        {
            Screening selectedScreening = null;

            foreach (Screening screening in screenings)
            {
                if (screening.ScreeningID == selectedID)
                {
                    selectedScreening = screening;
                    break;
                }
            }

            if (selectedScreening != null)
            {
                if (!TryGetScreeningStart(
                    selectedScreening, out DateTime screeningStart)
                    || DateTime.Now >= screeningStart)
                {
                    AnsiConsole.MarkupLine(
                        "\n[red]This screening is no longer available for reservations.[/]"
                    );

                    AnsiConsole.MarkupLine(
                        "[#E8D9C0]The screening has already started or has an invalid schedule.[/]"
                    );
                }
                else
                {
                    Console.Clear();

                    selectedScreening.DisplayScreening();

                    Console.WriteLine();

                    AnsiConsole.MarkupLine(
                        "[bold #D4AF65]AVAILABLE SEATS[/]"
                    );

                    selectedScreening.DisplaySeats();

                    string customerName = "";

                    if (isWalkIn)
                    {
                        Console.WriteLine();

                        AnsiConsole.Markup(
                            "[#E8D9C0]Enter Customer Name: [/]"
                        );

                        customerName = (Console.ReadLine() ?? "").Trim();

                        if (string.IsNullOrWhiteSpace(customerName))
                        {
                            AnsiConsole.MarkupLine(
                                "\n[red]Customer name cannot be empty.[/]"
                            );

                            Pause();
                            return;
                        }
                    }

                    Console.WriteLine();

                    AnsiConsole.Markup(
                        "[#E8D9C0]Choose a Seat (e.g., A3 or S05): [/]"
                    );

                    string seatInput = (Console.ReadLine() ?? "")
                        .Trim().ToUpper();

                    bool validSeat = false;
                    int rowIndex = -1;
                    int seatIndex = -1;
                    int seatNumber = 0;

                    if (seatInput.Length >= 2 && seatInput.Length <= 3)
                    {
                        char rowLetter = seatInput[0];

                        if (int.TryParse(
                            seatInput.Substring(1), out seatNumber))
                        {
                            if (rowLetter >= 'A' && rowLetter <= 'R' &&
                                seatNumber >= 1 && seatNumber <= 17)
                            {
                                rowIndex = rowLetter - 'A';
                                seatIndex = seatNumber - 1;
                                validSeat = true;
                            }
                            else if (rowLetter >= 'S' && rowLetter <= 'Z' &&
                                     seatNumber >= 1 && seatNumber <= 8)
                            {
                                rowIndex = 18 + (rowLetter - 'S');

                                if (seatNumber <= 4)
                                    seatIndex = seatNumber - 1;
                                else
                                    seatIndex = 21 + (seatNumber - 5);

                                validSeat = true;
                            }
                        }
                    }

                    if (!validSeat)
                    {
                        AnsiConsole.MarkupLine(
                            "\n[red]Invalid seat selection.[/]"
                        );
                    }
                    else
                    {
                        if (selectedScreening.Seats[rowIndex, seatIndex])
                        {
                            AnsiConsole.MarkupLine(
                                "\n[red]Sorry! That seat is already booked.[/]"
                            );
                        }
                        else
                        {
                            selectedScreening.Seats[rowIndex, seatIndex] = true;

                            Reservation newReservation = new Reservation(
                                nextBookingID,
                                selectedScreening,
                                seatInput,
                                selectedScreening.Movie.Price,
                                customerUsername,
                                customerName,
                                processedBy
                            );

                            reservations.Add(newReservation);

                            FileHandler.SaveReservations(reservations);

                            Console.WriteLine();

                            AnsiConsole.MarkupLine(
                                "[bold #D4AF65]★ BOOKING SUCCESSFUL! ★[/]"
                            );

                            Console.WriteLine();

                            AnsiConsole.MarkupLine(
                                "[#E8D9C0]Booking ID:[/] [bold #D4AF65]" +
                                nextBookingID + "[/]"
                            );

                            AnsiConsole.MarkupLine(
                                "[#E8D9C0]Customer:[/] [bold #D4AF65]" +
                                Markup.Escape(
                                    isWalkIn ? customerName : customerUsername
                                ) + "[/]"
                            );

                            AnsiConsole.MarkupLine(
                                "[#E8D9C0]Movie:[/] " +
                                Markup.Escape(selectedScreening.Movie.Title)
                            );

                            AnsiConsole.MarkupLine(
                                "[#E8D9C0]Seat:[/] [bold #D4AF65]" +
                                seatInput + "[/]"
                            );

                            AnsiConsole.MarkupLine(
                                "[#E8D9C0]Ticket Price:[/] " +
                                "[bold #D4AF65]PHP " +
                                selectedScreening.Movie.Price.ToString("F2") +
                                "[/]"
                            );

                            nextBookingID++;
                        }
                    }

                    Console.WriteLine();

                    AnsiConsole.MarkupLine(
                        "[bold #D4AF65]UPDATED SEAT LAYOUT[/]"
                    );

                    selectedScreening.DisplaySeats();
                }
            }
            else
            {
                AnsiConsole.MarkupLine(
                    "[red]Invalid Screening ID.[/]"
                );
            }
        }
        else
        {
            AnsiConsole.MarkupLine(
                "[red]Please enter a valid number.[/]"
            );
        }

        Pause();
        Console.Clear();
    }


    static void ProcessPayment(
        List<Reservation> reservations,
        string customerUsername)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ MAKE PAYMENT ★[/]\n\n" +
            "[#E8D9C0]Review your pending reservations and complete payment.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        List<Reservation> pendingReservations = reservations.FindAll(
            r => r.CustomerUsername == customerUsername &&
                 r.PaymentStatus == "Pending"
        );

        if (pendingReservations.Count == 0)
        {
            AnsiConsole.MarkupLine(
                "\n[#E8D9C0]You have no pending payments.[/]"
            );

            Pause();
            return;
        }

        AnsiConsole.MarkupLine(
            "[bold #E8D9C0]YOUR PENDING RESERVATIONS[/]"
        );

        Console.WriteLine(new string('-', 133));

        Console.WriteLine(
            "{0,-12} {1,-30} {2,-16} {3,-12} {4,-10} {5,-8} {6,-12}",
            "Booking ID", "Movie", "Branch", "Date", "Time", "Seat", "Amount"
        );

        Console.WriteLine(new string('-', 133));

        foreach (Reservation reservation in pendingReservations)
        {
            string branchName = reservation.BranchID == 1
                ? "Center Cebu"
                : reservation.BranchID == 2
                    ? "Central Bloc"
                    : "Unknown";

            string movieTitle = reservation.Screening.Movie.Title;

            if (movieTitle.Length > 28)
                movieTitle = movieTitle.Substring(0, 25) + "...";

            Console.WriteLine(
                "{0,-12} {1,-30} {2,-16} {3,-12} {4,-10} {5,-8} PHP {6,-8:F2}",
                reservation.BookingID,
                movieTitle,
                branchName,
                reservation.Screening.Date,
                reservation.Screening.Time,
                reservation.Seat,
                reservation.Price
            );
        }

        Console.WriteLine(new string('-', 133));

        Console.WriteLine();

        AnsiConsole.Markup("[#E8D9C0]Enter Booking ID to Pay: [/]");

        if (!int.TryParse(Console.ReadLine(), out int bookingID))
        {
            AnsiConsole.MarkupLine("\n[red]Invalid Booking ID.[/]");
            Pause();
            return;
        }

        Reservation selectedReservation = pendingReservations.Find(
            r => r.BookingID == bookingID
        );

        if (selectedReservation == null)
        {
            AnsiConsole.MarkupLine("\n[red]Reservation not found.[/]");
            Pause();
            return;
        }

        if (!TryGetScreeningStart(
            selectedReservation.Screening, out DateTime screeningStart)
            || DateTime.Now >= screeningStart)
        {
            AnsiConsole.MarkupLine(
                "\n[red]Payment is no longer available for this reservation.[/]"
            );

            AnsiConsole.MarkupLine(
                "[#E8D9C0]The screening has already started or has an invalid schedule.[/]"
            );

            Pause();
            return;
        }

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #E8D9C0]PAYMENT DETAILS[/]"
        );

        Console.WriteLine(new string('-', 65));

        string selectedBranch = selectedReservation.BranchID == 1
            ? "Cinelect Center Cebu"
            : selectedReservation.BranchID == 2
                ? "Cinelect Central Bloc"
                : "Unknown Branch";

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Booking ID:[/] [bold #D4AF65]" +
            selectedReservation.BookingID + "[/]"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Movie:[/] " +
            Markup.Escape(selectedReservation.Screening.Movie.Title)
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Branch:[/] " +
            Markup.Escape(selectedBranch)
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Seat:[/] [bold #D4AF65]" +
            selectedReservation.Seat + "[/]"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0]Amount:[/] [bold #D4AF65]PHP " +
            selectedReservation.Price.ToString("F2") + "[/]"
        );

        Console.WriteLine(new string('-', 65));

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #E8D9C0]SELECT PAYMENT METHOD[/]"
        );

        Console.WriteLine(new string('-', 65));

        AnsiConsole.MarkupLine(
            "[#D4AF65][[1]][/] [#E8D9C0]Cash[/]"
        );

        AnsiConsole.MarkupLine(
            "[#D4AF65][[2]][/] [#E8D9C0]GCash[/]"
        );

        AnsiConsole.MarkupLine(
            "[#D4AF65][[3]][/] [#E8D9C0]Card[/]"
        );

        Console.WriteLine();

        AnsiConsole.Markup("[#E8D9C0]Choose Payment Method: [/]");
        string paymentChoice = Console.ReadLine() ?? "";

        switch (paymentChoice)
        {
            case "1":
                selectedReservation.PaymentMethod = "Cash";
                break;

            case "2":
                selectedReservation.PaymentMethod = "GCash";
                break;

            case "3":
                selectedReservation.PaymentMethod = "Card";
                break;

            default:
                AnsiConsole.MarkupLine(
                    "\n[red]Invalid payment method.[/]"
                );

                Pause();
                return;
        }

        selectedReservation.PaymentStatus = "Paid";

        FileHandler.SaveReservations(reservations);

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]★ PAYMENT SUCCESSFUL! ★[/]"
        );

        Console.WriteLine();

        GenerateReceipt(selectedReservation);

        Pause();
    }


    static void ProcessWalkInPayment(
        List<Reservation> reservations,
        int branchID,
        string staffUsername)
    {
        Console.Clear();

        // HEADER PANEL
        var title = new Panel(
            new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
                "[bold #D4AF65]WALK-IN CUSTOMER PAYMENT[/]\n\n" +
                "[#E8D9C0]Process payments for your walk-in customers.[/]"
            ))
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(3, 1),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(title, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        List<Reservation> pendingReservations = reservations.FindAll(
            r => r.BranchID == branchID &&
                 r.CustomerUsername == "" &&
                 r.ProcessedBy == staffUsername &&
                 r.PaymentStatus == "Pending"
        );

        if (pendingReservations.Count == 0)
        {
            AnsiConsole.MarkupLine(
                "\n[#E8D9C0]No pending walk-in payments found.[/]"
            );

            Pause();
            return;
        }

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]PENDING WALK-IN RESERVATIONS[/]\n"
        );

        foreach (Reservation reservation in pendingReservations)
        {
            var reservationPanel = new Panel(
                new Markup(
                    "[#D4AF65]Booking ID:[/] [bold #E8D9C0]" +
                    reservation.BookingID + "[/]\n" +

                    "[#E8D9C0]Customer:[/] " +
                    Markup.Escape(reservation.CustomerName) + "\n" +

                    "[#E8D9C0]Movie:[/] " +
                    Markup.Escape(reservation.Screening.Movie.Title) + "\n" +

                    "[#E8D9C0]Seat:[/] [bold #D4AF65]" +
                    Markup.Escape(reservation.Seat) + "[/]\n" +

                    "[#E8D9C0]Amount:[/] [bold #D4AF65]PHP " +
                    reservation.Price.ToString("F2") + "[/]\n" +

                    "[#E8D9C0]Status:[/] [yellow]Pending[/]"
                ))
            {
                Header = new PanelHeader(
                    "[bold #D4AF65] RESERVATION [/]",
                    Justify.Center
                ),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey),
                Padding = new Padding(2, 1),
                Expand = false
            };

            AnsiConsole.Write(
                new Align(reservationPanel, HorizontalAlignment.Center)
            );

            Console.WriteLine();
        }

        Console.WriteLine();

        AnsiConsole.Markup(
            "[#D4AF65]Enter Booking ID to pay: [/]"
        );

        if (!int.TryParse(Console.ReadLine(), out int bookingID))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Invalid Booking ID.[/]"
            );

            Pause();
            return;
        }

        Reservation selectedReservation = pendingReservations.Find(
            r => r.BookingID == bookingID
        );

        if (selectedReservation == null)
        {
            AnsiConsole.MarkupLine(
                "\n[red]Reservation not found.[/]"
            );

            Pause();
            return;
        }

        if (!TryGetScreeningStart(
            selectedReservation.Screening,
            out DateTime screeningStart)
            || DateTime.Now >= screeningStart)
        {
            AnsiConsole.MarkupLine(
                "\n[red]Payment is no longer available for this reservation.[/]"
            );

            Pause();
            return;
        }

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]SELECT PAYMENT METHOD[/]"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0][[1]][/] Cash"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0][[2]][/] GCash"
        );

        AnsiConsole.MarkupLine(
            "[#E8D9C0][[3]][/] Card"
        );

        Console.WriteLine();

        AnsiConsole.Markup(
            "[#D4AF65]Choose payment method: [/]"
        );

        string paymentChoice = Console.ReadLine() ?? "";

        switch (paymentChoice)
        {
            case "1":
                selectedReservation.PaymentMethod = "Cash";
                break;

            case "2":
                selectedReservation.PaymentMethod = "GCash";
                break;

            case "3":
                selectedReservation.PaymentMethod = "Card";
                break;

            default:
                AnsiConsole.MarkupLine(
                    "\n[red]Invalid payment method.[/]"
                );

                Pause();
                return;
        }

        // UPDATE PAYMENT STATUS
        selectedReservation.PaymentStatus = "Paid";

        FileHandler.SaveReservations(reservations);

        Console.WriteLine();

        AnsiConsole.Write(
            new Align(
                new Panel(
                    new Markup(
                        "[bold #D4AF65]★ PAYMENT SUCCESSFUL! ★[/]\n\n" +
                        "[#E8D9C0]The walk-in customer's payment has been processed.[/]\n" +
                        "[#E8D9C0]Generating payment receipt...[/]"
                    ))
                {
                    Border = BoxBorder.Rounded,
                    BorderStyle = new Style(Color.Grey),
                    Padding = new Padding(2, 1),
                    Expand = false
                },
                HorizontalAlignment.Center
            )
        );

        Console.WriteLine();

        GenerateReceipt(selectedReservation);
    }


    static void GenerateReceipt(Reservation reservation)
    {
        Console.Clear();

        string customerName =
            !string.IsNullOrWhiteSpace(reservation.CustomerName)
                ? reservation.CustomerName
                : reservation.CustomerUsername;

        var receiptContent = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA RESERVATION SYSTEM[/]\n\n" +
            "[bold #D4AF65]PAYMENT RECEIPT[/]\n" +
            "[#A9A9A9]Thank you for choosing Cinelect![/]\n\n" +

            "[#D4AF65]BOOKING INFORMATION[/]\n" +
            "[#E8D9C0]Booking ID:[/] [bold #D4AF65]" +
            reservation.BookingID + "[/]\n" +

            "[#E8D9C0]Customer:[/] " +
            Markup.Escape(customerName) + "\n" +

            "[#D4AF65]────────────────────────────────[/]\n" +

            "[#D4AF65]SCREENING DETAILS[/]\n" +
            "[#E8D9C0]Movie:[/] " +
            Markup.Escape(reservation.Screening.Movie.Title) + "\n" +

            "[#E8D9C0]Date:[/] " +
            Markup.Escape(reservation.Screening.Date) + "\n" +

            "[#E8D9C0]Time:[/] " +
            Markup.Escape(reservation.Screening.Time) + "\n" +

            "[#E8D9C0]Cinema Room:[/] " +
            reservation.Screening.CinemaRoom + "\n" +

            "[#E8D9C0]Branch:[/] " +
            (reservation.BranchID == 1 ? "Center Cebu" :
             reservation.BranchID == 2 ? "Central Bloc" : "Unknown") + "\n" +

            "[#E8D9C0]Seat:[/] [bold #D4AF65]" +
            Markup.Escape(reservation.Seat) + "[/]\n" +

            "[#D4AF65]────────────────────────────────[/]\n" +

            "[#D4AF65]PAYMENT DETAILS[/]\n" +
            "[#E8D9C0]Amount Paid:[/] [bold #D4AF65]PHP " +
            reservation.Price.ToString("F2") + "[/]\n" +

            "[#E8D9C0]Payment Method:[/] " +
            Markup.Escape(reservation.PaymentMethod) + "\n" +

            "[#E8D9C0]Payment Status:[/] [bold green]" +
            Markup.Escape(reservation.PaymentStatus) + "[/]\n\n" +

            "[bold #D4AF65]★ THANK YOU FOR WATCHING! ★[/]\n" +
            "[#E8D9C0]We hope you enjoy your movie experience.[/]"
        );

        var receiptPanel = new Panel(receiptContent)
        {
            Header = new PanelHeader("[bold #D4AF65] OFFICIAL RECEIPT [/]", Justify.Center),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(receiptPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[grey]                         Press any key to continue...[/]"
        );

        Console.ReadKey(true);
    }

    static void SalesReportMenu(
        List<Reservation> reservations,
        int? branchID)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ SALES REPORTS ★[/]\n\n" +
            "[#E8D9C0]Generate sales reports by selected period.[/]\n\n" +
            "[#E8D9C0][[1]]   Daily Sales[/]\n" +
            "[#E8D9C0][[2]]   Monthly Sales[/]\n" +
            "[#E8D9C0][[3]]   Yearly Sales[/]\n\n" +
            "[bold #D4AF65]━━━━━━━━━━━━━━━━━━━━━━━━[/]\n" +
            "[#E8D9C0][[0]]   Back[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();
        Console.Write("Choose report: ");

        string choice = Console.ReadLine() ?? "";

        DateTime startDate;
        DateTime endDate;

        switch (choice)
        {
            case "1":
                Console.Write("\nEnter date (e.g. 2026-11-30): ");

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out startDate))
                {
                    Console.WriteLine("\nInvalid date.");
                    Pause();
                    return;
                }

                startDate = startDate.Date;
                endDate = startDate.AddDays(1);
                break;

            case "2":
                Console.Write("\nEnter month (e.g. November 2026): ");

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "MMMM yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out startDate))
                {
                    Console.WriteLine("\nInvalid month.");
                    Pause();
                    return;
                }

                startDate = new DateTime(
                    startDate.Year, startDate.Month, 1);

                endDate = startDate.AddMonths(1);
                break;

            case "3":
                Console.Write("\nEnter year (e.g. 2026): ");

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out startDate))
                {
                    Console.WriteLine("\nInvalid year.");
                    Pause();
                    return;
                }

                startDate = new DateTime(startDate.Year, 1, 1);
                endDate = startDate.AddYears(1);
                break;

            case "0":
                return;

            default:
                Console.WriteLine("\nInvalid choice.");
                Pause();
                return;
        }

        int ticketsSold = 0;
        decimal totalRevenue = 0;

        foreach (Reservation reservation in reservations)
        {
            if (reservation.PaymentStatus != "Paid")
                continue;

            if (branchID.HasValue &&
                reservation.BranchID != branchID.Value)
                continue;

            if (DateTime.TryParseExact(
                reservation.Screening.Date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime screeningDate))
            {
                if (screeningDate >= startDate &&
                    screeningDate < endDate)
                {
                    ticketsSold++;
                    totalRevenue += reservation.Price;
                }
            }
        }

        foreach (HistoricalSale sale in historicalSales)
        {
            if (branchID.HasValue &&
                sale.BranchID != branchID.Value)
                continue;

            if (sale.Date >= startDate &&
                sale.Date < endDate)
            {
                ticketsSold++;
                totalRevenue += sale.Amount;
            }
        }

        Console.Clear();

        var summaryText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ SALES SUMMARY ★[/]"
        );

        var summaryPanel = new Panel(summaryText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(summaryPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        string dateRange =
            startDate.ToString("yyyy-MM-dd") +
            " to " +
            endDate.AddDays(-1).ToString("yyyy-MM-dd");

        Console.WriteLine(
            "{0,-60}{1,73}",
            "SALES SUMMARY",
            dateRange
        );

        Console.WriteLine(new string('-', 133));

        Console.WriteLine();
        Console.WriteLine("TICKETS SOLD:   " + ticketsSold);
        Console.WriteLine("TOTAL REVENUE:  PHP " + totalRevenue.ToString("F2"));

        Console.WriteLine();
        Console.WriteLine(new string('-', 133));

        Pause();
    }

    static void ViewReservations(List<Reservation> reservations, string displayTitle)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ RESERVATION RECORDS ★[/]\n\n" +
            "[#E8D9C0]Review reservation details and payment status.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]" + Markup.Escape(displayTitle.ToUpper()) + "[/]"
        );

        Console.WriteLine(new string('-', 133));

        if (reservations.Count == 0)
        {
            Console.WriteLine("\nNo reservations found.");
        }
        else
        {
            Console.WriteLine(
                "{0,-8} {1,-27} {2,-13} {3,-12} {4,-12} {5,-6} {6,-7} {7,-12} {8,-10}",
                "Booking", "Movie Title", "Branch", "Date",
                "Time", "Room", "Seat", "Price", "Status"
            );

            Console.WriteLine(new string('-', 133));

            foreach (Reservation reservation in reservations)
            {
                string branchName = reservation.BranchID == 1
                    ? "Center Cebu"
                    : reservation.BranchID == 2
                        ? "Central Bloc"
                        : "Unknown";

                string movieTitle = reservation.Screening.Movie.Title;

                if (movieTitle.Length > 27)
                    movieTitle = movieTitle.Substring(0, 24) + "...";

                Console.WriteLine(
                    "{0,-8} {1,-27} {2,-13} {3,-12} {4,-12} {5,-6} {6,-7} PHP {7,-8:F2} {8,-10}",
                    reservation.BookingID,
                    movieTitle,
                    branchName,
                    reservation.Screening.Date,
                    reservation.Screening.Time,
                    reservation.Screening.CinemaRoom,
                    reservation.Seat,
                    reservation.Price,
                    reservation.PaymentStatus
                );
            }

            Console.WriteLine(new string('-', 133));
        }

        Console.WriteLine();
        Pause();
    }


    static void ViewAllReservations(List<Reservation> reservations)
    {
        Console.Clear();

        var menuText = new Markup(
            "[bold #D4AF65]★ CINELECT ★[/]\n" +
            "[#E8D9C0]CINEMA MANAGEMENT SYSTEM[/]\n\n" +
            "[bold #D4AF65]★ ALL RESERVATIONS ★[/]\n\n" +
            "[#E8D9C0]Overview of reservations across all branches.[/]"
        );

        var menuPanel = new Panel(menuText)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(4, 2),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(menuPanel, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        if (reservations.Count == 0)
        {
            Console.WriteLine("\nNo reservations found.");
        }
        else
        {
            AnsiConsole.MarkupLine(
                "[bold #D4AF65]RESERVATION RECORDS[/]"
            );

            Console.WriteLine(new string('-', 133));

            Console.WriteLine(
                "{0,-7} {1,-13} {2,-9} {3,-25} {4,-13} {5,-12} {6,-5} {7,-6} {8,-13} {9,-9} {10,-8}",
                "Booking", "Customer", "Staff", "Movie", "Branch",
                "Date", "Room", "Seat", "Amount", "Status", "Method"
            );

            Console.WriteLine(new string('-', 133));

            foreach (Reservation reservation in reservations)
            {
                string branchName = reservation.BranchID == 1
                    ? "Center Cebu"
                    : reservation.BranchID == 2
                        ? "Central Bloc"
                        : "Unknown";

                string customerName = !string.IsNullOrWhiteSpace(reservation.CustomerName)
                    ? reservation.CustomerName
                    : reservation.CustomerUsername;

                string processedBy = string.IsNullOrWhiteSpace(reservation.ProcessedBy)
                    ? "-"
                    : reservation.ProcessedBy;

                string movieTitle = reservation.Screening.Movie.Title;

                if (customerName.Length > 13)
                    customerName = customerName.Substring(0, 10) + "...";

                if (processedBy.Length > 9)
                    processedBy = processedBy.Substring(0, 9);

                if (movieTitle.Length > 25)
                    movieTitle = movieTitle.Substring(0, 22) + "...";

                Console.WriteLine(
                    "{0,-7} {1,-13} {2,-9} {3,-25} {4,-13} {5,-12} {6,-5} {7,-6} PHP {8,-9:F2} {9,-9} {10,-8}",
                    reservation.BookingID,
                    customerName,
                    processedBy,
                    movieTitle,
                    branchName,
                    reservation.Screening.Date,
                    reservation.Screening.CinemaRoom,
                    reservation.Seat,
                    reservation.Price,
                    reservation.PaymentStatus,
                    reservation.PaymentMethod
                );
            }
        }

        Console.WriteLine(new string('-', 133));

        Pause();
    }


    static void CancelBooking(
        List<Reservation> reservations,
        string customerUsername)
    {
        Console.Clear();

        var title = new Panel(
            new Markup(
                "[bold #D4AF65]★ CINELECT ★[/]\n" +
                "[#E8D9C0]CANCEL BOOKING[/]\n\n" +
                "[#E8D9C0]Manage your reservations[/]"
            ))
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(3, 1),
            Expand = false
        };

        AnsiConsole.Write(
            new Align(title, HorizontalAlignment.Center)
        );

        Console.WriteLine();

        List<Reservation> customerReservations = reservations.FindAll(
            r => r.CustomerUsername == customerUsername
        );

        if (customerReservations.Count == 0)
        {
            AnsiConsole.MarkupLine(
                "\n[#E8D9C0]You currently have no reservations.[/]"
            );

            Pause();
            return;
        }

        AnsiConsole.MarkupLine(
            "[bold #D4AF65]YOUR RESERVATIONS[/]\n"
        );

        Console.WriteLine(
            "{0,-12} {1,-30} {2,-16} {3,-10} {4,-12}",
            "Booking ID", "Movie", "Branch", "Seat", "Status"
        );

        AnsiConsole.MarkupLine(
            "[#D4AF65]------------------------------------------------------------------------------------------[/]"
        );

        foreach (Reservation reservation in customerReservations)
        {
            string branchName = reservation.BranchID == 1
                ? "Center Cebu"
                : reservation.BranchID == 2
                    ? "Central Bloc"
                    : "Unknown";

            string movieTitle = reservation.Screening.Movie.Title;

            if (movieTitle.Length > 28)
                movieTitle = movieTitle.Substring(0, 25) + "...";

            Console.WriteLine(
                "{0,-12} {1,-30} {2,-16} {3,-10} {4,-12}",
                reservation.BookingID,
                movieTitle,
                branchName,
                reservation.Seat,
                reservation.PaymentStatus
            );
        }

        AnsiConsole.MarkupLine(
            "[#D4AF65]------------------------------------------------------------------------------------------[/]"
        );

        AnsiConsole.MarkupLine(
            "\n[#E8D9C0]NOTE: Paid reservations cannot be cancelled.[/]"
        );

        AnsiConsole.Markup(
            "\n[#D4AF65]Enter Booking ID to cancel: [/]"
        );

        if (!int.TryParse(Console.ReadLine(), out int bookingID))
        {
            AnsiConsole.MarkupLine(
                "\n[red]Invalid Booking ID.[/]"
            );

            Pause();
            return;
        }

        Reservation reservationToCancel = customerReservations.Find(
            r => r.BookingID == bookingID
        );

        if (reservationToCancel == null)
        {
            AnsiConsole.MarkupLine(
                "\n[red]Booking ID not found.[/]"
            );

            Pause();
            return;
        }

        if (reservationToCancel.PaymentStatus.Equals(
            "Paid",
            StringComparison.OrdinalIgnoreCase))
        {
            AnsiConsole.MarkupLine(
                "\n[red]This reservation cannot be cancelled.[/]"
            );

            AnsiConsole.MarkupLine(
                "[#E8D9C0]Reason: Payment has already been completed.[/]"
            );

            Pause();
            return;
        }

        AnsiConsole.Markup(
            "\n[#D4AF65]Are you sure you want to cancel this booking? (Y/N): [/]"
        );

        string confirmation = Console.ReadLine() ?? "";

        if (!confirmation.Equals(
            "Y",
            StringComparison.OrdinalIgnoreCase))
        {
            AnsiConsole.MarkupLine(
                "\n[#E8D9C0]Cancellation aborted.[/]"
            );

            Pause();
            return;
        }

        string seat = reservationToCancel.Seat.Trim().ToUpper();

        char rowLetter = seat[0];

        int seatNumber = int.Parse(seat.Substring(1));

        int rowIndex;
        int seatIndex;

        if (rowLetter >= 'A' && rowLetter <= 'R')
        {
            rowIndex = rowLetter - 'A';
            seatIndex = seatNumber - 1;
        }
        else
        {
            rowIndex = 18 + (rowLetter - 'S');

            if (seatNumber <= 4)
                seatIndex = seatNumber - 1;
            else
                seatIndex = 21 + (seatNumber - 5);
        }

        reservationToCancel.Screening.Seats[rowIndex, seatIndex] = false;

        reservations.Remove(reservationToCancel);

        FileHandler.SaveReservations(reservations);

        AnsiConsole.Write(
            new Align(
                new Panel(
                    new Markup(
                        "[bold #D4AF65]★ BOOKING CANCELLED ★[/]\n\n" +
                        "[#E8D9C0]Your reservation has been successfully cancelled.[/]"
                    ))
                {
                    Border = BoxBorder.Rounded,
                    BorderStyle = new Style(Color.Grey),
                    Padding = new Padding(2, 1),
                    Expand = false
                },
                HorizontalAlignment.Center
            )
        );

        Pause();
    }


    static void PrintCentered(string text)
    {
        int width = Console.WindowWidth;
        int leftPadding = Math.Max(0, (width - text.Length) / 2);

        Console.WriteLine(new string(' ', leftPadding) + text);
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
        Console.WriteLine();
    }

    class Movie
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }

        public Movie(string title, string genre, int duration, decimal price)
        {
            Title = title;
            Genre = genre;
            Duration = duration;
            Price = price;
        }
    }


    class Screening
    {
        public int ScreeningID { get; set; }
        public Movie Movie { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public int CinemaRoom { get; set; }
        public int BranchID { get; set; }
        public bool[,] Seats { get; set; }

        public Screening(int screeningID, Movie movie,
                         string date, string time, int cinemaRoom, int branchID)
        {
            ScreeningID = screeningID;
            Movie = movie;
            Date = date;
            Time = time;
            CinemaRoom = cinemaRoom;
            BranchID = branchID;

            Seats = new bool[26, 25];
        }

        public string GetScreeningStatus()
        {
            string schedule = Date + " " + Time;

            if (!DateTime.TryParse(
                schedule,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime screeningStart))
            {
                return "Invalid";
            }

            DateTime screeningEnd = screeningStart.AddMinutes(Movie.Duration);
            DateTime now = DateTime.Now;

            if (now < screeningStart)
                return "Upcoming";

            if (now < screeningEnd)
                return "Ongoing";

            return "Completed";
        }

        public void DisplayScreening()
        {
            string branchName = BranchID == 1
                ? "Center Cebu"
                : BranchID == 2
                    ? "Central Bloc"
                    : "Unknown";

            string movieTitle = Movie.Title.Length > 50
                ? Movie.Title.Substring(0, 47) + "..."
                : Movie.Title;

            Console.WriteLine(
                "{0,-6} {1,-50} {2,-14} {3,-14} {4,-10} {5,-23} {6,-10}",
                ScreeningID,
                movieTitle,
                Date,
                Time,
                CinemaRoom,
                branchName,
                GetScreeningStatus()
            );
        }



        public void DisplaySeats()
        {
            Console.WriteLine();

            AnsiConsole.Write(
                new Align(
                    new Panel(
                        new Markup("[bold #D4AF65]SCREEN[/]")
                    )
                    {
                        Border = BoxBorder.None,
                        Padding = new Padding(0, 0),
                        Expand = false
                    },
                    HorizontalAlignment.Center
                )
            );

            AnsiConsole.Write(
                new Align(
                    new Markup("[bold #D4AF65]═══════════════════════════════════════════════════[/]"),
                    HorizontalAlignment.Center
                )
            );

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            for (int row = 0; row < 18; row++)
            {
                char rowLetter = (char)('A' + row);
                string seatRow = $"{rowLetter}   ";

                for (int seat = 0; seat < 17; seat++)
                {
                    if (seat == 4 || seat == 13)
                        seatRow += "       ";

                    seatRow += Seats[row, seat]
                        ? "[XX] "
                        : $"[{seat + 1:00}] ";
                }

                PrintCentered(seatRow);
            }

            Console.WriteLine();

            for (int row = 0; row < 8; row++)
            {
                char rowLetter = (char)('S' + row);
                int actualRow = row + 18;

                string seatRow = $"{rowLetter}   ";

                for (int seat = 0; seat < 4; seat++)
                {
                    seatRow += Seats[actualRow, seat]
                        ? "[XX] "
                        : $"[{seat + 1:00}] ";
                }

                seatRow += "                         ";

                for (int seat = 0; seat < 4; seat++)
                {
                    seatRow += Seats[actualRow, seat + 21]
                        ? "[XX] "
                        : $"[{seat + 5:00}] ";
                }

                PrintCentered(seatRow);
            }

            Console.WriteLine();

            AnsiConsole.Write(
                new Align(
                    new Markup(
                        "[#E8D9C0][bold #D4AF65][[XX]][/] = Booked     " +
                        "[bold #D4AF65][[01]] - [[17]][/] = Available Seats[/]"
                    ),
                    HorizontalAlignment.Center
                )
            );

            Console.WriteLine();
        }

        private void PrintCentered(string text)
        {
            int consoleWidth = Console.WindowWidth;
            int leftPadding = Math.Max(0, (consoleWidth - text.Length) / 2);

            Console.Write(new string(' ', leftPadding));
            Console.WriteLine(text);
        }

    }

    class HistoricalSale
    {
        public int RecordID { get; set; }
        public DateTime Date { get; set; }
        public int BranchID { get; set; }
        public string MovieTitle { get; set; }
        public string Seat { get; set; }
        public decimal Amount { get; set; }

        public HistoricalSale(int recordID, DateTime date, int branchID,
            string movieTitle, string seat, decimal amount)
        {
            RecordID = recordID;
            Date = date;
            BranchID = branchID;
            MovieTitle = movieTitle;
            Seat = seat;
            Amount = amount;
        }
    }

    class Reservation
    {
        public int BookingID { get; set; }
        public Screening Screening { get; set; }
        public string Seat { get; set; }
        public decimal Price { get; set; }
        public int BranchID { get; set; }
        public string CustomerUsername { get; set; }
        public string CustomerName { get; set; }
        public string ProcessedBy { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }

        public Reservation(int bookingID, Screening screening,
           string seat, decimal price,
           string customerUsername,
           string customerName = "",
           string processedBy = "")
        {
            BookingID = bookingID;
            Screening = screening;
            Seat = seat;
            Price = price;
            BranchID = screening.BranchID;
            CustomerUsername = customerUsername;
            CustomerName = customerName;
            ProcessedBy = processedBy;
            PaymentStatus = "Pending";
            PaymentMethod = "None";
        }
    }
    class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public int BranchID { get; set; }

        public User(string username, string password,
                    string role, int branchID)
        {
            Username = username;
            Password = password;
            Role = role;
            BranchID = branchID;
        }
    }

    class FileHandler
    {
        static string userFile = "users.txt";

        public static void SaveUser(User user)
        {
            string record = user.Username + "|" +
                            user.Password + "|" +
                            user.Role + "|" +
                            user.BranchID;

            File.AppendAllText(userFile, record + Environment.NewLine);
        }
        public static List<User> LoadUsers()
        {
            List<User> users = new List<User>();

            if (File.Exists(userFile))
            {
                string[] records = File.ReadAllLines(userFile);

                foreach (string record in records)
                {
                    string[] data = record.Split('|');

                    if (data.Length == 4 &&
                        int.TryParse(data[3], out int branchID))
                    {
                        User user = new User(
                            data[0], data[1], data[2], branchID
                        );

                        users.Add(user);
                    }
                }
            }

            return users;
        }
        static string branchFile = "branches.txt";

        public static void SaveBranch(Branch branch)
        {
            string record = branch.BranchID + "|" +
                            branch.BranchName + "|" +
                            branch.Location;

            File.AppendAllText(branchFile, record + Environment.NewLine);
        }

        public static List<Branch> LoadBranches()
        {
            List<Branch> branches = new List<Branch>();

            if (File.Exists(branchFile))
            {
                string[] records = File.ReadAllLines(branchFile);

                foreach (string record in records)
                {
                    string[] data = record.Split('|');

                    if (data.Length == 3 &&
                        int.TryParse(data[0], out int branchID))
                    {
                        string branchName = data[1];
                        string location = data[2];

                        if (branchID == 1)
                        {
                            branchName = "Cinelect Center Cebu";
                            location = "Cebu City";
                        }
                        else if (branchID == 2)
                        {
                            branchName = "Cinelect Central Bloc";
                            location = "Cebu City";
                        }

                        Branch branch = new Branch(
                            branchID, branchName, location
                        );

                        branches.Add(branch);
                    }
                }

                List<string> updatedRecords = new List<string>();

                foreach (Branch branch in branches)
                {
                    updatedRecords.Add(
                        branch.BranchID + "|" +
                        branch.BranchName + "|" +
                        branch.Location
                    );
                }

                File.WriteAllLines(branchFile, updatedRecords);
            }

            return branches;
        }

        public static void SaveReservations(List<Reservation> reservations)
        {
            List<string> records = new List<string>();

            foreach (Reservation reservation in reservations)
            {
                string record =
                    reservation.BookingID + "|" +
                    reservation.Screening.ScreeningID + "|" +
                    reservation.Seat + "|" +
                    reservation.Price.ToString(CultureInfo.InvariantCulture) + "|" +
                    reservation.BranchID + "|" +
                    reservation.CustomerUsername + "|" +
                    reservation.CustomerName + "|" +
                    reservation.ProcessedBy + "|" +
                    reservation.PaymentStatus + "|" +
                    reservation.PaymentMethod;

                records.Add(record);
            }

            File.WriteAllLines("reservations.txt", records);
        }


        public static List<Reservation> LoadReservations(Screening[] screenings)
        {
            List<Reservation> reservations = new List<Reservation>();

            if (File.Exists("reservations.txt"))
            {
                string[] records = File.ReadAllLines("reservations.txt");

                foreach (string record in records)
                {
                    string[] data = record.Split('|');

                    if ((data.Length == 8 || data.Length == 10) &&
                        int.TryParse(data[0], out int bookingID) &&
                        int.TryParse(data[1], out int screeningID) &&
                        decimal.TryParse(data[3],
                            NumberStyles.Number,
                            CultureInfo.InvariantCulture,
                            out decimal price) &&
                        int.TryParse(data[4], out int branchID))
                    {
                        Screening selectedScreening = null;

                        foreach (Screening screening in screenings)
                        {
                            if (screening.ScreeningID == screeningID)
                            {
                                selectedScreening = screening;
                                break;
                            }
                        }

                        if (selectedScreening == null ||
                            selectedScreening.BranchID != branchID)
                            continue;

                        string seat = data[2].Trim().ToUpper();

                        if (seat.Length < 2 || seat.Length > 3)
                            continue;

                        char rowLetter = seat[0];

                        if (!int.TryParse(seat.Substring(1), out int seatNumber))
                            continue;

                        int rowIndex = -1;
                        int seatIndex = -1;

                        // MAIN SECTIONS: A-R
                        if (rowLetter >= 'A' && rowLetter <= 'R' &&
                            seatNumber >= 1 && seatNumber <= 17)
                        {
                            rowIndex = rowLetter - 'A';
                            seatIndex = seatNumber - 1;
                        }
                        // BACK SECTIONS: S-Z
                        else if (rowLetter >= 'S' && rowLetter <= 'Z' &&
                                 seatNumber >= 1 && seatNumber <= 8)
                        {
                            rowIndex = 18 + (rowLetter - 'S');

                            if (seatNumber <= 4)
                                seatIndex = seatNumber - 1;
                            else
                                seatIndex = 21 + (seatNumber - 5);
                        }
                        else
                        {
                            continue;
                        }

                        if (selectedScreening.Seats[rowIndex, seatIndex])
                            continue;

                        selectedScreening.Seats[rowIndex, seatIndex] = true;

                        Reservation reservation = new Reservation(
                            bookingID,
                            selectedScreening,
                            seat,
                            price,
                            data[5],
                            data.Length == 10 ? data[6] : "",
                            data.Length == 10 ? data[7] : ""
                        );

                        if (data.Length == 10)
                        {
                            reservation.PaymentStatus = data[8];
                            reservation.PaymentMethod = data[9];
                        }
                        else
                        {
                            reservation.PaymentStatus = data[6];
                            reservation.PaymentMethod = data[7];
                        }

                        reservations.Add(reservation);
                    }
                }
            }

            return reservations;
        }


        static string movieFile = "movies.txt";

        public static Movie[] LoadMovies()
        {
            List<Movie> movies = new List<Movie>();

            if (File.Exists(movieFile))
            {
                string[] records = File.ReadAllLines(movieFile);

                foreach (string record in records)
                {
                    string[] data = record.Split('|');

                    if (data.Length == 4 &&
                        int.TryParse(data[2], out int duration) &&
                        decimal.TryParse(data[3],
                            CultureInfo.InvariantCulture, out decimal price))
                    {
                        Movie movie = new Movie(
                            data[0], data[1], duration, price
                        );

                        movies.Add(movie);
                    }
                }
            }

            if (movies.Count == 0)
            {
                movies.Add(new Movie("Spider-Man: Brand New Day", "Action", 145, 250));
                movies.Add(new Movie("Project Hail Mary", "Science Fiction", 156, 220));
                movies.Add(new Movie("Obsession", "Thriller", 109, 280));
                movies.Add(new Movie("The Grand Budapest Hotel", "Comedy", 100, 230));

                SaveMovies(movies.ToArray());
            }

            return movies.ToArray();
        }

        public static void SaveMovies(Movie[] movies)
        {
            List<string> records = new List<string>();

            foreach (Movie movie in movies)
            {
                records.Add(
                    movie.Title + "|" +
                    movie.Genre + "|" +
                    movie.Duration + "|" +
                    movie.Price.ToString(CultureInfo.InvariantCulture)
                );
            }

            File.WriteAllLines(movieFile, records);
        }

        public static List<HistoricalSale> LoadHistoricalSales()
        {
            List<HistoricalSale> sales = new List<HistoricalSale>();

            string filePath = "historical_sales.txt";

            if (!File.Exists(filePath))
                return sales;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                if (parts.Length == 6)
                {
                    sales.Add(new HistoricalSale(
                        int.Parse(parts[0]),
                        DateTime.ParseExact(parts[1], "yyyy-MM-dd",
                            CultureInfo.InvariantCulture),
                        int.Parse(parts[2]),
                        parts[3],
                        parts[4],
                        decimal.Parse(parts[5], CultureInfo.InvariantCulture)
                    ));
                }
            }

            return sales;
        }

        static string screeningFile = "screenings.txt";

        public static Screening[] LoadScreenings(Movie[] movies)
        {
            List<Screening> screenings = new List<Screening>();

            if (File.Exists(screeningFile))
            {
                string[] records = File.ReadAllLines(screeningFile);

                foreach (string record in records)
                {
                    string[] data = record.Split('|');

                    if (data.Length == 6 &&
                        int.TryParse(data[0], out int screeningID) &&
                        int.TryParse(data[4], out int cinemaRoom) &&
                        int.TryParse(data[5], out int branchID))
                    {
                        Movie selectedMovie = null;

                        foreach (Movie movie in movies)
                        {
                            if (movie.Title == data[1])
                            {
                                selectedMovie = movie;
                                break;
                            }
                        }

                        if (selectedMovie != null)
                        {
                            screenings.Add(new Screening(
                                screeningID,
                                selectedMovie,
                                data[2],
                                data[3],
                                cinemaRoom,
                                branchID
                            ));
                        }
                    }
                }
            }

            return screenings.ToArray();
        }

        public static void SaveScreenings(Screening[] screenings)
        {
            List<string> records = new List<string>();

            foreach (Screening screening in screenings)
            {
                string record =
                    screening.ScreeningID + "|" +
                    screening.Movie.Title + "|" +
                    screening.Date + "|" +
                    screening.Time + "|" +
                    screening.CinemaRoom + "|" +
                    screening.BranchID;

                records.Add(record);
            }

            File.WriteAllLines(screeningFile, records);
        }

    }
    class Branch
    {
        public int BranchID { get; set; }
        public string BranchName { get; set; }
        public string Location { get; set; }

        public Branch(int branchID, string branchName, string location)
        {
            BranchID = branchID;
            BranchName = branchName;
            Location = location;
        }
    }
}