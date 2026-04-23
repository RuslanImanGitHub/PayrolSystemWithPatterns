using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class ChangeUnaffiliated : ChangeAffiliation
    {
        public ChangeUnaffiliated(int id) : base(id)
        { }
        protected override Affiliation Affiliation
        {
            get { return new NoAffiliation(); }
        }

        protected override void RecordMembership(Employee employee)
        {
            var affiliation = employee.Affiliation;
            if (affiliation is UnionAffiliation) 
            {
                var unionAffiliation = affiliation as UnionAffiliation;
                int memberId = unionAffiliation.memberId;
                PayrollDatabase.RemoveUnionMember(memberId);
            }
        }
    }
}
