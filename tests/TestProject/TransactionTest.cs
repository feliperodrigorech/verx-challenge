using Application.Services;
using Domain.Models;
using Domain.Queues;
using Domain.Repositories;
using Microsoft.Extensions.Logging;
using Moq;

namespace TestProject;

public class TransactionTest
{
    readonly Mock<ITransactionRepository> _mockRepository;
    readonly Mock<ILogger<TransactionService>> _mockLogger;
    readonly Mock<ITransactionQueue> _mockQueue;
    readonly TransactionService _service;

    public TransactionTest()
    {
        _mockRepository = new Mock<ITransactionRepository>();
        _mockLogger = new Mock<ILogger<TransactionService>>();
        _mockQueue = new Mock<ITransactionQueue>();
        _service = new TransactionService(_mockLogger.Object, _mockRepository.Object, _mockQueue.Object);
    }

    [Fact]
    public async Task InsertDebit_QuandoValorValido_DeveInserirTransacaoComSucesso()
    {
        decimal debitValue = 150.75m;
        _mockRepository
            .Setup(r => r.InsertAsync(It.IsAny<TransactionModel>()))
            .ReturnsAsync(1);

        await _service.InsertDebitAsync(debitValue);

        _mockRepository.Verify(r => r.InsertAsync(
            It.Is<TransactionModel>(t =>
                t.Debit == debitValue &&
                t.CreatedDateTime <= DateTime.Now &&
                t.CreatedDateTime > DateTime.Now.AddMinutes(-1)
            )),
            Times.Once
        );
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100.00)]
    public async Task InsertDebit_QuandoValorNegativo_DeveLancarArgumentExceptionENaoChamarRepositorio(decimal negativeDebit)
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.InsertDebitAsync(negativeDebit));

        Assert.Equal($"O valor de Débito não pode ser negativo: {negativeDebit}", exception.Message);

        _mockRepository.Verify(r => r.InsertAsync(It.IsAny<TransactionModel>()), Times.Never);
    }

    [Fact]
    public async Task InsertCredit_QuandoValorValido_DeveInserirTransacaoComSucesso()
    {
        decimal creditValue = 150.75m;
        _mockRepository
            .Setup(r => r.InsertAsync(It.IsAny<TransactionModel>()))
            .ReturnsAsync(1);

        await _service.InsertCreditAsync(creditValue);

        _mockRepository.Verify(r => r.InsertAsync(
            It.Is<TransactionModel>(t =>
                t.Credit == creditValue &&
                t.CreatedDateTime <= DateTime.Now &&
                t.CreatedDateTime > DateTime.Now.AddMinutes(-1)
            )),
            Times.Once
        );
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100.00)]
    public async Task InsertCredit_QuandoValorNegativo_DeveLancarArgumentExceptionENaoChamarRepositorio(decimal negativeCredit)
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.InsertCreditAsync(negativeCredit));

        Assert.Equal($"O valor de Crédito não pode ser negativo: {negativeCredit}", exception.Message);

        _mockRepository.Verify(r => r.InsertAsync(It.IsAny<TransactionModel>()), Times.Never);
    }
}