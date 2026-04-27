using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class EggCare(Queen queen) : Bee("Egg Care")
{
    public override decimal CostPerShift
    {
        get { return Constants.EGG_CARE_COST; }
    }

    public override bool WorkTheNextShift()
    {
        queen.ReportEggConversion(Constants.CARE_PROGRESS_PER_SHIFT);
        return base.WorkTheNextShift();
    }
}