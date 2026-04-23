using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeHoldPayment : ChangePayMethod
    {
        public ChangeHoldPayment(int id) : base(id)
        { }
        protected override PaymentMethod PaymentMethod
        {
            get { return new HoldMethod(); }
        }
    }
}
