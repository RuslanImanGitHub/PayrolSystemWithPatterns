using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public interface PaymentMethod
    {
        public void Pay(PayCheck paycheck);
    }
}
