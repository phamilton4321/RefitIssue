using Refit.Sdk;

namespace RefitIssue.Services;

public class CommonService:ICommonRepo
{
    public Task<string> GetServerversionAsync()
    {
        return Task.FromResult("1.0.0");
    }

    public Task<SalesReportType[]> GetSalesReportTypesAsync(CancellationToken ct = default)
    {
        var list = new List<SalesReportType>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new SalesReportType((short)i, $"SalesReportType{i}Description"));
        }
        return Task.FromResult(list.ToArray());
    }

    public Task<SalesArea[]> GetSalesAreasAsync(CancellationToken ct = default)
    {
        var list = new List<SalesArea>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new SalesArea(i.ToString(), $"SalesArea-{i}-Description"));
        }
        return Task.FromResult(list.ToArray());
    }

    public Task<SalesAreaWithAppUser[]> GetSalesAreasWithAppUserAsync(CancellationToken ct = default)
    {
        var list = new List<SalesAreaWithAppUser>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new SalesAreaWithAppUser(i.ToString(), $"SalesArea-{i}-Description", Guid.NewGuid()));
        }
        return Task.FromResult(list.ToArray());
    }

    public Task<EmployeeDropDownValue[]> GetEmployeeDropDownValuesAsync(CancellationToken ct = default)
    {
        var list = new List<EmployeeDropDownValue>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new EmployeeDropDownValue(Guid.NewGuid(), $"Employee-{i}"));
        }
        return Task.FromResult(list.ToArray());
    }

    public Task<IEnumerable<CountryItem>> GetCountriesListAsync(CancellationToken ct = default)
    {
        var list = new List<CountryItem>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new CountryItem(i.ToString(), $"Country-{i}", $"Country-{i}-Nationality", i % 2 ==0));
        }
        return Task.FromResult(list.Take(5));
    }

    public Task<Gender[]> GetGenderValuesAsync(CancellationToken ct = default)
    {
        var list = new List<Gender>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new Gender(i.ToString()[0], $"Gender-{i}", $"Gender-{i}-Greeting"));
        }
        return Task.FromResult(list.ToArray());
    }

    public Task<List<string>> GetReportReasonsListAsync(CancellationToken ct = default)
    {
        var list = new List<string>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add($"ReportReason-{i}");
        }
        return Task.FromResult(list);
    }

    public Task<string?> GetSalesAreaCodeForAppUserAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult<string?>("07");
    }

    public async Task SetSalesAreasAsync(List<ChangeSalesAreaRequest> salesAreas, CancellationToken ct = default)
    {
        await Task.Delay(250, ct); 
    }

    public Task<OfferResult[]> GetOfferResultsListAsync(CancellationToken ct = default)
    {
        var list = new List<OfferResult>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new OfferResult( $"OfferResult-{i}-Description", (byte)i, true, false, true, i.ToString()[0]));
        }
        return Task.FromResult(list.ToArray());
    }

    public Task<OfferCompetitor[]> GetOfferCompetitorsListAsync(string? needle = null, CancellationToken ct = default)
    {
        var list = new List<OfferCompetitor>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new OfferCompetitor(i, $"OfferCompetitor-{i}", (byte)i, false));
        }
        return Task.FromResult(list.ToArray());
    }

    public Task<OfferResultReason[]> GetOfferResultReasonsListAsync(CancellationToken ct = default)
    {
        var list = new List<OfferResultReason>(5);
        for (var i = 0; i < 5; i++)
        {
            list.Add(new OfferResultReason($"OfferResultReason-{i}", true, (byte)i, i.ToString()[0]));
        }
        return Task.FromResult(list.ToArray());
    }
}