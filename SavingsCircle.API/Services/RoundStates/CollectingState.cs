using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;

namespace SavingsCircle.API.Services.RoundStates
{
    public class CollectingState : IRoundState
    {
        public RoundState Name => RoundState.Collecting;
        public void EnsureCanChangePayments()
        {
            //payments can be added or fixed while collecting
        }
        public RoundState AfterPaymentsChanged(int paidCount, int memberCount)
        {
            return paidCount >= memberCount ? RoundState.ReadyForPayout : RoundState.Collecting;
        }
        public RoundState PayOut(IReadOnlyList<string> stillOwing)
        {
            throw new ConflictException($"Still waiting for payments from: {string.Join(",", stillOwing)}.");
        }
    }
}
