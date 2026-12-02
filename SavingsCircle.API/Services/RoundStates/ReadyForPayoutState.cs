using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Services.RoundStates
{
    // everyone has paid, so the pot can go to the recipient
    public class ReadyForPayoutState : IRoundState
    {
        public RoundState Name => RoundState.ReadyForPayout;

        public void EnsureCanChangePayments()
        {
            // the treasurer can still fix a mistake before paying out
        }

        public RoundState AfterPaymentsChanged(int paidCount, int memberCount)
        {
            // if a payment is deleted, it goes back to collecting
            return paidCount >= memberCount ? RoundState.ReadyForPayout : RoundState.Collecting;
        }

        public RoundState PayOut(IReadOnlyList<string> stillOwing)
        {
            // AC13.2: the only state where paying out is allowed
            return RoundState.PaidOut;
        }
    }
}