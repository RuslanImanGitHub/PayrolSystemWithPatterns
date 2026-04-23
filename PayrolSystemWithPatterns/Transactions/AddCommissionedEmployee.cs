using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    internal class AddCommissionedEmployee : AddEmployee
    {
        public double salary;
        public double commissionRate;
        public AddCommissionedEmployee(int id, string name, string address, double salary, double commissionRate) : base(id, name, address)
        {
            this.salary = salary;
            this.commissionRate = commissionRate;
        }

        protected override PaymentClassification MakeClassification()
        {
            return new CommissionedClassification(this.salary, this.commissionRate);
        }

        protected override PaymentSchedule MakeSchedule()
        {
            return new BiweeklySchedule();
        }
    }
}
