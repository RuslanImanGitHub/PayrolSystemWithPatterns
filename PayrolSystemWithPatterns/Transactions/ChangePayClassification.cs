using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public abstract class ChangePayClassification : ChangeEmployee
    {
        protected abstract PaymentClassification Classification { get; }
        protected abstract PaymentSchedule Schedule { get; }
        public ChangePayClassification(int id) : base(id)
        { }
        protected override void Change(Employee employee)
        {
            employee.PaymentClassification = Classification;
            employee.PaymentSchedule = Schedule;
        }
    }
}
