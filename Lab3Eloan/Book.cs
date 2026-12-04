namespace Lab3Eloan
{
    /// <summary>
    /// Represents a book in a small library.
    /// UML:
    /// +-------------------------------------------+
    /// | Book                                      |
    /// +-------------------------------------------+
    /// | + Title : string                          |
    /// | + Author : string                         |
    /// | + Pages : int                             |
    /// | + Price : double                          |
    /// | + IsAvailable : bool                      |
    /// +-------------------------------------------+
    /// | + Book()                                  |
    /// | + Book(title, author, pages, price)       |
    /// | + DisplayInfo() : void                    |
    /// | + Borrow() : bool                         |
    /// | + ReturnBook() : void                     |
    /// | + ApplyDiscount(percent : double) : double|
    /// +-------------------------------------------+
    /// </summary>
    public class Book
    {
        // ===== Private fields (used by the full getter/setter below) =====
        private int _pages;
        private double _price;

        // ===== Properties =====

        // Auto-implemented properties (short getter/setter)
        public string Title { get; set; }
        public string Author { get; set; }

        // Full property with explicit getter/setter:
        // the setter rejects negative values
        public int Pages
        {
            get { return _pages; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Pages cannot be negative. Set to 0.");
                    _pages = 0;
                }
                else
                {
                    _pages = value;
                }
            }
        }

        // Full property with explicit getter/setter:
        // the setter rejects negative prices
        public double Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price cannot be negative. Set to 0.");
                    _price = 0;
                }
                else
                {
                    _price = value;
                }
            }
        }

        // Read-only from outside: only the class methods can change it
        public bool IsAvailable { get; private set; }

        // ===== Constructors =====

        // Default constructor
        public Book()
        {
            Title = "Unknown";
            Author = "Unknown";
            Pages = 0;
            Price = 0.0;
            IsAvailable = true;
        }

        // Parameterized constructor
        public Book(string title, string author, int pages, double price)
        {
            Title = title;
            Author = author;
            Pages = pages;
            Price = price;
            IsAvailable = true;
        }

        // ===== Methods =====

        // Prints all the book information to the console
        public void DisplayInfo()
        {
            Console.WriteLine($"Title     : {Title}");
            Console.WriteLine($"Author    : {Author}");
            Console.WriteLine($"Pages     : {Pages}");
            Console.WriteLine($"Price     : {Price:C}");
            Console.WriteLine($"Available : {(IsAvailable ? "Yes" : "No")}");
        }

        // Borrows the book if it is available. Returns true on success.
        public bool Borrow()
        {
            if (!IsAvailable)
            {
                Console.WriteLine($"Sorry, \"{Title}\" is already borrowed.");
                return false;
            }

            IsAvailable = false;
            Console.WriteLine($"You borrowed \"{Title}\".");
            return true;
        }

        // Gives the book back to the library
        public void ReturnBook()
        {
            IsAvailable = true;
            Console.WriteLine($"\"{Title}\" has been returned.");
        }

        // Returns the price after a discount (percent between 0 and 100)
        public double ApplyDiscount(double percent)
        {
            if (percent < 0 || percent > 100)
            {
                Console.WriteLine("Invalid discount, price unchanged.");
                return Price;
            }

            return Price - (Price * percent / 100);
        }
    }
}
