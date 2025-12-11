namespace ElementoDetails.API.Controllers;

using ElementoDetails.API.Services.Interfaces;
using ElementoDetails.API.Services;
using Microsoft.AspNetCore.Mvc;
using ElementoDetails.Shared.Enums;

[ApiController]
[Route("api/[controller]")]
public class TextController : ControllerBase
{
    private readonly IDatabaseService _databaseService;
    private readonly TextController _textService;

    public TextController(IDatabaseService databaseService, TextController textService)
    {
        _databaseService = databaseService;
        _textService = textService;
    }

    [HttpPost("PostText")]
    public void SaveText(string text, WebText textLocation)
    {
        _textService.SaveText(text, textLocation);
    }

    [HttpGet("GetText")]
    public string GetText(WebText textLocation)
    {
       return _textService.GetText(textLocation);
    }

    [HttpGet("GetPreviousText")]
    public string GetPreviousText(WebText textLocation)
    {
        return _textService.GetPreviousText(textLocation);
    }
}
