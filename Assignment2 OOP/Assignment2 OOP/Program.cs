using System.IO;

namespace Assignment2_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1(a)
            //Owner and Balance are public fields anyone can do change them.

            //Q1(b)
            //Make fields private.Create properties like Owner and Balance with validation.

            //Q1(c)
            //You lose control of your data anyone can put wrong values.
            //Hard to add rules because everyone directly edits fields.

            //Q2
            //Field -> a variable inside a class usually private
            //Property -> lika a door to access a field using get / set

            /*public double PriceAfterTax{
            get { return price * 1.14; }}*/

            //Q3(A)
            //It’s called an Indexer.   

            //Q3(B)
            //This problem beacuse The array size is 5 so index 10 causes IndexOutOfRangeException.

            //Q3(C)
            // Yes overload indexers with different parameter types or different number of parameters.

            //Q4(A)
            //static means it belongs to the class not each object.
            //So all Order objects share the same TotalOrders.

            //Q4(B)
            //NO Because Item needs a specific object and static methods don't have this.

            Cinema cinema = new Cinema();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"--- Enter Ticket {i + 1} ---");

                Console.Write("Movie Name: ");
                string movieName = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                int typeInput = int.Parse(Console.ReadLine());
                TicketType type = (TicketType)typeInput;

                Console.Write("Seat Row: ");
                char row = char.Parse(Console.ReadLine().ToUpper());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                SeatLocation seat = new SeatLocation(row, number);
                Ticket t = new Ticket(movieName, type, seat, price);

                cinema.AddTicket(t);
                Console.WriteLine();
            }

            Console.WriteLine("=== Tickets Stored (using indexer) ===");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(cinema[i]);
            }

            Console.Write("\nEnter movie name to search: ");
            string search = Console.ReadLine();
            Ticket found = cinema.GetMovieByName(search);

            if (found != null)
                Console.WriteLine("Found: " + found.ToString());
            else
                Console.WriteLine("Not Found.");

            Console.WriteLine("\nTotal Tickets Sold: " + Ticket.GetTotalTicketsSold());

            Console.WriteLine("Booking Ref 1: " + BookingHelper.GenerateBookingReference());
            Console.WriteLine("Booking Ref 2: " + BookingHelper.GenerateBookingReference());

            double discountedTotal = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine("Group Discount (5 tickets x 80): " + discountedTotal);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadLine();
        }
    }
}
