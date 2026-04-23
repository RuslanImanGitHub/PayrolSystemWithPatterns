using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public abstract class ChangePayMethod : ChangeEmployee
    {
        protected abstract PaymentMethod PaymentMethod { get; }
        public ChangePayMethod(int id) : base(id)
        { }
        protected override void Change(Employee employee)
        {
            employee.PaymentMethod = PaymentMethod;
        }
    }
}
