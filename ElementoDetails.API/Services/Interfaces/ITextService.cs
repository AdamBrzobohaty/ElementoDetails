namespace ElementoDetails.API.Services.Interfaces;

using Shared.Enums;

public interface ITextService
{
    public void SaveText(string text, WebText textLocation);
    public string GetText(WebText textLocation);
    public string GetPreviousText(WebText textLocation);
}
