using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class ServiceCharge
    {
        public DateTime date { get; set; }
        public double charge { get; set; }

        public ServiceCharge(DateTime date, double charge)
        {
            this.date = date;
            this.charge = charge;
        }
    }
}
