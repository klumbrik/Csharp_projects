using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


class HoneyManufacturer : Bee
{
    public HoneyManufacturer() : base("Honey Manufacturer") { }

    public override decimal CostPerShift
    {
        get { return Constants.HONEY_MANUFATURER_COST; }
    }

    public override bool WorkTheNextShift()
    {
        HoneyVault.ConvertNectarToHoney(Constants.NECTAR_PROCESSED_PER_SHIFT);
        return base.WorkTheNextShift();
    }

}