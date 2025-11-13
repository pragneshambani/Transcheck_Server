using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TCheckAPI.Interfaces;
using TCheckAPI.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;


namespace TCheckAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class RegularExpressionController(ILogger<RegularExpressionController> logger, IRegularExpressionService regularExpressionService, TelemetryClient telemetry) : ControllerBase
{
    private readonly ILogger<RegularExpressionController> _logger = logger;
    private readonly IRegularExpressionService _regularExpressionService = regularExpressionService;
    private readonly TelemetryClient _telemetry = telemetry;


    [HttpGet("GetAll")]
    public async Task<ActionResult<IEnumerable<RegularExpression>>> GetAll()
    {
        // Detect platform from User - Agent
        var ua = HttpContext.Request.Headers["User-Agent"].ToString();
        var platform = ua.Contains("Mobile") || ua.Contains("Android") || ua.Contains("iPhone") ? "Mobile" : "Web";
        _logger.LogInformation("GetAll RegularExpressions called");
        _telemetry.TrackEvent("GetAllRegularExpressionsAPICalled", new Dictionary<string, string>
        {
            { "Route", HttpContext.Request.Path },
            { "Method", HttpContext.Request.Method },
            { "Platform", platform },
            { "User", HttpContext.User.Identity?.Name ?? "Anonymous" }
        });

        List<RegularExpression> allRegularExpressions = await _regularExpressionService.GetAllRegularExpressionAsync();
        _logger.LogInformation($"found {allRegularExpressions.Count} regular expressions");
        return Ok(allRegularExpressions);
    }

    // POST - create new
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RegularExpression regex1)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var created = await _regularExpressionService.AddRegularExpressionAsync(regex1);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // POST - create new
    [AllowAnonymous]
    [HttpPost("RequestTemplate")]
    public async Task<IActionResult> RequestTemplate([FromBody] TemplateRequestDto templateRequest)
    {
        _logger.Log(LogLevel.Debug, "Template Request: ->" + templateRequest.Template + "<- from email: " + templateRequest.SenderEmail);
        var requeted = await _regularExpressionService.RequestRegularExpressionAsync(templateRequest.Template, templateRequest.SenderEmail);
        return Ok(requeted);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var regex1 = await _regularExpressionService.GetByIdAsync(id);
        if (regex1 == null) return NotFound();

        return Ok(regex1);
    }

    // PUT - update existing
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id,[FromBody] RegularExpression regex1)
    {
        if (id != regex1.Id)
            return BadRequest("Id mismatch");

        var existing = await _regularExpressionService.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        // update properties
        existing.Bank = string.IsNullOrEmpty(regex1.Bank) ? existing.Bank : regex1.Bank;
        existing.Expression = string.IsNullOrEmpty(regex1.Expression) ? existing.Expression : regex1.Expression;
        existing.Color = string.IsNullOrEmpty(regex1.Color) ? existing.Color : regex1.Color;
        existing.TransactionType = string.IsNullOrEmpty(regex1.TransactionType) ? existing.TransactionType : regex1.TransactionType;
        existing.TransactionTemplate = string.IsNullOrEmpty(regex1.TransactionTemplate) ? existing.TransactionTemplate : regex1.TransactionTemplate;

        await _regularExpressionService.UpdateAsync(existing);

        return Ok(existing);
    }

    // DELETE - delete by id
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _regularExpressionService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

}
