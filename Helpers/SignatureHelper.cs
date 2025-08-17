using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace PartnerTransactionAPI.Helpers
{
    public static class SignatureHelper
    {
        public static string GenerateSignature(string raw)
        {
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(raw));

            var hexBuilder = new StringBuilder(hashBytes.Length * 2);
            foreach (var b in hashBytes)
            {
                hexBuilder.Append(b.ToString("x2"));
            }
            var hexString = hexBuilder.ToString();

            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(hexString));

            return base64;
        }
    }
}