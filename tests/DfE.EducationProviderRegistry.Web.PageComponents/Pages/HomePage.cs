using DfE.Document.Abstractions;

namespace DfE.EducationProviderRegistry.Web.PageComponents.Pages;

public sealed class HomePage
{
    private readonly IQueryHandler _queryHandler;

    public HomePage(IQueryHandler queryHandler)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);
        _queryHandler = queryHandler;
    }

    public string Heading() =>
        _queryHandler.Handle((context) =>
            context.Find("h1")?.Text.Trim() ??
                throw new InvalidOperationException("Could not find home heading"));
}
