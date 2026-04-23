using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class DirectMethod : PaymentMethod
    {
        private readonly string bank;
        private readonly string account;

        public DirectMethod(string bank, string account)
        {
            this.bank = bank;
            this.account = account;
        }

        public void Pay(PayCheck paycheck)
        {
            throw new NotImplementedException();
        }
    }
}
