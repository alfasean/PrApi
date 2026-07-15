using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Features.PurchaseRequests;
using TaskApi.Application.Features.PurchaseRequests.Command;
using TaskApi.Infrastructure;
using Xunit;

namespace TaskApi.Api.UnitTests;

public class GrandTotalTests
{
    [Fact]
    public async Task Create_computes_grand_total_from_items()
    {
        var db = new TestDb();
        var session = new FakeSession();

        await using (var context = db.NewContext())
        {
            var result = await new CreatePurchaseRequestHandler(context, session, Caches.New()).Handle(new CreatePurchaseRequest
            {
                Items =
                [
                    new PurchaseRequestItemInput { ProductId = SeedData.LaptopId, Qty = 2 },
                    new PurchaseRequestItemInput { ProductId = SeedData.MouseId, Qty = 3 }
                ]
            }, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
        }

        await using (var context = db.NewContext())
        {
            var pr = await context.PurchaseRequests.Include(x => x.Items).SingleAsync();
            pr.GrandTotal.Should().Be(2 * 15_000_000m + 3 * 250_000m);
            pr.Items.Should().HaveCount(2);
            pr.RequestNo.Should().StartWith("PR-");
        }
    }

    [Fact]
    public async Task Add_and_update_item_recompute_grand_total()
    {
        var db = new TestDb();
        var session = new FakeSession();
        System.Guid prId;

        await using (var context = db.NewContext())
        {
            var create = await new CreatePurchaseRequestHandler(context, session, Caches.New())
                .Handle(new CreatePurchaseRequest(), CancellationToken.None);
            prId = create.Value.Data;
        }

        await using (var context = db.NewContext())
        {
            await new AddPurchaseRequestItemHandler(context, session)
                .Handle(new AddPurchaseRequestItem { Id = prId, ProductId = SeedData.KeyboardId, Qty = 2 }, CancellationToken.None);
        }

        System.Guid itemId;
        await using (var context = db.NewContext())
        {
            var pr = await context.PurchaseRequests.Include(x => x.Items).SingleAsync(x => x.Id == prId);
            pr.GrandTotal.Should().Be(2 * 750_000m);
            itemId = pr.Items.Single().Id;
        }

        await using (var context = db.NewContext())
        {
            await new UpdatePurchaseRequestItemHandler(context, session)
                .Handle(new UpdatePurchaseRequestItem { Id = prId, ItemId = itemId, Qty = 5, Price = 1_000_000m }, CancellationToken.None);
        }

        await using (var context = db.NewContext())
        {
            var reloaded = await context.PurchaseRequests.SingleAsync(x => x.Id == prId);
            reloaded.GrandTotal.Should().Be(5 * 1_000_000m);
        }
    }
}
