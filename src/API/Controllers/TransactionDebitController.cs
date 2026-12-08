using API.Loggers;
using API.ViewModels;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionDebitController(
    ILogger<TransactionDebitController> _logger,
    ITransactionService _transactionService
) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] TransactionDebitRequestViewModel request)
    {
        try
        {
            await _transactionService.InsertDebitAsync(request.Debit);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.TransactionDebitPostError(ex);
            return Problem("Ocorreu um erro ao processar a solicitação de débito de transação");
        }
    }
}
