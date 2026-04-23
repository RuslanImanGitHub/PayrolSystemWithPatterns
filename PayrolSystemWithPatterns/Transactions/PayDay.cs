using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class PayDay : Transaction
    {
        public DateTime date;
        public PayDay(DateTime dateTime) 
        {
            this.date = dateTime;
        }
        public PayCheck GetPayCheck(int id)
        {
            return PayrollDatabase.GetPayCheck(id, this.date);
        }
        public void Execute()
        {
            var employees= PayrollDatabase.GetAllEmployees();

            foreach(var employee in employees)
            {
                if (employee.PaymentSchedule.IsPayDate(date))
                {
                    var paycheck = new PayCheck(date);
                    PayrollDatabase.AddPayCheck(employee.Id, this.date, paycheck);
                    employee.Payday(paycheck);
                }
            }
        }

        public void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
