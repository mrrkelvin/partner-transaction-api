using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PartnerTransactionAPI.Dtos;
using PartnerTransactionAPI.Services.Interfaces;

namespace PartnerTransactionAPI.Controllers
{
    [ApiController]
    [Route("api/")]
    public class SubmitTransactionController : ControllerBase
    {
        private readonly ISubmitTransactionService _submitTransactionService;

        public SubmitTransactionController(ISubmitTransactionService submitTransactionService)
        {
            _submitTransactionService = submitTransactionService;
        }

        [HttpPost("submittrxmessage")]
        public async Task<IActionResult> SubmitTransactionAsync([FromBody] TransactionRequestDto request)
        {
            var result = await _submitTransactionService.SubmitTransactionAsync(request);
            return Ok(result);
        }

    }
}