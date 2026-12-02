using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Services.RoundStates
{
    public interface IRoundState
    {
        RoundState Name { get; }

        void EnsureCanChangePayments();
        RoundState AfterPaymentsChanged(int paidCount, int memberCount);
        RoundState PayOut(IReadOnlyList<string> stillOwing);
    }
}
