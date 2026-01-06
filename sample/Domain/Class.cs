namespace sample.Domain;

public class Reference
{
    public Reference(Guid id, decimal totalAmount, decimal currentRate)
    {
        Id = id;
        TotalAmount = totalAmount;
        CurrentRate = currentRate;
    }

    public Guid Id { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal CurrentRate { get; set; }
}

public class ReferenceContribution
{
    public ReferenceContribution(Guid parentRefId, Guid childRefId, decimal amountContributed)
    {
        ParentRefId = parentRefId;
        ChildRefId = childRefId;
        AmountContributed = amountContributed;
    }
    public int id { get; set; }

    public Guid ParentRefId { get; set; }
    public Guid ChildRefId { get; set; }

    public Reference? ParentRef { get; set; }
    public Reference? ChildRef { get; set; }
    public decimal AmountContributed { get; set; }
}

public class Transaction
{
    public Transaction(int walletId, decimal amount, Guid refId, bool isCredit)
    {
        WalletId = walletId;
        Amount = amount;
        RefId = refId;
        IsCredit = isCredit;
    }

    public int Id { get; set; }
    public int WalletId { get; set; }
    public Wallet? Wallet { get; set; }
    public decimal Amount { get; set; }
    public Guid RefId { get; set; }
    public Reference? Reference { get; set; }
    public bool IsCredit { get; set; }
    public List<ReferenceContribution> ReferenceContributions { get; set; } = [];
}
public class Wallet
{
    public Wallet(decimal knownBalance, decimal unKnownBalance)
    {
        KnownBalance = knownBalance;
        UnKnownBalance = unKnownBalance;
    }

    public int Id { get; set; }
    public decimal KnownBalance { get; set; }
    public decimal UnKnownBalance { get; set; }
}
