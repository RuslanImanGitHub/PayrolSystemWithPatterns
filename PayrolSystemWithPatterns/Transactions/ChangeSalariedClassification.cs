using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeSalariedClassification : ChangePayClassification
    {
        private readonly double salary;
        public ChangeSalariedClassification(int id, double salary) : base(id)
        {
            this.salary = salary;
        }

        protected override PaymentClassification Classification
        {
            get { return new SalariedClassification(salary); }
        }

        protected override PaymentSchedule Schedule
        {
            get { return new MonthlySchedule(); }
        }
    }
}
