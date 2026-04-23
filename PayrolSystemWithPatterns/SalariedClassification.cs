using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class SalariedClassification : PaymentClassification
    {
        public double salary;

        public SalariedClassification(double salary) 
        {
            this.salary = salary;
        }

        public double CalculatePay(PayCheck paycheck)
        {
            throw new NotImplementedException();
        }
    }
}
