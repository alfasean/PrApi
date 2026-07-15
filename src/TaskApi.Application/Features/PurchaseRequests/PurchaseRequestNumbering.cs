using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;

namespace TaskApi.Application.Features.PurchaseRequests;

public static class PurchaseRequestNumbering
{
    public static async Task<string> NextRequestNoAsync(IContext context, DateTime reference, CancellationToken ct)
    {
        var prefix = $"PR-{reference.ToString("MMyy", CultureInfo.InvariantCulture)}-";
        var last = await context.PurchaseRequests
            .Where(x => x.RequestNo.StartsWith(prefix))
            .OrderByDescending(x => x.RequestNo)
            .Select(x => x.RequestNo)
            .FirstOrDefaultAsync(ct);
        return prefix + NextSequence(last, prefix).ToString("D3", CultureInfo.InvariantCulture);
    }

    public static async Task<string> NextPoNumberAsync(IContext context, DateTime reference, CancellationToken ct)
    {
        var prefix = $"PO-{reference.ToString("MMyy", CultureInfo.InvariantCulture)}-";
        var last = await context.PurchaseRequests
            .Where(x => x.PoNumber != null && x.PoNumber.StartsWith(prefix))
            .OrderByDescending(x => x.PoNumber)
            .Select(x => x.PoNumber)
            .FirstOrDefaultAsync(ct);
        return prefix + NextSequence(last, prefix).ToString("D3", CultureInfo.InvariantCulture);
    }

    private static int NextSequence(string? last, string prefix)
    {
        if (string.IsNullOrEmpty(last)) return 1;
        var suffix = last[prefix.Length..];
        return int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value + 1 : 1;
    }
}
