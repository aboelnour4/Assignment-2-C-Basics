using System.Drawing;
using System.Dynamic;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_2_C__Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Q1

            //Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a
            //variable of type object.Print it.
            //Book b1 = new Book();

            //b1.Title = "Clean Code";
            //b1.Pages = 464;

            //object obj = b1;

            //Console.WriteLine(b1.Title);
            //Console.WriteLine(b1.Pages);



            #endregion

            #region Q2

            //Using the Book class above, print the result of calling ToString(), Equals() (compare book with
            //itself), GetHashCode(), and GetType() on book.

            //Book book = new Book();

            //book.Title = "Clean Code";
            //book.Pages = 464;

            //Console.WriteLine(book.ToString());

            //Console.WriteLine(book.Equals(book));

            //Console.WriteLine(book.GetHashCode());

            //Console.WriteLine(book.GetType());


            #endregion

            #region Q3
            //Q03.Look at the line below.Is it a compile - time error, a runtime error, or a logical error? Fix it.
            //int pages = "464";

            // Compile - Time Error

            // int pages = 464;

            #endregion

            #region Q4
            //int x = 10;
            //int y = 0;

            //try
            //{
            //    Console.WriteLine(x / y);
            //}
            //catch
            //{
            //    Console.WriteLine("Cannot divide by zero");
            //}
            //finally
            //{
            //    Console.WriteLine("Done");
            //}



            #endregion

            #region Q5

            //Q05.  Declare an int pages = 300; then store it in a double variable without using a cast.



            //int pages = 300;

            //double totalPages = pages;

            //Console.WriteLine(totalPages);

            #endregion

            #region Q6
            //Q06.Declare a double price = 49.99; then convert it into an int using a cast.

            //double price = 49.99;

            //int newPrice = Convert.ToInt32(price);

            //Console.WriteLine(newPrice);
            #endregion



            #region Q7

            //Q07.Given string pagesText = "464";, convert it into an int using the Convert class.


            //string pagesText = "464";

            //int pages = Convert.ToInt32(pagesText);

            //Console.WriteLine(pages);
            #endregion

            #region Q8

            //Given string yearText = "2023";, convert it using int.Parse().Then given string badText = "abc";,
            //use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.

            //string yearText = "2023";
            //int year = int.Parse(yearText);

            //Console.WriteLine(year);

            //string badText = "abc";

            //try
            //{
            //    int number = int.Parse(badText);
            //    Console.WriteLine(number);
            //}
            //catch
            //{
            //    Console.WriteLine("Invalid number");
            //}
            #endregion

            #region Q9

            //Given int pages = 464;, convert it into a string using ToString() and print its type using GetType()
            //to prove it's now a string.

            //int pages = 464;

            //string pagesText = pages.ToString();

            //Console.WriteLine(pagesText);
            //Console.WriteLine(pagesText.GetType());



            #endregion

            #region Q10


            int copies = 100;

            object obj = copies;

            int newCopies = (int)obj;

            Console.WriteLine(copies);
            Console.WriteLine(newCopies);



            #endregion


















        }





























    }
    }

