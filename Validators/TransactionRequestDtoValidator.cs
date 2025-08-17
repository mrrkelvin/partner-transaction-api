using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using PartnerTransactionAPI.Dtos;

namespace PartnerTransactionAPI.Validators
{
    public class TransactionRequestDtoValidator : AbstractValidator<TransactionRequestDto>
    {
        public TransactionRequestDtoValidator()
        {
            RuleFor(x => x.PartnerKey)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.PartnerRefNo)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.PartnerPassword)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0);

            RuleForEach(x => x.Items)
                .SetValidator(new ItemDetailDtoValidator());

            RuleFor(x => x.TimeStamp)
                .NotEmpty()
                .Must(timestamp =>
                {
                    if (!DateTime.TryParse(
                            timestamp,
                            null,
                            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                            out var dt))
                    {
                        return false;
                    }

                    var diff = (DateTime.UtcNow - dt).Duration();   // absolute difference
                    return diff <= TimeSpan.FromMinutes(5);
                })
                .WithMessage("Request expired.");

            RuleFor(x => x)
                .Must(req =>
                {
                    if (req.Items == null || !req.Items.Any())
                        return true;

                    var sum = req.Items.Sum(i => i.Qty * i.UnitPrice);
                    return sum == req.TotalAmount;
                })
                .WithMessage("TotalAmount does not match the sum of ItemDetails (Qty × UnitPrice).");

        }
    }
}