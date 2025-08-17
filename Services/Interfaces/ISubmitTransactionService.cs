using PartnerTransactionAPI.Dtos;

namespace PartnerTransactionAPI.Services.Interfaces
{
    public interface ISubmitTransactionService
    {
        Task<SubmitTransactionResponseDto> SubmitTransactionAsync(TransactionRequestDto request);
    }
}