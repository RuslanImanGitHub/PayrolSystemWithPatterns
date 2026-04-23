using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class DateUtil
    {
        public static bool IsInPayPeriod(DateTime date, DateTime startDate, DateTime endDate)
        {
            return (date >= startDate) && (date <= endDate);
        }
    }
}
