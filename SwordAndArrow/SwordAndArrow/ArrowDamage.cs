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
internal class ArrowDamage : WeaponDamage
{
    private const decimal BASE_MULTIPLIER = 0.35M;
    private const decimal MAGIC_MULTIPLIER = 2.5M;
    private const decimal FLAME_DAMAGE = 1.25M;


    /// <summary>
    /// Initializes a new instance of the <see cref="SwordDamage"/> class
    /// with the specified dice roll value.
    /// </summary>
    /// <param name="startingRoll">The starting dice roll.</param>
    public ArrowDamage(int startingRoll) : base(startingRoll)
    {
    }







    protected override void CalculateDamage()
    {
        decimal baseDamage = Roll * BASE_MULTIPLIER;
        if (Magic) baseDamage *= MAGIC_MULTIPLIER;
        if (Flaming) Damage = (int)Math.Ceiling(baseDamage + FLAME_DAMAGE);
        else Damage = (int)Math.Ceiling(baseDamage);
    }
}
