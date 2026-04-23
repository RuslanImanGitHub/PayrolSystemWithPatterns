using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns.Transactions
{
    public class AddServiceCharge : Transaction
    {
        private readonly int memberId;
        private readonly DateTime dateTime;
        private readonly double charge;

        public AddServiceCharge(int memberId, DateTime dateTime, double charge)
        {
            this.memberId = memberId;
            this.dateTime = dateTime;
            this.charge = charge;
        }

        public void Execute()
        {
            var employee = PayrollDatabase.GetUnionMember(memberId);
            if (employee != null) 
            {
                UnionAffiliation unionAffiliation = null;
                if (employee.Affiliation is UnionAffiliation)
                {
                    unionAffiliation = employee.Affiliation as UnionAffiliation;
                }
                if (unionAffiliation != null) 
                {
                    unionAffiliation.AddServiceCharge(new ServiceCharge(dateTime, charge));
                }
                else
                {
                    throw new InvalidOperationException("Tried to add service charge to union member without union affiliation");
                }
            }
            else
            {
                throw new InvalidOperationException("No such union member");
            }
        }

        public void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
