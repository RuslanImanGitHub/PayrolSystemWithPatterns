using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class MailMethod : PaymentMethod
    {
        private readonly string address;
        private readonly PayCheck payCheck;

        public MailMethod(string address, PayCheck payCheck)
        {
            this.address = address;
            this.payCheck = payCheck;
        }

        public void Pay(PayCheck payCheck)
        {
            throw new NotImplementedException();
        }
    }
}
