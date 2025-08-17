using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PartnerTransactionAPI.Dtos;

namespace PartnerTransactionAPI.Services.Interfaces
{
    public interface ISubmitTransactionService
    {
        Task<SubmitTransactionResponseDto> SubmitTransactionAsync(TransactionRequestDto request);
    }
}