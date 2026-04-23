using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class CommissionedClassification : PaymentClassification
    {
        public double salary;
        public double commissionRate;
        public Dictionary<DateTime, SalesReciept> salesReciepts;

        public CommissionedClassification(double salary, double commissionRate)
        {
            this.salary = salary;
            this.commissionRate = commissionRate;
        }
        public void AddSalesReciept(SalesReciept salesReciept)
        {
            salesReciepts.Add(salesReciept.Date, salesReciept);
        }
        public SalesReciept GetSalesReciept(DateTime dateTime)
        {
            return salesReciepts[dateTime];
        }

        public double CalculatePay(PayCheck paycheck)
        {
            throw new NotImplementedException();
        }
    }
}
