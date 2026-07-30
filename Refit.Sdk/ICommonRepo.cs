namespace Refit.Sdk;

public interface ICommonRepo
{
    /// <summary>
    /// Gets the server version as a string.
    /// </summary>
    /// <returns>The server version string.</returns>
    [Get("api/v2/serverversion")]
    Task<string> GetServerversionAsync();

    /// <summary>
    /// Retrieves all available sales report types.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="SalesReportType"/>.</returns>
    [Get("api/v2/salesreporttypes")]
    Task<SalesReportType[]> GetSalesReportTypesAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves all sales areas.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="SalesArea"/>.</returns>
    [Get("api/v2/salesareas")]
    Task<SalesArea[]> GetSalesAreasAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves all sales areas with their associated app users.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="SalesAreaWithAppUser"/>.</returns>
    [Get("api/v2/salesareas-with-appusers")]
    Task<SalesAreaWithAppUser[]> GetSalesAreasWithAppUserAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves all employee dropdown values.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="EmployeeDropDownValue"/>.</returns>
    [Get("api/v2/dropdownvalues-employees")]
    Task<EmployeeDropDownValue[]> GetEmployeeDropDownValuesAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves the list of countries.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An enumerable of <see cref="CountryItem"/>.</returns>
    [Get("api/v2/dropdownvalues-countries")]
    Task<IEnumerable<CountryItem>> GetCountriesListAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves the list of gender values.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="Gender"/>.</returns>
    [Get("api/v2/dropdownvalues-genders")]
    Task<Gender[]> GetGenderValuesAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves the list of report reasons.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A list of report reason strings.</returns>
    [Get("api/v2/dropdownvalues-reportreasons")]
    Task<List<string>> GetReportReasonsListAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the sales area code for a specific app user.
    /// </summary>
    /// <param name="id">The app user ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The sales area code as a string, or null if not found.</returns>
    [Get("api/v2/appusers/{id}/salesareacode")]
    Task<string?> GetSalesAreaCodeForAppUserAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Sets the sales areas with the provided list of changeable sales areas.
    /// </summary>
    /// <param name="salesAreas">The list of sales areas to set.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Post("api/v2/salesareas")]
    Task SetSalesAreasAsync(List<ChangeSalesAreaRequest> salesAreas, CancellationToken ct = default);

    /// <summary>
    /// Retrieves the list of offer results.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="OfferResult"/>.</returns>
    [Get(")]api/v2/offerresults")]
    Task<OfferResult[]> GetOfferResultsListAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves the list of offer competitors, optionally filtered by a search string.
    /// </summary>
    /// <param name="needle">Optional search string to filter competitors.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="OfferCompetitor"/>.</returns>
    [Get("api/v2/offercompetitors")]
    Task<OfferCompetitor[]> GetOfferCompetitorsListAsync(string? needle = null, CancellationToken ct = default);

    /// <summary>
    /// Retrieves the list of offer result reasons.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An array of <see cref="OfferResultReason"/>.</returns>
    [Get("api/v2/offerresultreasons")]
    Task<OfferResultReason[]> GetOfferResultReasonsListAsync(CancellationToken ct = default);
}