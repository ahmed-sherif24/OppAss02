using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OppAss02
{
    public class Order
    {
        public static int TotalOrders = 0;
        public string Item;

        public Order(string item)
        {
            Item = item;
            TotalOrders++;
        }

    }
}
