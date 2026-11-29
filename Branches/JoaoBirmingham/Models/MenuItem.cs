using System;
using System.Runtime.Serialization;

namespace OliveBranchBakesGroupProject.Branches.JoaoBirmingham
{
    // base class for everything on the menu. The json file needs to know which child class to load.
    [KnownType(typeof(RegularMenuItem))]
    [KnownType(typeof(SeasonalMenuItem))]
    public abstract class MenuItem
    {
        public int MenuItemId { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;   // Olivia turns items on and off

        public MenuCategory Category { get; set; }

        [IgnoreDataMember]
        public abstract bool IsSeasonal { get; }

        // each kind of item decides if it can be sold on this date
        public abstract bool IsInSeason(DateTime date);

        // the customer only sees items that are turned on and in season
        public bool IsVisibleOn(DateTime date)
        {
            return IsAvailable && IsInSeason(date);
        }
    }
}
