using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
namespace DamageCalculator;

/// <summary>
/// Represents the damage calculation for a sword attack,
/// including modifiers for magic and flaming effects.
/// </summary>
internal class SwordDamage
{
    private const int BASE_DAMAGE = 3;
    private const int FLAME_DAMAGE = 2;

    private int roll;
    private bool magic;
    private bool flaming;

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
        get {return flaming;} 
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
    public int Damage { get; private set; }



    /// <summary>
    /// Initializes a new instance of the <see cref="SwordDamage"/> class
    /// with the specified dice roll value.
    /// </summary>
    /// <param name="startingRoll">The starting dice roll.</param>
    public SwordDamage(int startingRoll)
    {
        this.roll = startingRoll;
        CalculateDamage();
    }







    private void CalculateDamage()
    {
        decimal MagicMultiplyer = 1M;

        if (Magic) MagicMultiplyer = 1.75M;

        Damage = (int)(Roll * MagicMultiplyer) + BASE_DAMAGE;

        if (Flaming) Damage += FLAME_DAMAGE;

        Debug.WriteLine($"CalculateDamage set to {Damage} (Roll: {Roll})");
    }


}
