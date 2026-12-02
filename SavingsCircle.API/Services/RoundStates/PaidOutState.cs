using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;

namespace SavingsCircle.API.Services.RoundStates
{
    // the round is finished and closed
    public class PaidOutState : IRoundState
    {
        public RoundState Name => RoundState.PaidOut;

        public void EnsureCanChangePayments()
        {
            // AC11.3
            throw new ConflictException("This round has already been paid out, so its payments can't be changed.");
        }

        public RoundState AfterPaymentsChanged(int paidCount, int memberCount)
        {
            return RoundState.PaidOut;
        }

        public RoundState PayOut(IReadOnlyList<string> stillOwing)
        {
            throw new ConflictException("This round has already been paid out.");
        }
    }
}