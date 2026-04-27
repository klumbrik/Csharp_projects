using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using SwordAndArrow;
namespace DamageCalculator;

/// <summary>
/// Represents the damage calculation for a sword attack,
/// including modifiers for magic and flaming effects.
/// </summary>
internal class SwordDamage : WeaponDamage
{
    private const int BASE_DAMAGE = 3;
    private const int FLAME_DAMAGE = 2;

    
    /// <summary>
    /// Initializes a new instance of the <see cref="SwordDamage"/> class
    /// with the specified dice roll value.
    /// </summary>
    /// <param name="startingRoll">The starting dice roll.</param>
    public SwordDamage(int startingRoll) : base(startingRoll)
    {
    }







    protected override void CalculateDamage()
    {
        decimal MagicMultiplyer = 1M;

        if (Magic) MagicMultiplyer = 1.75M;

        Damage = (int)(Roll * MagicMultiplyer) + BASE_DAMAGE;

        if (Flaming) Damage += FLAME_DAMAGE;

        Debug.WriteLine($"CalculateDamage set to {Damage} (Roll: {Roll})");
    }


}
