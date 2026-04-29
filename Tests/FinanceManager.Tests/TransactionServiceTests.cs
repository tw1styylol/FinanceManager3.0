using FinanceManager2._0.Models;
using FinanceManager2._0.Services;
using FinanceManager2._0.ViewModels;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FinanceManager.Tests;

public class TransactionServiceTests
{
    private static FinanceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<FinanceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new FinanceDbContext(options);
    }

    [Fact]
    public async Task BuildQuery_FiltersByUserAndKeyword()
    {
        await using var context = CreateContext();
        context.Categories.Add(new Category { Id = 1, Name = "Food", IsExpense = true });
        context.Transactions.AddRange(
            new Transaction { UserId = "user1", CategoryId = 1, Amount = 20, Note = "coffee" },
            new Transaction { UserId = "user1", CategoryId = 1, Amount = 50, Note = "rent" },
            new Transaction { UserId = "user2", CategoryId = 1, Amount = 10, Note = "coffee" }
        );
        await context.SaveChangesAsync();

        var service = new TransactionService(context);
        var result = await service.BuildQuery("user1", false, new TransactionFilterViewModel { SearchKeyword = "coffee" }).ToListAsync();

        Assert.Single(result);
        Assert.Equal("coffee", result[0].Note);
        Assert.Equal("user1", result[0].UserId);
    }

    [Fact]
    public async Task DeleteAsync_DoesNotDeleteOtherUsersTransaction()
    {
        await using var context = CreateContext();
        context.Transactions.Add(new Transaction { Id = 1, UserId = "user2", CategoryId = 1, Amount = 20 });
        await context.SaveChangesAsync();

        var service = new TransactionService(context);
        var deleted = await service.DeleteAsync(1, "user1", false);

        Assert.False(deleted);
        Assert.True(await context.Transactions.AnyAsync(t => t.Id == 1));
    }
}
