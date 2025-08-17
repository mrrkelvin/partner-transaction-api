namespace PartnerTransactionAPI.Dtos
{
    public class SubmitTransactionResponseDto : BaseResponseDto
    {
        public long? TotalAmount { get; set; }
        public long? TotalDiscount { get; set; }
        public long? FinalAmount => TotalAmount - TotalDiscount;
    }
}