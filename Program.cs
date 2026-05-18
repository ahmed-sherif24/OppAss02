using System.IO;
using System.Runtime.Intrinsics.X86;

namespace OppAss02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part01:
            #region q01:
            //Owner and Balance are public fields, so anyone can change them directly.
            //Withdraw() does not check if balance is enough or if amount is valid.
            // fix :
            // Make fields private
            //Use properties to control access
            //Add validation inside Withdraw()

            // c) Why public fields are bad
            //Because they allow uncontrolled access to data
            // code => look to Class1 file 
            #endregion
            #region q02:

            //Difference between field and property
            //Field → stores data directly.
            //Property → controls access to data using get and set.
            // example of read only => look to Class1 file 
            #endregion
            #region q03:
            //What is `this[int index]` called? Explain its purpose.
            //It is called an indexer.
            //It allows objects to be accessed like arrays:

            //What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
            //It causes IndexOutOfRangeException.
            // make it saver => Check if index is within array limits before accessing it.

            //Check if index is within array limits before accessing it.
            // yes 
            // can make an indexer for search  => example in StudentRegisters file 
            #endregion
            #region q04:
            // a) What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?
            //TotalOrders belongs to the class itself, shared by all objects.
            //Item belongs to each object separately.

            // b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
            //No => Because Item is non-static and needs an object instance to access it. 


            #endregion
            #endregion

            #region part02:

            Cinema cinema = new Cinema();

            
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Ticket {i + 1}");

                Console.Write("Movie Name: ");
                string name = Console.ReadLine();

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Console.Write("Seat Row: ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Ticket Type (0 Standard, 1 VIP): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                SeatNumber seat = new SeatNumber(row, number);

                Ticket t = new Ticket(name, type, seat, price);
                cinema.AddTicket(t);

                Console.WriteLine();
            }

            
            for (int i = 0; i < 3; i++)
            {
                Ticket t = cinema[i];

                if (t != null)
                {
                    Console.WriteLine("=========== Ticket ===========");
                    Console.WriteLine($"ID: {t.TicketId}");
                    Console.WriteLine($"Movie: {t.MovieName}");
                    Console.WriteLine($"Type: {t.Type}");
                    Console.WriteLine($"Seat: {t.Seat.seatInfo}");
                    Console.WriteLine($"Price: {t.Price}");
                    Console.WriteLine($"Price After Tax: {t.PriceAfterTax}");
                }
            }

          
            Console.Write("\nEnter movie name to search: ");
            string search = Console.ReadLine();

            Ticket result = cinema[search];

            if (result != null)
                Console.WriteLine($"Found: {result.MovieName} - ID {result.TicketId}");
            else
                Console.WriteLine("Not found");

            
            Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            
            Console.WriteLine(BookingHelper.GenerateBookingReference());
            Console.WriteLine(BookingHelper.GenerateBookingReference());

            
            double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($" Group Total: {groupTotal}");

            #endregion
        }
    }
}
