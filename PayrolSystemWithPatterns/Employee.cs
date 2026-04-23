using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class Employee
    {
        private int id;
        private string name;
        private string address;
        public PaymentClassification PaymentClassification { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentSchedule PaymentSchedule { get; set; }
        public Affiliation Affiliation { get; set; } = new NoAffiliation();

        public string Name 
        {
            get { return this.name; }
            set { this.name = value; } 
        }
        public string Address 
        {
            get { return this.address; }
        }
        public int Id
        {
            get { return this.id; }
        }

        public Employee(int id, string name, string address)
        {
            this.id = id;
            this.name = name;
            this.address = address;
        }
        public bool IsPayDay(DateTime date)
        {
            return PaymentSchedule.IsPayDate(date);
        }
        public void Payday(PayCheck paycheck)
        {
            double grossPay = PaymentClassification.CalculatePay(paycheck);
            double deduction = Affiliation.CalculateDeduction(paycheck);
            double netPay = grossPay - deduction;
            paycheck.GrossPay = grossPay;
            paycheck.Deduction = deduction;
            paycheck.NetPay = netPay;
            PaymentMethod.Pay(paycheck);
        }
        public bool IsInPayPeriod(PayCheck paycheck)
        {
            return DateUtil.IsInPayPeriod(paycheck.PayDate, paycheck.PayPeriodStartDate, paycheck.PayPriodEnddate);
        }
    }
}
