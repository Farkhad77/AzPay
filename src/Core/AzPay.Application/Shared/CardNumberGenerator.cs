using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Shared
{
    public static class CardNumberGenerator
    {
        public static string GenerateVisaCardNumber()
        {
            Random random = new Random();

            int[] digits = new int[16];
            digits[0] = 4; // VISA üçün 4-lə başlayır

            for (int i = 1; i < 15; i++)
            {
                digits[i] = random.Next(0, 10);
            }

            digits[15] = GetLuhnCheckDigit(digits);

            return string.Join("", digits);
        }

        private static int GetLuhnCheckDigit(int[] digits)
        {
            int sum = 0;
            for (int i = 0; i < 15; i++)
            {
                int digit = digits[14 - i];
                if (i % 2 == 0)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }
                sum += digit;
            }
            return (10 - (sum % 10)) % 10;
        }
    }

}
