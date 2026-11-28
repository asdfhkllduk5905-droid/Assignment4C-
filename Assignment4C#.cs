using System.ComponentModel;
using System.Globalization;

namespace Session4
{
    internal class Program
    {



        //Q3:Write a method called PrintWelcomeMessage that takes no parameters and prints
        //"Welcome to the Library!".Call it from Main.
       
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }


        //Q:4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        //Q:5
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        //Q:6
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        //Q:7
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }
        //Q:8
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        //Q:9
        static bool TryGetPrice(string title, out double pricce)
        {
            if (title == "Clean Code")
            {
                pricce = 25.5;
                return true;
            }
            else
            {
                pricce = 0;
                return false;
            }
        }  //Q:10
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title} ,Pages: {pages}");

        }

        //Q:12
        static void PrintAllTitles(params string[] titles)
        {

            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }

        }




            static void Main()
        {
            //Q1:Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
            //the second price(index 1).

            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);//40

            //Q2:Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            //shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.

            int[,] shelfCopies =
            {
                {3,5 },
                {1,4 }

            };
            Console.WriteLine(shelfCopies[1, 0]);//1

            //Q:3
            PrintWelcomeMessage();//Welcome to the Library!

            //Q4:Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
            // "Clean Code".


            PrintBookTitle("Clean Code");//Book title: Clean Code
                                         //Q5:Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
                                         //int pages = 400; and print pages afterward. What do you expect to see, and why?

                int pages = 400;
                AddBonusPages(pages);
                Console.WriteLine(pages);//400;as it passing by value it took a version .

                //Q:6 Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
                // with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
                //see, and why?

                double[] price = { 25.5, 40.0 };
                ApplyDiscount(price);
                Console.WriteLine(price[0]);//20.5 as i works on reference (array)

                //Q7: Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
                //  Call it and print pages afterward. How is the result different from question 5 ?

                int pagesRef = 400;
                AddBonusPagesByRef(ref pagesRef);
                Console.WriteLine(pagesRef);//450;as it passing by ref;ref passes the variable itself

            //Q8: Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            // new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward.


            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);

            //Q9:Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            // price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
            //and print the price if found

            string daily = "Clean Code";
            double pricce;
            bool flag = TryGetPrice(daily, out pricce);
            Console.WriteLine(flag);
            Console.WriteLine(pricce);

            //Q10:Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
            // it once with only a title, and once passing both a title and pages.

            PrintBookInfo("Sharks");
            PrintBookInfo("Dolphins", 450);

            //Q11:Using the PrintBookInfo method from the question above, call it by naming the
            // parameters, passing pages before title.

            PrintBookInfo(pages: 500, title: "THE END");

            //Q12:Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            // Call it with three book titles.

            PrintAllTitles("kali", "poor boy", "the sea");
        }
        //"*****************final*******************"


    }


}

