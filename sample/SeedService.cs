using sample;
using sample.Domain;

public static class SeedService
{
    public static async Task SeedAsync(AppDbContext context)
    {


        // 1. References
        var ref1Id = Guid.NewGuid();
        var ref2Id = Guid.NewGuid();
        var ref3Id = Guid.NewGuid();
        var ref9Id = Guid.NewGuid();
        var ref4Id = Guid.NewGuid();

        // 2. Create Wallets
        var wallets = new List<Wallet>
        {
            new Wallet( 100, 0), //  W1 = 200 - 100
            new Wallet( 50, 0),  // W2 = 100 - 50
            new Wallet( 30, 0)   //  W3 = 50 + 40 - 60
        };
        await context.Wallets.AddRangeAsync(wallets);
        await context.SaveChangesAsync();

        // 3. Create (References)
        var references = new List<Reference>
        {
            new Reference(ref1Id, 200, 7),
            new Reference(ref2Id, 100, 7),
            new Reference(ref3Id, 50, 7),
            new Reference(ref9Id, 40, 7),
            new Reference(ref4Id, 60, 7)
        };
        await context.References.AddRangeAsync(references);
        await context.SaveChangesAsync();

        // 4.  (ReferenceContributions) 
        var contributions = new List<ReferenceContribution>
        {
            new ReferenceContribution(ref1Id, ref2Id, 100),

            new ReferenceContribution(ref2Id, ref3Id, 50),
            //ref4 from ref3 + ref 
            new ReferenceContribution(ref3Id, ref4Id, 30),
            new ReferenceContribution(ref9Id, ref4Id, 30)
        };
        await context.ReferenceContributions.AddRangeAsync(contributions);
        await context.SaveChangesAsync();

        // 5. Create (Transactions)
        var transactions = new List<Transaction>
        {
            // trx 1
            new Transaction( wallets[0].Id, 200, ref1Id, false), // Debit
            
            //trx 2, trx 3
            new Transaction( wallets[0].Id, 100, ref2Id, true),  // Credit
            new Transaction( wallets[1].Id, 100, ref2Id, false), // Debit
            
            // trx 4 ,trx 5
            new Transaction( wallets[1].Id, 50, ref3Id, true),   // Credit
            new Transaction( wallets[2].Id, 50, ref3Id, false),  // Debit
            
            //  trx9 
            new Transaction( wallets[2].Id, 40, ref9Id, false),  // Debit
            
            // trx6
            new Transaction( wallets[2].Id, 60, ref4Id, true)    // Credit
        };

        await context.Transactions.AddRangeAsync(transactions);

        await context.SaveChangesAsync();
    }
}