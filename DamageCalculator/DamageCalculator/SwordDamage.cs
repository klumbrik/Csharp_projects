using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DamageCalculator;

internal class SwordDamage
{
    const int BASE_DAMAGE = 3;
    const int FLAME_DAMAGE = 2;

    public int Roll;
    public decimal MagicMultiplyer = 1M;
    public int Damage;

    public void CalculateDamage()
    {
        Damage = (int)(Roll * MagicMultiplyer) + BASE_DAMAGE;
    }

    public void SetMagic(bool isMagic)
    {
        if (isMagic)
        {
            MagicMultiplyer = 1.75M;
        }
        else
        {
            MagicMultiplyer = 1M;
        }
        CalculateDamage();
    }

    public void SetFlaming(bool isFlaming)
    {
        CalculateDamage();
        if (isFlaming)
        {
            Damage += FLAME_DAMAGE;
        }
    }



}
