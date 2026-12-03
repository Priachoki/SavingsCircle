using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Services.RoundStates;

namespace SavingsCircle.Tests
{
    // tests each round state on its own (no database needed)
    public class RoundStateTests
    {
        [Fact]
        public void Collecting_PayOut_ThrowsConflictListingWhoOwes()
        {
            var state = new CollectingState();

            var error = Assert.Throws<ConflictException>(() => state.PayOut(new List<string> { "Sean", "Aoife" }));

            Assert.Contains("Sean", error.Message);
            Assert.Contains("Aoife", error.Message);
        }

        [Theory]
        [InlineData(2, 3, RoundState.Collecting)]
        [InlineData(3, 3, RoundState.ReadyForPayout)]
        public void Collecting_AfterPaymentsChanged_MovesOnlyWhenEveryoneHasPaid(int paid, int members, RoundState expected)
        {
            var state = new CollectingState();

            Assert.Equal(expected, state.AfterPaymentsChanged(paid, members));
        }

        [Fact]
        public void ReadyForPayout_PayOut_ReturnsPaidOut()
        {
            var state = new ReadyForPayoutState();

            Assert.Equal(RoundState.PaidOut, state.PayOut(new List<string>()));
        }

        [Fact]
        public void ReadyForPayout_PaymentDeleted_GoesBackToCollecting()
        {
            var state = new ReadyForPayoutState();

            Assert.Equal(RoundState.Collecting, state.AfterPaymentsChanged(2, 3));
        }

        [Fact]
        public void PaidOut_ChangingPayments_ThrowsConflict()
        {
            var state = new PaidOutState();

            Assert.Throws<ConflictException>(() => state.EnsureCanChangePayments());
        }

        [Fact]
        public void PaidOut_PayOutAgain_ThrowsConflict()
        {
            var state = new PaidOutState();

            Assert.Throws<ConflictException>(() => state.PayOut(new List<string>()));
        }

        [Theory]
        [InlineData(RoundState.Collecting, typeof(CollectingState))]
        [InlineData(RoundState.ReadyForPayout, typeof(ReadyForPayoutState))]
        [InlineData(RoundState.PaidOut, typeof(PaidOutState))]
        public void Factory_CreatesTheMatchingState(RoundState saved, Type expectedType)
        {
            IRoundState state = RoundStateFactory.Create(saved);

            Assert.IsType(expectedType, state);
        }
    }
}