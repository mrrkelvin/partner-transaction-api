using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Threading.Tasks;
using FluentValidation;
using PartnerTransactionAPI.Dtos;
using PartnerTransactionAPI.Services.Interfaces;
using PartnerTransactionAPI.Validators;

namespace PartnerTransactionAPI.Services
{
    public class SubmitTransactionService : ISubmitTransactionService
    {
        public SubmitTransactionService() { }

        public async Task<SubmitTransactionResponseDto> SubmitTransactionAsync(TransactionRequestDto request)
        {
            var resp = new SubmitTransactionResponseDto();
            var validator = new TransactionRequestDtoValidator();
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                resp.SetError(validationResult.Errors.FirstOrDefault()!.ErrorMessage);
                return resp;
            }

            var raw = $"{request.TimeStamp}{request.PartnerKey}{request.PartnerRefNo}{request.TotalAmount}{request.PartnerPassword}";
            var expected = Helpers.SignatureHelper.GenerateSignature(raw);
            if (!expected.Equals(request.Sig))
            {
                resp.SetError("Access Denied!");
                return resp;
            }

            var rate = CalculateDiscountRate(request.TotalAmount);
            resp.TotalAmount = request.TotalAmount;
            resp.TotalDiscount = (long?)(request.TotalAmount * (1 - rate));

            return resp;
        }

        private decimal CalculateDiscountRate(long totalAmount)
        {
            decimal discountRate = 0m;
            decimal maxDiscountRate = 0.20m;

            if (totalAmount >= 20000 && totalAmount < 50000)
            {
                discountRate = 0.05m;
            }
            else if (totalAmount >= 50000 && totalAmount < 80000)
            {
                discountRate = 0.07m;
            }
            else if (totalAmount >= 80000 && totalAmount < 120000)
            {
                discountRate = 0.10m;
            }
            else if (totalAmount >= 120000)
            {
                discountRate = 0.15m;
            }

            if (totalAmount > 500 && IsPrime(totalAmount))
            {
                discountRate += 0.08m;
            }

            if (totalAmount > 90000 && totalAmount / 100 % 10 == 5)
            {
                discountRate += 0.10m;
            }

            return Math.Min(discountRate, maxDiscountRate);
        }

        private bool IsPrime(long number)
        {
            if (number <= 1)
            {
                return false;
            }
            if (number == 2)
            {
                return true;
            }
            if (number % 2 == 0)
            {
                return false;
            }

            var boundary = (int)Math.Floor(Math.Sqrt(number));

            for (int i = 3; i <= boundary; i += 2)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}