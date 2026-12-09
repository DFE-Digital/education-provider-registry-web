using DfE.Document.Abstractions;

namespace DfE.EducationProviderRegistry.Web.PageComponents.Pages;

public sealed class FaqPage
{
    private readonly IQueryHandler _queryHandler;

    public FaqPage(IQueryHandler queryHandler)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);
        _queryHandler = queryHandler;
    }

    public string Heading() =>
        _queryHandler.Handle((context) =>
            context.Find("h1")?.Text.Trim() ??
                throw new InvalidOperationException("Could not find FAQ heading"));
}
