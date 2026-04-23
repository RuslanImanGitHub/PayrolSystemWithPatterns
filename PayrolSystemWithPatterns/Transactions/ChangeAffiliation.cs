using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public abstract class ChangeAffiliation : ChangeEmployee
    {
        protected abstract Affiliation Affiliation { get; }
        protected abstract void RecordMembership(Employee employee);
        public ChangeAffiliation(int id) : base(id)
        { }
        protected override void Change(Employee employee)
        {
            RecordMembership(employee);
            var affiliation = Affiliation;
            employee.Affiliation = affiliation;
        }
    }
}
