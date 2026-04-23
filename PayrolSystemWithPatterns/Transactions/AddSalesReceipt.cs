using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class AddSalesReceipt : Transaction
    {
        public int id;
        public DateTime date;
        public double amount;

        public AddSalesReceipt(int id, DateTime date, double amount)
        {
            this.id = id;
            this.date = date;
            this.amount = amount;
        }


        public void Execute()
        {
            var employee = PayrollDatabase.GetEmployee(this.id);
            if (employee != null)
            {
                var hourlyClassification = employee.PaymentClassification as CommissionedClassification;
                if (hourlyClassification != null)
                {
                    hourlyClassification.AddSalesReciept(new SalesReciept(date, amount));
                }
                else
                {
                    throw new InvalidOperationException("Tried to add timecard to non-hourly employee");
                }
            }
            else
            {
                throw new InvalidOperationException("No such employee");
            }
        }

        public void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
