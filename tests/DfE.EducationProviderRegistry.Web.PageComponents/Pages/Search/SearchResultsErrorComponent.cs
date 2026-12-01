using DfE.Document.Abstractions;

namespace DfE.EducationProviderRegistry.Web.PageComponents.Pages.Search;

public sealed class SearchResultsErrorComponent
{
    private readonly IQueryHandler _queryHandler;
    private readonly TextComponent _textComponent;

    public SearchResultsErrorComponent(IQueryHandler queryHandler)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);
        _queryHandler = queryHandler;
        _textComponent = new();
    }

    public SearchErrors Errors()
    {
        TextContent heading =
            _queryHandler.Handle((context) =>
                _textComponent.GetContent(
                    context.Find(".govuk-error-summary .govuk-error-summary__title") ??
                        throw new ArgumentException("Could not find Error heading")));

        IReadOnlyCollection<TextContent> errors =
            _queryHandler.Handle((context) =>
                context
                    .FindAll(".govuk-error-summary li"))
                    .Select(_textComponent.GetContent)
                    .ToList();

        return new SearchErrors(heading, errors);
    }
}

public sealed class SearchErrors
{
    public SearchErrors(TextContent heading, IReadOnlyCollection<TextContent> errors)
    {
        Heading = heading;
        Errors = errors;
    }
    public TextContent Heading { get; }
    public IReadOnlyCollection<TextContent> Errors { get; }
}
