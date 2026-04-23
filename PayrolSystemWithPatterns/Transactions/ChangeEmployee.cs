using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public abstract class ChangeEmployee : Transaction
    {
        public readonly int id;
        public ChangeEmployee(int id) 
        {
            this.id = id;
        }
        public void Execute()
        {
            var employee = PayrollDatabase.GetEmployee(id);
            if (employee != null) 
            {
                Change(employee);
            }
        }

        protected abstract void Change(Employee employee);

        public void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
