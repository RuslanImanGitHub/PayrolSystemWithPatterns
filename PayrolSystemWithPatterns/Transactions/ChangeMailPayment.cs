using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeMailPayment : ChangePayMethod
    {
        private readonly string address;
        public ChangeMailPayment(int id, string address) : base(id)
        {
            this.address = address;
        }
        protected override PaymentMethod PaymentMethod
        {
            get { return new MailMethod(address); }
        }
    }
}
