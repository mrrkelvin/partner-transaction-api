using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using PartnerTransactionAPI.Dtos;

namespace PartnerTransactionAPI.Validators
{
    public class ItemDetailDtoValidator : AbstractValidator<ItemDetailDto>
    {
        public ItemDetailDtoValidator()
        {
            RuleFor(x => x.PartnerItemRef)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Qty)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0);
        }
    }
}