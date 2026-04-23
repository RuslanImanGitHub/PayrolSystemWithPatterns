using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class NoAffiliation : Affiliation
    {
        public NoAffiliation()
        { }

        public double CalculateDeduction(PayCheck paycheck)
        {
            return 0.0;
        }
    }
}
