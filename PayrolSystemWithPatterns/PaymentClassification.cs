using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public interface PaymentClassification
    {
        double CalculatePay(PayCheck paycheck);
        public bool IsInPayPeriod(DateTime date, PayCheck paycheck)
        {
            var payPeriodStartDate = paycheck.PayPeriodStartDate;
            var payPeriodEndDate = paycheck.PayPriodEnddate;
            return (date >= payPeriodStartDate) && (date <= payPeriodEndDate);
        }
    }
}
