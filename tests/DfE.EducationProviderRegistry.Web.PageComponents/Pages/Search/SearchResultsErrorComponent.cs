using DfE.Document.Abstractions;

namespace DfE.EducationProviderRegistry.Web.PageComponents.Pages.Search;

public sealed class SearchResultsErrorComponent
{
    private readonly IQueryHandler _queryHandler;

    public SearchResultsErrorComponent(IQueryHandler queryHandler)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);
        _queryHandler = queryHandler;
    }

    public SearchErrors Errors()
    {
        string heading =
            _queryHandler.Handle((context) =>
                context.Find(".govuk-error-summary .govuk-error-summary__title")?.Text.Trim() ??
                    throw new ArgumentException("Unable to locate error heading"));

        IReadOnlyCollection<SearchError> errors =
            _queryHandler.Handle((context) =>
                context
                    .FindAll(".govuk-error-summary li"))
                    .Select(MapError)
                    .ToList();

        return new SearchErrors(heading, errors);
    }

    private static SearchError MapError(IElement element)
    {
        return new SearchError(
                Message: element.Text.Trim(),
                ErrorTarget: element.Find("a")?.Attribute("href"));
    }
}

public sealed class SearchErrors
{
    public SearchErrors(string heading, IReadOnlyCollection<SearchError> errors)
    {
        Heading = heading;
        Errors = errors;
    }
    public string Heading { get; }
    public IReadOnlyCollection<SearchError> Errors { get; }
}

public sealed record SearchError(string Message, string? ErrorTarget);
