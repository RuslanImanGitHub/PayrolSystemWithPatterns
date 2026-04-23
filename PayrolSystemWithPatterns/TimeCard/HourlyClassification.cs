using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class HourlyClassification : PaymentClassification
    {
        public Dictionary<DateTime,TimeCard> timeCards;
        public double hourlyRate;

        public HourlyClassification(double hourlyRate)
        {
            this.hourlyRate = hourlyRate;
        }
        public void AddTimeCard(TimeCard timeCard)
        {
            timeCards.Add(timeCard.Date, timeCard);
        }
        public TimeCard GetTimeCard(DateTime dateTime)
        {
            return timeCards[dateTime];
        }

        public double CalculatePay(PayCheck paycheck)
        {
            double totalPay = 0.0;
            foreach(var timeCard in timeCards.Values)
            {
                if(IsInPayPeriod(timeCard, paycheck.PayDate))
                {
                    totalPay += CalculatePayForTimeCard(timeCard);
                }
            }
            return totalPay;
        }
        private bool IsInPayPeriod(TimeCard card, DateTime payPeriod)
        {
            var payPeriodEndDate = payPeriod;
            var payPeriodStartDate = payPeriod.AddDays(-5);
            bool result = card.Date <= payPeriodEndDate && card.Date >= payPeriodStartDate;
            return result;
        }
        private double CalculatePayForTimeCard(TimeCard card)
        {
            var overtimeHours = Math.Max(0.0, card.Hours - 8);
            var normalHours = card.Hours - overtimeHours;
            return hourlyRate * normalHours + hourlyRate*1.5 * overtimeHours;
        }
    }
}
