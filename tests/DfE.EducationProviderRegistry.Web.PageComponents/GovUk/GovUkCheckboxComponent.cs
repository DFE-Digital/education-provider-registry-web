using DfE.Document.Abstractions;
using DfE.EducationProviderRegistry.Web.PageComponents.Commands;

namespace DfE.EducationProviderRegistry.Web.PageComponents.GovUk;

public sealed class GovUkCheckboxComponent
{
    private readonly IQueryHandler _queryHandler;
    private readonly ICommandHandler? _commandHandler;

    private const string CheckboxItemSelector = ".govuk-checkboxes__item";
    private const string CheckboxLabelSelector = ".govuk-checkboxes .govuk-checkboxes__label";

    public GovUkCheckboxComponent(
        IQueryHandler queryHandler,
        ICommandHandler? commandHandler = null)
    {
        ArgumentNullException.ThrowIfNull(queryHandler);

        _queryHandler = queryHandler;
        _commandHandler = commandHandler;
    }

    public IReadOnlyCollection<CheckboxItem> GetItems(IElement checkboxContainer)
    {
        ArgumentNullException.ThrowIfNull(checkboxContainer);

        return
        [
            .. checkboxContainer
                .FindAll(CheckboxItemSelector)
                .Select(item =>
                {
                    string label =
                        item
                            .Find("label")?
                            .Text
                            .Trim() ?? string.Empty;

                    IElement input =
                        item.Find("input") ??
                            throw new InvalidOperationException("Input element not found.");

                    return new CheckboxItem(
                        Label: label,
                        Selected: input.Attribute("checked") is not null,
                        Value: input.Attribute("value") ?? string.Empty);
                })
        ];
    }



    public void Click(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        if (_commandHandler is null)
        {
            throw new InvalidOperationException("Command handler cannot be null");
        }

        _commandHandler.Handle<
            ClickCommand,
            ClickCommandModel>(new()
            {
                Selector = CheckboxLabelSelector,
                WithText = text
            });
    }
}


public sealed record CheckboxItem(
    string Label,
    bool Selected,
    string Value);
