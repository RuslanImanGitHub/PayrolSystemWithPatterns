using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class UnionAffiliation : Affiliation
    {
        public readonly int memberId;
        public double dues;
        public Dictionary<DateTime, ServiceCharge> serviceCharges;

        public UnionAffiliation(int memberId, double dues)
        {
            this.memberId = memberId;
            this.dues = dues;
        }

        public void AddServiceCharge(ServiceCharge serviceCharge)
        {
            if (serviceCharges == null) { this.serviceCharges = new Dictionary<DateTime, ServiceCharge>(); }
            this.serviceCharges.Add(serviceCharge.date, serviceCharge);
            this.dues += serviceCharge.charge;
        }

        public double CalculateDeduction(PayCheck paycheck)
        {
            double totalDues = 0;
            int fridayCount = NumberOfFridaysInPayPeriod(paycheck.PayPeriodStartDate, paycheck.PayPriodEnddate);
            totalDues = dues * fridayCount;
            return totalDues;
        }

        private int NumberOfFridaysInPayPeriod(DateTime payPeriodStart, DateTime payPeriodEnd)
        {
            int fridayCount = 0;
            for (DateTime day = payPeriodStart; day <= payPeriodEnd; day.AddDays(1))
            {
                if(day.DayOfWeek == DayOfWeek.Friday) fridayCount++;
            }
            return fridayCount;
        }

        public ServiceCharge GetServiceCharge(DateTime date) 
        {
            return this.serviceCharges[date];
        }
    }
}
