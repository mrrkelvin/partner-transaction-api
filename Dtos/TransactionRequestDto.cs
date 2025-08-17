using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PartnerTransactionAPI.Dtos
{
    public class TransactionRequestDto
    {
        public required string PartnerKey { get; set; }
        public required string PartnerRefNo { get; set; }
        public required string PartnerPassword { get; set; }
        public long TotalAmount { get; set; }
        public ItemDetailDto[]? Items { get; set; }
        public required string TimeStamp { get; set; }
        public required string Sig { get; set; }
    }
}