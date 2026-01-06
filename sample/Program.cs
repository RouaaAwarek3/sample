using Microsoft.EntityFrameworkCore;
using sample;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=.;Database=Sample;TrustServerCertificate=True;Integrated Security=true;"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => "Hello World!");

app.MapGet("/test", async (AppDbContext db) =>
{
    await SeedService.SeedAsync(db);

    var result =
    from t in db.Transactions
    join rc in db.ReferenceContributions
        on t.RefId equals rc.ChildRefId
    where t.Amount == 60
    select new
    {
        TransactionId = t.Id,
        TransactionAmount = t.Amount,
        ChildRef = t.RefId,
        ParentRef = rc.ParentRefId,
        ContributedAmount = rc.AmountContributed
    };

    return Results.Ok(result);
});


app.Run();
