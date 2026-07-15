using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Features.PurchaseRequests;
using TaskApi.Application.Features.PurchaseRequests.Command;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;
using TaskApi.Infrastructure;
using Xunit;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Api.UnitTests;

public class WorkflowTests
{
    private static async Task<Guid> CreateDraftWithItemAsync(TestDb db, ISession session, int qty)
    {
        await using var context = db.NewContext();
        var create = await new CreatePurchaseRequestHandler(context, session, Caches.New()).Handle(new CreatePurchaseRequest
        {
            Items = [new PurchaseRequestItemInput { ProductId = SeedData.LaptopId, Qty = qty }]
        }, CancellationToken.None);
        return create.Value.Data;
    }

    private static async Task SubmitAsync(TestDb db, ISession session, Guid prId)
    {
        await using var context = db.NewContext();
        await new SubmitPurchaseRequestHandler(context, session, Caches.New())
            .Handle(new SubmitPurchaseRequest { Id = prId }, CancellationToken.None);
    }

    [Fact]
    public async Task Submit_requires_items_and_moves_to_waiting_approval()
    {
        var db = new TestDb();
        var session = new FakeSession();

        await using (var context = db.NewContext())
        {
            var empty = await new CreatePurchaseRequestHandler(context, session, Caches.New())
                .Handle(new CreatePurchaseRequest(), CancellationToken.None);
            var emptySubmit = await new SubmitPurchaseRequestHandler(context, session, Caches.New())
                .Handle(new SubmitPurchaseRequest { Id = empty.Value.Data }, CancellationToken.None);
            emptySubmit.IsSuccess.Should().BeFalse();
        }

        var prId = await CreateDraftWithItemAsync(db, session, 1);
        await using (var context = db.NewContext())
        {
            var submit = await new SubmitPurchaseRequestHandler(context, session, Caches.New())
                .Handle(new SubmitPurchaseRequest { Id = prId }, CancellationToken.None);
            submit.IsSuccess.Should().BeTrue();
        }

        await using (var context = db.NewContext())
        {
            var pr = await context.PurchaseRequests
                .Include(x => x.Lines).ThenInclude(l => l.Candidates)
                .Include(x => x.Histories)
                .SingleAsync(x => x.Id == prId);
            pr.Status.Should().Be(PurchaseRequestStatus.WaitingApproval);
            pr.Lines.Should().ContainSingle(l => l.Order == 0 && l.Type == PurchaseRequestLineType.InitialSubmission);
            pr.Lines.Single().Candidates.Should().NotBeEmpty();
            pr.Histories.Should().Contain(h => h.Status == PurchaseRequestLineHistoryStatus.Submitted);
        }
    }

    [Fact]
    public async Task Approve_sets_status_generates_po_and_decrements_stock()
    {
        var db = new TestDb();
        var session = new FakeSession();
        var prId = await CreateDraftWithItemAsync(db, session, 3);
        await SubmitAsync(db, session, prId);

        await using (var context = db.NewContext())
        {
            var approve = await new ApproveActionPurchaseRequestHandler(context, session, Caches.New())
                .Handle(new ApproveActionPurchaseRequest { Id = prId, Notes = "ok" }, CancellationToken.None);
            approve.IsSuccess.Should().BeTrue();
        }

        await using (var context = db.NewContext())
        {
            var pr = await context.PurchaseRequests.SingleAsync(x => x.Id == prId);
            pr.Status.Should().Be(PurchaseRequestStatus.Approved);
            pr.PoNumber.Should().StartWith("PO-");
            pr.LineOrder.Should().Be(1);

            var stock = await context.Stocks.SingleAsync(x => x.ProductId == new ProductId(SeedData.LaptopId));
            stock.Quantity.Should().Be(25 - 3);
        }
    }

    [Fact]
    public async Task Approve_fails_when_stock_insufficient_and_leaves_state_unchanged()
    {
        var db = new TestDb();
        var session = new FakeSession();
        var prId = await CreateDraftWithItemAsync(db, session, 9999);
        await SubmitAsync(db, session, prId);

        await using (var context = db.NewContext())
        {
            var approve = await new ApproveActionPurchaseRequestHandler(context, session, Caches.New())
                .Handle(new ApproveActionPurchaseRequest { Id = prId }, CancellationToken.None);
            approve.IsSuccess.Should().BeFalse();
        }

        await using (var context = db.NewContext())
        {
            var pr = await context.PurchaseRequests.SingleAsync(x => x.Id == prId);
            pr.Status.Should().Be(PurchaseRequestStatus.WaitingApproval);
            pr.PoNumber.Should().BeNull();
            var stock = await context.Stocks.SingleAsync(x => x.ProductId == new ProductId(SeedData.LaptopId));
            stock.Quantity.Should().Be(25);
        }
    }

    [Fact]
    public async Task Reject_sets_status_and_records_history()
    {
        var db = new TestDb();
        var session = new FakeSession();
        var prId = await CreateDraftWithItemAsync(db, session, 1);
        await SubmitAsync(db, session, prId);

        await using (var context = db.NewContext())
        {
            var reject = await new RejectActionPurchaseRequestHandler(context, session, Caches.New())
                .Handle(new RejectActionPurchaseRequest { Id = prId, Notes = "not needed" }, CancellationToken.None);
            reject.IsSuccess.Should().BeTrue();
        }

        await using (var context = db.NewContext())
        {
            var pr = await context.PurchaseRequests.Include(x => x.Histories).SingleAsync(x => x.Id == prId);
            pr.Status.Should().Be(PurchaseRequestStatus.Rejected);
            pr.Histories.Should().Contain(h => h.Status == PurchaseRequestLineHistoryStatus.Rejected);
        }
    }

    [Fact]
    public async Task Approved_request_cannot_be_edited_or_deleted()
    {
        var db = new TestDb();
        var session = new FakeSession();
        var prId = await CreateDraftWithItemAsync(db, session, 1);
        await SubmitAsync(db, session, prId);
        await using (var context = db.NewContext())
        {
            await new ApproveActionPurchaseRequestHandler(context, session, Caches.New())
                .Handle(new ApproveActionPurchaseRequest { Id = prId }, CancellationToken.None);
        }

        await using (var context = db.NewContext())
        {
            var update = await new UpdatePurchaseRequestHandler(context, session)
                .Handle(new UpdatePurchaseRequest { Id = prId, DepartmentId = "0110" }, CancellationToken.None);
            update.IsSuccess.Should().BeFalse();
        }

        await using (var context = db.NewContext())
        {
            var delete = await new DeletePurchaseRequestHandler(context, Caches.New())
                .Handle(new DeletePurchaseRequest { Id = prId }, CancellationToken.None);
            delete.IsSuccess.Should().BeFalse();
        }

        await using (var context = db.NewContext())
        {
            var addItem = await new AddPurchaseRequestItemHandler(context, session)
                .Handle(new AddPurchaseRequestItem { Id = prId, ProductId = SeedData.MouseId, Qty = 1 }, CancellationToken.None);
            addItem.IsSuccess.Should().BeFalse();
        }
    }
}
