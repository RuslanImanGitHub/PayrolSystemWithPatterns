using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class BiweeklySchedule : PaymentSchedule
    {
        public bool IsPayDate(DateTime payDate)
        {
            return IsTwoWeeksBeforePreviousMonth(payDate);
        }
        private bool IsTwoWeeksBeforePreviousMonth(DateTime date)
        {
            int monthOne = date.Month;
            int monthTwo = date.AddDays(-14).Month;
            return (monthOne != monthTwo);
        }
    }
}
