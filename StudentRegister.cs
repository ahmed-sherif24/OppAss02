using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OppAss02
{
    public class StudentRegister
    {
        private string[] names = new string[5];

        public string this[int index]
        {
            get { return names[index]; }
            set { names[index] = value; }
        }
        // another indexer
        public string? this[string keyword]
        {
            get
            {
                foreach (string name in names)
                {
                    if (name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        return name;
                    }
                    
                }
                return null;
            }
        }

    }
}
