using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class RemoveEmployee : Transaction
    {
        private readonly int id;
        public RemoveEmployee(int id)
        {
            this.id = id;
        }
        public void Execute()
        {
            PayrollDatabase.RemoveEmployee(this.id);
        }

        public void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
