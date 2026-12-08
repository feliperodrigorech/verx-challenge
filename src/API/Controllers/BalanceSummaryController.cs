using API.Loggers;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BalanceSummaryController(
    ILogger<BalanceSummaryController> _logger,
    IBalanceSummaryService _balanceSummaryService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var balance = await _balanceSummaryService.FindBalanceSummary();
            return Ok(balance);
        }
        catch (Exception ex)
        {
            _logger.BalanceSummaryGetError(ex);
            return Problem("Ocorreu um erro ao processar a solicitação de resumo de saldo");
        }
    }
}