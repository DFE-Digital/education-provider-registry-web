using DfE.Document.Abstractions;
using DfE.EducationProviderRegistry.Web.PageComponents.GovUk;

namespace DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

public sealed class EstablishmentPage
{
    private readonly IQueryHandler _queryHandler;
    private readonly TextComponent _textComponent;

    public EstablishmentPage(IQueryHandler queryHandler)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);
        _queryHandler = queryHandler;

        Governance = new(_queryHandler);
        _textComponent = new();
    }

    public EstablishmentGovernanceTab Governance { get; }

    public TextContent Name()
        => _queryHandler.Handle((context) =>
            _textComponent.GetContent(
                context.Find("h1") ?? throw new InvalidOperationException("Could not find heading on Establishment Page")));

    public TextContent? Status() => FindDetail("Status");

    public TextContent Identifiers() => GetRequiredDetail("ID numbers");

    public TextContent? Headteacher() => FindDetail("Headteacher");

    public TextContent? Type() => FindDetail("Type");

    public TextContent? Phase() => FindDetail("Phase of education");

    public TextContent? Address() => FindDetail("Address");

    public TextContent? LocalAuthority() => FindDetail("Local authority");

    public TextContent? Group() => FindDetail("Part of group");

    public TextContent? Gender() => FindDetail("Gender");

    public TextContent? Pupils() => FindDetail("Number of pupils");

    public TextContent? FreeSchoolMeals() => FindDetail("Pupils eligible for free school meals");

    public TextContent? AgeRange() => FindDetail("Age range");

    public TextContent? ReligiousCharacter() => FindDetail("Religious character");

    public TextContent? ReligiousEthos() => FindDetail("Religious ethos");

    public TextContent? Diocese() => FindDetail("Diocese");

    public TextContent? SenProvisions() => FindDetail("Type of SEN provision");

    public TextContent? ResourcedProvision() => FindDetail("Resourced provision");

    public TextContent? Website() => FindDetail("Website");

    public TextContent? TelephoneNumber() => FindDetail("Telephone number");

    public TextContent? Ofsted() => FindDetail("Ofsted");

    private GovUkTable Details()
    {
        return _queryHandler.Handle((context) =>
            context.Find("#details .govuk-table")?
                .ToGovUkTable() ??
                    throw new ArgumentException("Could not find establishment details table"));

    }

    private TextContent GetRequiredDetail(string label)
    {
        return FindDetail(label) ??
            throw new ArgumentException(
                $"Could not find '{label}' in establishment details table");
    }

    private TextContent? FindDetail(string label)
    {
        GovUkTableRow? row =
            Details().Rows.SingleOrDefault(
                row => row.Cells.Count > 0 &&
                    row[0].Text == label);

        if (row is null)
        {
            return null;
        }

        return row.Cells.Count > 1 ? row[1] : null;
    }
}
