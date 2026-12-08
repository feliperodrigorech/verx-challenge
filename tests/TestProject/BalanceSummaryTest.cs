using Application.Services;
using Domain.Models;
using Domain.Repositories;
using Microsoft.Extensions.Logging;
using Moq;

namespace TestProject;

public class BalanceSummaryTest
{
    readonly Mock<IBalanceSummaryRepository> _mockRepository;
    readonly Mock<ILogger<BalanceSummaryService>> _mockLogger;
    readonly BalanceSummaryService _service;

    public BalanceSummaryTest()
    {
        _mockRepository = new Mock<IBalanceSummaryRepository>();
        _mockLogger = new Mock<ILogger<BalanceSummaryService>>();
        _service = new BalanceSummaryService(_mockLogger.Object, _mockRepository.Object);
    }

    [Fact]
    public async Task FindLastBalanceSummary_QuandoExistirRegistroNaDataAtual_DeveRetornarResumo()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var expectedSummary = new BalanceSummaryModel
        {
            Balance = 250.00m,
            TransactionDate = today,
            ModifiedDateTime = DateTime.Now
        };

        _mockRepository
            .Setup(r => r.FindByTransactionDateAsync(today))
            .ReturnsAsync(expectedSummary);

        var result = await _service.FindBalanceSummary();

        Assert.NotNull(result);
        Assert.Equal(expectedSummary.Balance, result.Balance);
        Assert.Equal(today, result.TransactionDate);
        _mockRepository.Verify(r => r.FindByTransactionDateAsync(today), Times.Once);
    }

    [Fact]
    public async Task FindLastBalanceSummary_QuandoNaoExistirRegistroNaDataAtual_DeveRetornarNull()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        _mockRepository
            .Setup(r => r.FindByTransactionDateAsync(today))
            .ReturnsAsync((BalanceSummaryModel?)null);

        var result = await _service.FindBalanceSummary();

        Assert.Null(result);
        _mockRepository.Verify(r => r.FindByTransactionDateAsync(today), Times.Once);
    }

    [Fact]
    public async Task Proccess_QuandoNaoExistirResumoNaDataAtual_DeveInserirNovoResumo()
    {
        decimal newBalance = 150.00m;
        var today = DateOnly.FromDateTime(DateTime.Now);

        _mockRepository
            .Setup(r => r.FindByTransactionDateAsync(today))
            .ReturnsAsync((BalanceSummaryModel?)null);

        await _service.Proccess(newBalance);

        _mockRepository.Verify(r => r.InsertAsync(
            It.Is<BalanceSummaryModel>(m =>
                m.Balance == newBalance &&
                m.TransactionDate == today &&
                m.ModifiedDateTime <= DateTime.Now &&
                m.ModifiedDateTime > DateTime.Now.AddMinutes(-1)
            )),
            Times.Once
        );

        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<BalanceSummaryModel>()), Times.Never);
    }

    [Fact]
    public async Task Proccess_QuandoJaExistirResumoNaDataAtual_DeveSomarSaldoEAtualizar()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Now);
        var existingSummary = new BalanceSummaryModel
        {
            Balance = 200.00m,
            TransactionDate = today,
            ModifiedDateTime = DateTime.Now.AddHours(-2)
        };
        decimal addedBalance = -50.00m;

        _mockRepository
            .Setup(r => r.FindByTransactionDateAsync(today))
            .ReturnsAsync(existingSummary);

        await _service.Proccess(addedBalance);

        _mockRepository.Verify(r => r.UpdateAsync(
            It.Is<BalanceSummaryModel>(m =>
                m.Balance == 150.00m && // 200.00 + (-50.00)
                m.TransactionDate == today &&
                m.ModifiedDateTime <= DateTime.Now &&
                m.ModifiedDateTime > DateTime.Now.AddMinutes(-1)
            )),
            Times.Once
        );

        _mockRepository.Verify(r => r.InsertAsync(It.IsAny<BalanceSummaryModel>()), Times.Never);
    }
}
