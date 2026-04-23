using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class PayCheck
    {
        public DateTime PayDate { get; set; }
        public DateTime PayPeriodStartDate { get; set; }
        public DateTime PayPriodEnddate { get; set; }
        public double GrossPay { get; set; }
        public double Deduction { get; set; }
        public double NetPay { get; set; }
        public PayCheck(DateTime payDate, double grossPay, double deduction, double netPay)
        {
            this.PayPriodEnddate = payDate;
            this.GrossPay = grossPay;
            this.Deduction = deduction;
            this.NetPay = netPay;
        }
        public PayCheck(DateTime payDate)
        {
            this.PayPriodEnddate = payDate;
        }
    }
}
