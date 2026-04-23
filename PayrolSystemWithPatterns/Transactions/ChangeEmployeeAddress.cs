using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeEmployeeAddress : ChangeEmployee
    {
        public readonly string address;
        public ChangeEmployeeAddress(int id, string address) : base(id)
        {
            this.address = address;
        }

        protected override void Change(Employee employee)
        {
            employee.Address = address;
        }
    }
}
