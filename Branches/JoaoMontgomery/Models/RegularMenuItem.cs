using System;
using System.Runtime.Serialization;

namespace OliveBranchBakesGroupProject.Branches.JoaoMontgomery
{
    // sold all year
    public class RegularMenuItem : MenuItem
    {
        [IgnoreDataMember]
        public override bool IsSeasonal
        {
            get { return false; }
        }

        public override bool IsInSeason(DateTime date)
        {
            return true;
        }
    }
}
