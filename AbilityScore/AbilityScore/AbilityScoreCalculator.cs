using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbilityScore;

internal class AbilityScoreCalculator
{
    public int RollResult { get; set; } = 14;
    public double DivideBy { get; set; } = 1.75;
    public int AddAmount { get; set; } = 2;
    public int Minimum { get; set} = 3;

    // Encapsulated property
    public int Score { get; private set; }

    public void CalculateAbilityScore()
    {
        // Divide the roll result by the DivideBy field
        double divided = RollResult / DivideBy;

        // Add AddAmount to the result and round down
        int added = AddAmount + (int)divided;

        // If the result is too small, use Minimum
        Score = (added < Minimum) ? Minimum : added;
    }
}