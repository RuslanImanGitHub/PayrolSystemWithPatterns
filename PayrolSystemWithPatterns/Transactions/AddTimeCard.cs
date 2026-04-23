using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class AddTimeCard : Transaction
    {
        public int id;
        public DateTime date;
        public double hours;
        public AddTimeCard(int id, DateTime date, double hours)
        {
            this.id = id;
            this.date = date;
            this.hours = hours;
        }
        public void Execute()
        {
            var employee = PayrollDatabase.GetEmployee(this.id);
            if (employee != null) 
            {
                var hourlyClassification = employee.PaymentClassification as HourlyClassification;
                if (hourlyClassification != null) 
                {
                    hourlyClassification.AddTimeCard(new TimeCard(date, hours));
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
