using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwordAndArrow;

internal class WeaponDamage
{
    protected int roll;
    protected bool magic;
    protected bool flaming;

    /// <summary>
    /// Gets or sets the dice roll value used to calculate damage.
    /// Setting this property automatically recalculates <see cref="Damage"/>.
    /// </summary>
    public int Roll
    {
        get { return roll; }
        set
        {
            roll = value;
            CalculateDamage();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the sword attack is flaming.
    /// If true, additional flame damage is added to <see cref="Damage"/>.
    /// Setting this property automatically recalculates <see cref="Damage"/>.
    /// </summary>
    public bool Flaming
    {
        get { return flaming; }
        set
        {
            flaming = value;
            CalculateDamage();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the sword attack is magical.
    /// If true, the damage is multiplied by a magic multiplier.
    /// Setting this property automatically recalculates <see cref="Damage"/>.
    /// </summary>
    public bool Magic
    {
        get { return magic; }

        set
        {
            magic = value;
            CalculateDamage();
        }
    }

    /// <summary>
    /// Gets the total calculated damage based on the current
    /// <see cref="Roll"/>, <see cref="Magic"/>, and <see cref="Flaming"/> values.
    /// </summary>
    public int Damage { get; protected set; }


    protected WeaponDamage(int startingRoll)
    {
        roll = startingRoll;
        CalculateDamage();  
    }


    protected virtual void CalculateDamage()
    {
        /* the subclass overrides this */
    }

}
