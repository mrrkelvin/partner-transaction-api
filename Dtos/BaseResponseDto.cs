using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PartnerTransactionAPI.Models.Enums;

namespace PartnerTransactionAPI.Dtos
{
    public class BaseResponseDto
    {
        public Result Result { get; set; } = Result.Success;
        public string? ResultMessage { get; set; }

        public void SetError(string error)
        {
            this.Result = Result.Fail;
            ResultMessage = error;
        }
    }
}