using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class HoldMethod : PaymentMethod
    {
        public HoldMethod() { }

        public void Pay(PayCheck paycheck)
        {
            throw new NotImplementedException();
        }
    }
}
