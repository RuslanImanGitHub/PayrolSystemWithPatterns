using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class SalesReciept
    {
        public readonly DateTime date;
        public readonly double amount;

        public SalesReciept(DateTime date, double amount)
        {
            this.date = date;
            this.amount = amount;
        }
        public DateTime Date { get { return date; } }
        public double Amount { get { return amount; } }

    }
}
