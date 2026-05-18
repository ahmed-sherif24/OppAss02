using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OppAss02
{
    public class Class1
    {
        private string _owner;
        private double _balance;

        public double TaxAmount => _balance * 0.14; // read only 
        public void Withdraw(double amount)
        {
            if (amount < 0 || amount > _balance)
                throw new ArgumentException("can not do this process");
             _balance -= amount;
        }

    }
}
