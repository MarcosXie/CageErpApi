namespace FlyGates.Application.Entities.CageOuts.CageOutTransactions;

public interface ICageOutTransactionService
{
    Task<CageOutTransactionResponseDto> CreateAsync(CageOutTransactionDto transactionDto);
    Task<CageOutTransactionPageDto> GetPageAsync(int page, int pageSize);
    Task<CageOutTransactionResponseDto?> GetByIdAsync(Guid id);
}