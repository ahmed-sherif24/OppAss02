using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OppAss02
{
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];
       
        public Ticket this[int index]
        {
            get
            {
                if (!IsIndexValid(index))
                    return null;
                
                return tickets[index];

            }
            set
            {
                if (!IsIndexValid(index))
                    return;
                tickets[index] = value;
                
            }

            
        }
        public Ticket this[string keyword]
        {
                get
                { 
                    foreach (var ticket in tickets)
                    {
                        if(ticket.MovieName.Contains(keyword,StringComparison.OrdinalIgnoreCase))
                        {
                            return ticket;
                        }

                    }
                return null;
                }
        }

        public bool AddTicket(Ticket ticket)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = ticket;
                    return true;
                }
            }
            return false;
        }

        private bool IsIndexValid (int index)
        {
            if (index < 0 || index >= 20)
            {
                
                return false;

            }
            return true;
        }
    }
}
