using System;
using System.Collections.Generic;

namespace CinemaManagementSystem
{
    // 1. Interface (Lec 7: Contract for displayable objects)
    interface IDisplayable
    {
        void DisplayInfo();
    }

    // 2. Screen Class (Lec 2, 3, 4: Encapsulation & Validation)
    class Screen
    {
        public int ScreenNumber { get; private set; }
        public int Capacity { get; private set; }

        public Screen(int screenNumber, int capacity)
        {
            ScreenNumber = screenNumber > 0 ? screenNumber : 1;
            Capacity = capacity > 0 ? capacity : 50;
        }
    }

    // 3. Movie Class (Lec 5: HAS-A Screen)
    class Movie : IDisplayable
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public decimal Price { get; private set; }
        public Screen Hall { get; private set; }

        public Movie(int id, string title, decimal price, Screen hall)
        {
            Id = id;
            Title = string.IsNullOrWhiteSpace(title) ? "Untitled" : title;
            Price = price > 0 ? price : 60;
            Hall = hall;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"[{Id}] {Title} | Price: {Price} EGP | Hall: {Hall.ScreenNumber}");
        }
    }

    // 4. Inheritance: Person -> Customer (Lec 6: IS-A + base constructor)
    class Person
    {
        public string Name { get; private set; }

        public Person(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Guest" : name;
        }
    }

    class Customer : Person, IDisplayable
    {
        public string Phone { get; private set; }

        public Customer(string name, string phone) : base(name)
        {
            Phone = phone;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Customer: {Name} | Phone: {Phone}");
        }
    }

    // 5. Abstract Class Ticket (Lec 7: Abstraction)
    abstract class Ticket : IDisplayable
    {
        public int TicketId { get; private set; }
        public Movie Movie { get; private set; }
        public Customer Customer { get; private set; }

        public Ticket(int ticketId, Movie movie, Customer customer)
        {
            TicketId = ticketId;
            Movie = movie;
            Customer = customer;
        }

        public abstract decimal CalculatePrice();

        public void DisplayInfo()
        {
            Console.WriteLine($"Ticket #{TicketId} | Movie: {Movie.Title} | Customer: {Customer.Name} | Total: {CalculatePrice()} EGP");
        }
    }

    // 6. Derived Ticket Classes (Lec 7: Override & Polymorphism)
    class NormalTicket : Ticket
    {
        public NormalTicket(int id, Movie movie, Customer customer) : base(id, movie, customer) { }

        public override decimal CalculatePrice()
        {
            return Movie.Price;
        }
    }

    class VIPTicket : Ticket
    {
        public VIPTicket(int id, Movie movie, Customer customer) : base(id, movie, customer) { }

        public override decimal CalculatePrice()
        {
            return Movie.Price * 1.5m;
        }
    }

    // 7. Cinema Class - جزئك (Lec 5: Aggregation & One-to-Many Lists)
    class Cinema
    {
        public string Name { get; private set; }
        private List<Movie> movies = new List<Movie>();
        private List<Ticket> tickets = new List<Ticket>();

        public Cinema(string name)
        {
            Name = name;
        }

        public void AddMovie(Movie movie)
        {
            movies.Add(movie);
        }

        public void ShowMovies()
        {
            Console.WriteLine($"\n--- {Name} Movies ---");
            foreach (Movie m in movies)
                m.DisplayInfo();
        }

        public Movie FindMovie(int id)
        {
            foreach (Movie m in movies)
            {
                if (m.Id == id)
                    return m;
            }
            return null;
        }

        public void BookTicket(int ticketId, Movie movie, Customer customer, bool isVip)
        {
            // Polymorphism: Ticket reference pointing to NormalTicket or VIPTicket
            Ticket newTicket;
            if (isVip)
                newTicket = new VIPTicket(ticketId, movie, customer);
            else
                newTicket = new NormalTicket(ticketId, movie, customer);

            tickets.Add(newTicket);
            Console.WriteLine($"Booked Successfully! Price = {newTicket.CalculatePrice()} EGP");
        }

        public void ShowTickets()
        {
            Console.WriteLine("\n--- Booked Tickets ---");
            foreach (Ticket t in tickets)
                t.DisplayInfo();
        }
    }

    // 8. Program Entry Point (Lec 2)
    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema("Vox Cinema");

            cinema.AddMovie(new Movie(1, "Avengers", 100, new Screen(1, 50)));
            cinema.AddMovie(new Movie(2, "Inception", 120, new Screen(2, 40)));

            int nextTicketId = 1;

            while (true)
            {
                Console.WriteLine("\n1. Show Movies  2. Book Ticket  3. Show Tickets  0. Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    cinema.ShowMovies();
                }
                else if (choice == "2")
                {
                    cinema.ShowMovies();
                    Console.Write("Enter Movie ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Movie selectedMovie = cinema.FindMovie(id);

                    if (selectedMovie == null)
                    {
                        Console.WriteLine("Movie not found!");
                        continue;
                    }

                    Console.Write("Customer Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Customer Phone: ");
                    string phone = Console.ReadLine();
                    Customer customer = new Customer(name, phone);

                    Console.Write("VIP Ticket? (y/n): ");
                    bool isVip = Console.ReadLine().ToLower() == "y";

                    cinema.BookTicket(nextTicketId++, selectedMovie, customer, isVip);
                }
                else if (choice == "3")
                {
                    cinema.ShowTickets();
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }
    }
}