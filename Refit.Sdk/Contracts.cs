namespace Refit.Sdk;

public record SalesReportType(short Id, string Description);
public record SalesArea(string AreaCode, string? Description);

public record SalesAreaWithAppUser(string SalesAreaCode, string? Description, Guid? AppUserId);

public record EmployeeDropDownValue(Guid Id, string? DisplayName);

public record CountryItem(string CountryCode, string? Country, string? Nationality, bool Visible);
public record Gender(char GenderCode, string Title, string Greeting);

public record ChangeSalesAreaRequest(string AreaCode, string? Description, Guid? AppUserId, SalesArea? PreviousValue, Guid? PreviousAppUserId, bool MarkAsDeleted);

public record OfferResult(string Description, byte SortOrder, bool CanHaveReason, bool NeedsComment, bool NeedsCompetitor, char TagChar);

public record OfferCompetitor(int Id, string Name, byte SortOrder, bool NeedsAdditionalComment);
public record OfferResultReason(string Description, bool MustSetComment, byte SortOrder, char Tag);
