// Future Phase: Loyalty Program
// Database structure prepared for Phase 2 implementation.
//
// public sealed class LoyaltyPoints : AggregateRoot
// {
//     public Guid UserId { get; private set; }
//     public int Balance { get; private set; }
//     private readonly List<LoyaltyLedger> _ledger = [];
//
//     public void Award(int points, string reason) { }
//     public bool Redeem(int points, string reason) { }
// }
//
// public sealed class LoyaltyLedger : BaseEntity
// {
//     public Guid LoyaltyPointsId { get; private set; }
//     public int Points { get; private set; }
//     public int BalanceAfter { get; private set; }
//     public string Reason { get; private set; }
// }
