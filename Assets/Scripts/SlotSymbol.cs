using UnityEngine;

namespace SlotMachineGame
{
    public sealed class SlotSymbol
    {
        public SlotSymbol(string id, string displayName, string resourceName, int payoutMultiplier, bool grantsBonusSpin)
        {
            Id = id;
            DisplayName = displayName;
            ResourceName = resourceName;
            PayoutMultiplier = payoutMultiplier;
            GrantsBonusSpin = grantsBonusSpin;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string ResourceName { get; }
        public int PayoutMultiplier { get; }
        public bool GrantsBonusSpin { get; }
        public Sprite Sprite { get; set; }
    }

    public sealed class SpinOutcome
    {
        private SpinOutcome(bool isWin, int payout, int bonusSpinsAwarded, string message)
        {
            IsWin = isWin;
            Payout = payout;
            BonusSpinsAwarded = bonusSpinsAwarded;
            Message = message;
        }

        public bool IsWin { get; }
        public int Payout { get; }
        public int BonusSpinsAwarded { get; }
        public string Message { get; }

        public static SpinOutcome Loss()
        {
            return new SpinOutcome(false, 0, 0, "No match. Try again.");
        }

        public static SpinOutcome Win(SlotSymbol symbol, int bet)
        {
            int payout = bet * symbol.PayoutMultiplier;
            int bonusSpins = symbol.GrantsBonusSpin ? 1 : 0;
            string message = symbol.GrantsBonusSpin
                ? symbol.DisplayName + " jackpot! Free spin awarded."
                : symbol.DisplayName + " pays " + symbol.PayoutMultiplier + "x.";

            return new SpinOutcome(true, payout, bonusSpins, message);
        }
    }
}
