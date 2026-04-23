using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class AddHourlyEmployee : AddEmployee
    {
        public double hourlyRate;
        public AddHourlyEmployee(int id, string name, string address, double hourlyRate) : base(id, name, address) 
        {
            this.hourlyRate = hourlyRate;
        }

        protected override PaymentClassification MakeClassification()
        {
            return new HourlyClassification(hourlyRate);
        }

        protected override PaymentSchedule MakeSchedule()
        {
            return new WeeklySchedule();
        }
    }
}
