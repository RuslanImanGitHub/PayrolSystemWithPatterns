using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public abstract class AddEmployee : Transaction
    {
        private readonly int id;
        private readonly string name;
        private readonly string address;
        

        public AddEmployee(int id, string name, string address)//, PayClassification payClassification)
        {
            this.id = id;
            this.name = name;
            this.address = address;
        }

        protected abstract PaymentClassification MakeClassification();
        protected abstract PaymentSchedule MakeSchedule();

        public void Execute()
        {
            PaymentClassification classification = MakeClassification();
            PaymentSchedule schedule = MakeSchedule();
            PaymentMethod method = new HoldMethod();

            var employee = new Employee(this.id, this.name, this.address);
            employee.PaymentClassification = classification;
            employee.PaymentSchedule = schedule;
            employee.PaymentMethod = method;
            PayrollDatabase.AddEmployee(this.id, employee);
        }

        public void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
