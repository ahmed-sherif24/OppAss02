using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OppAss02
{
    public class Ticket
    {
        private string _movieName;
        private double _price;
        public static int ticketCounter = 0;
        public int TicketId {  get; private set; }
        public string MovieName
        {
            get 
            { 
                return _movieName; 
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _movieName = value;
            }
        }


        public TicketType Type { get; set; }
        public SeatNumber Seat { get; set; }

        public double Price
        {
            get { return _price; }
            set
            {
                if (value > 0)
                    _price = value;
            }
        }

        public double PriceAfterTax => Price + (Price * 0.14);






        public Ticket(string name, TicketType type, SeatNumber seat , double price)
        {
            MovieName = name;
            Type = type;
            Seat = seat;
            Price = price;

            ticketCounter++;
            TicketId = ticketCounter;

        }
        public Ticket(string name)
            :this(name, TicketType.Standard,new SeatNumber('A',1), 50)
        {
            
        }




        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public double ApplyDiscount(double discount)
        {
            return Price-=discount; 
        }
        public void PrintTicket()
        {
            Console.WriteLine("============== Ticket Info ==============");

            Console.WriteLine($"Movie Name : {MovieName}");
            Console.WriteLine($"Type       : {Type}");
            Console.WriteLine($"Seat       : {Seat.Row}{Seat.Number}");
            Console.WriteLine($"Price      : {Price}");
            Console.WriteLine($"Total (14% tax) : {PriceAfterTax}");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("============== After Discount ==============");
            
            Console.WriteLine($"Movie Name : {MovieName}");
            Console.WriteLine($"Type       : {Type}");
            Console.WriteLine($"Seat       : {Seat.seatInfo}");
            Console.WriteLine($"Price      : {Price}");
            Console.WriteLine($"Total (14% tax) : {PriceAfterTax}");
        }


    }
}
