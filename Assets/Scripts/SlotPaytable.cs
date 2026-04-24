using System;
using System.Collections.Generic;

namespace SlotMachineGame
{
    public sealed class SlotPaytable
    {
        private readonly List<SlotSymbol> symbols;

        public SlotPaytable()
        {
            symbols = new List<SlotSymbol>
            {
                new SlotSymbol("seven", "Lucky Seven", "slot-symbol1", 12, false),
                new SlotSymbol("cherry", "Cherries", "slot-symbol2", 4, false),
                new SlotSymbol("bell", "Golden Bell", "slot-symbol3", 6, false),
                new SlotSymbol("bar", "Triple BAR", "slot-symbol4", 8, true)
            };
        }

        public IReadOnlyList<SlotSymbol> Symbols => symbols;

        public SpinOutcome Evaluate(IReadOnlyList<SlotSymbol> result, int bet)
        {
            if (result == null || result.Count == 0)
            {
                throw new ArgumentException("Spin result cannot be empty.", nameof(result));
            }

            SlotSymbol first = result[0];

            for (int i = 1; i < result.Count; i++)
            {
                if (result[i].Id != first.Id)
                {
                    return SpinOutcome.Loss();
                }
            }

            return SpinOutcome.Win(first, bet);
        }
    }
}
