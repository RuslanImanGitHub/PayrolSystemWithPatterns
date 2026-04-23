using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeEmployeeName : ChangeEmployee
    {
        private readonly string name;
        public ChangeEmployeeName(int id, string name) : base(id)
        {
            this.name = name;
        }

        protected override void Change(Employee employee)
        {
            employee.Name = name;
        }
    }
}
