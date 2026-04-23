using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeDirectPayment : ChangePayMethod
    {
        protected readonly string bank;
        protected readonly string account;
        public ChangeDirectPayment(int id, string bank, string account) : base(id)
        {
            this.bank = bank;
            this.account = account;
        }

        protected override PaymentMethod PaymentMethod
        {
            get { return new DirectMethod(bank, account); }
        }
    }
}
