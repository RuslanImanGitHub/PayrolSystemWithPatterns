using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeHourlyClassification : ChangePayClassification
    {
        private readonly double hourlyRate;
        public ChangeHourlyClassification(int id, double hourlyRate) : base(id)
        {
            this.hourlyRate = hourlyRate;
        }

        protected override PaymentClassification Classification 
        { 
            get { return new HourlyClassification(this.hourlyRate); } 
        }

        protected override PaymentSchedule Schedule
        {
            get { return new WeeklySchedule(); }
        }
    }
}
