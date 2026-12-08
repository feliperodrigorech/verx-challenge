using API.Loggers;
using API.ViewModels;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionCreditController(
    ILogger<TransactionCreditController> _logger,
    ITransactionService _transactionService
) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] TransactionCreditRequestViewModel request)
    {
        try
        {
            await _transactionService.InsertCreditAsync(request.Credit);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.TransactionCreditPostError(ex);
            return Problem("Ocorreu um erro ao processar a solicitação de crédito de transação");
        }
    }
}
