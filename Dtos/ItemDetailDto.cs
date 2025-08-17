using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PartnerTransactionAPI.Dtos
{
    public class ItemDetailDto
    {
        public required string PartnerItemRef { get; set; }
        public required string Name { get; set; }
        public int Qty { get; set; }
        public long UnitPrice { get; set; }
    }
}