using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Services.RoundStates
{
    // turns the state saved in the database into the matching state object
    // (this is the only place that needs to know about every state)
    public static class RoundStateFactory
    {
        public static IRoundState Create(RoundState state)
        {
            return state switch
            {
                RoundState.Collecting => new CollectingState(),
                RoundState.ReadyForPayout => new ReadyForPayoutState(),
                RoundState.PaidOut => new PaidOutState(),
                _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown round state.")
            };
        }
    }
}