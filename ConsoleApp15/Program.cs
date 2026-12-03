using System;

// Declare an enum Genre { Fiction, NonFiction, Science }
enum Genre { Fiction, NonFiction, Science }

class Book
{
    // Add a private string password = "secret"; field to Book
    private string password = "secret";

    // Add an internal int copiesInStock = 5; field to Book
    internal int copiesInStock = 5;

    // Add a public string Title; field to Book
    public string Title;

    // Add a Genre property to Book
    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        // Try to print password from Main. What happens, and why?
        // Console.WriteLine(book.password);
        // Error CS0122: private members are only accessible inside their own class.

        // Print copiesInStock from Main. Does it compile? Why?
        Console.WriteLine(book.copiesInStock);
        // Yes, internal means accessible anywhere in the same project.

        // Set Title and print it from Main
        book.Title = "C# Basics";
        Console.WriteLine(book.Title);

        // Assign Genre.Science to the Genre property and print it
        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);

        // Print the int value of each Genre by casting to int
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        // Cast int genreNumber = 1 into a Genre and print it
        int genreNumber = 1;
        Console.WriteLine((Genre)genreNumber);

        // Convert Genre.Fiction to a string using ToString() and print it
        Genre genre = Genre.Fiction;
        Console.WriteLine(genre.ToString());

        // Convert "Science" into a Genre using Enum.Parse() and print it
        string genreText = "Science";
        Console.WriteLine((Genre)Enum.Parse(typeof(Genre), genreText));

        // Use Enum.TryParse() on "Mystery", print "Unknown genre" if it fails
        string badText = "Mystery";
        if (Enum.TryParse(badText, out Genre result))
            Console.WriteLine(result);
        else
            Console.WriteLine("Unknown genre");
    }
}