using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class TimeCard
    {
        public readonly DateTime date;
        public readonly double hours;

        public TimeCard(DateTime date, double hours)
        {
            this.date = date;
            this.hours = hours;
        }
        public DateTime Date { get { return date; } }
        public double Hours { get { return hours; } }
        
    }
}
