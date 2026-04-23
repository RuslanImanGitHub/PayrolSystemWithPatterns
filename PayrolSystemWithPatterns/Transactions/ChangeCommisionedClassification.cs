using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeCommisionedClassification : ChangePayClassification
    {
        private readonly double salary;
        private readonly double commissionRate;
        public ChangeCommisionedClassification(int id, double salary, double commissionRate) : base(id)
        {
            this.salary = salary;
            this.commissionRate = commissionRate;
        }

        protected override PaymentClassification Classification
        {
            get { return new CommissionedClassification(salary, commissionRate); }
        }

        protected override PaymentSchedule Schedule
        {
            get { return new BiweeklySchedule(); }
        }
    }
}
