using DfE.Document.Abstractions;
using DfE.EducationProviderRegistry.Web.PageComponents.GovUk;

namespace DfE.EducationProviderRegistry.Web.PageComponents.Pages;

public sealed class GroupPage
{
    private readonly IQueryHandler _queryHandler;
    private readonly TextComponent _textComponent;

    public GroupPage(IQueryHandler queryHandler)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);
        _queryHandler = queryHandler;

        _textComponent = new();
    }

    public string? NoEstablishmentsMessage()
    {
        return _queryHandler.Handle(context =>
            context.Find("#establishments .govuk-body")?.Text);
    }

    public TextContent GroupName()
    {
        return _queryHandler.Handle((context) =>
            _textComponent.GetContent(
                context.Find("h1") ?? throw new InvalidOperationException("Could not find heading on Group Page")));
    }

    public IReadOnlyCollection<GroupEstablishment> Establishments()
    {
        return _queryHandler.Handle(context =>
        {
            GovUkTable? table = context
                .Find("#establishments .govuk-table")?
                .ToGovUkTable();

            List<GroupEstablishment> establishments = [];

            foreach (GovUkTableRow row in table?.Rows ?? [])
            {
                TextContent name = row[0];
                TextContent urn = row[1];

                establishments.Add(
                    new()
                    {
                        Name = name.Text,
                        Urn = urn.Text,
                        Link = name.Link ??
                            throw new ArgumentException("Establishment name did not contain a link")
                    });
            }

            return establishments.AsReadOnly();
        });
    }

    public IReadOnlyCollection<GroupGovernor> Governors()
    {
        return _queryHandler.Handle(context =>
        {
            List<GroupGovernor> governors = [];

            GovernorRoleGrouping[] roles =
            [
                GovernorRoleGrouping.Officer,
                GovernorRoleGrouping.Trustee,
                GovernorRoleGrouping.TrusteeLeftInLastYear,
                GovernorRoleGrouping.Members
            ];

            GovUkTable[] tables =
                [..context
                    .FindAll("#governance .govuk-table")
                    .Select(table => table.ToGovUkTable())];

            foreach ((GovUkTable table, GovernorRoleGrouping role) in tables.Zip(roles))
            {
                foreach (GovUkTableRow row in table.Rows)
                {
                    bool isOfficer = role == GovernorRoleGrouping.Officer;

                    TextContent name = row[0];
                    TextContent governorId = row[isOfficer ? 3 : 1];
                    TextContent term = row[isOfficer ? 2 : 3];

                    governors.Add(new GroupGovernor
                    {
                        Role = role,
                        Name = name.Text,
                        GovernorId = governorId.Text,
                        Term = term.Text,
                        AppointedBy = isOfficer ? null : row[2].Text
                    });
                }
            }

            return governors.AsReadOnly();
        });
    }
}

public enum GovernorRoleGrouping
{
    Officer,
    Trustee,
    TrusteeLeftInLastYear,
    Members
}

public sealed record GroupGovernor
{
    public required GovernorRoleGrouping Role { get; init; }
    public required string Name { get; init; }
    public required string GovernorId { get; init; }
    public required string Term { get; init; }
    public string? AppointedBy { get; init; }
}


public sealed record GroupEstablishment
{
    public required string Name { get; init; }
    public required string Urn { get; init; }
    public required Link Link { get; init; }
}
