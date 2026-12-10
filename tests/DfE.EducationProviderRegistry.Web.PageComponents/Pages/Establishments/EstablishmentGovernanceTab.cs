using DfE.Document.Abstractions;
using DfE.EducationProviderRegistry.Web.PageComponents.GovUk;

namespace DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

public sealed class EstablishmentGovernanceTab
{
    private readonly IQueryHandler _queryHandler;

    public EstablishmentGovernanceTab(IQueryHandler queryHandler)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);
        _queryHandler = queryHandler;
    }

    public IReadOnlyCollection<EstablishmentGovernor> BoardOfGovernors()
        => GetGovernorsFromTable(tableIndex: 0);

    public IReadOnlyCollection<EstablishmentGovernor> GovernorsLeftInLastYear()
        => GetGovernorsFromTable(tableIndex: 1);

    private IReadOnlyCollection<EstablishmentGovernor> GetGovernorsFromTable(int tableIndex)
    {
        return _queryHandler.Handle((context) =>
            context.FindAll("#governance .govuk-table")
                .ToArray()[tableIndex]
                .ToGovUkTable()?
                .Rows
                .Select(row => new EstablishmentGovernor(
                    row[0].Text,
                    row[1].Text,
                    row[2].Text,
                    row[3].Text))
                .ToArray() ?? throw new ArgumentException($"Could not find governors table at index {tableIndex}"));
    }
}

public sealed record EstablishmentGovernor(string NameAndRole, string GovernorId, string AppointedBy, string TermEnds);
