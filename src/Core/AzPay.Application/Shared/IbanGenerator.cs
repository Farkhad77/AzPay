using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Shared
{
    public class IbanGenerator
    {
        private readonly string _countryCode = "AZ"; // Azərbaycan
        private readonly string _bankCode = "4167";  // Bank kodu

        public string GenerateIban(string IBAN)
        {
            // Account number 20 simvol olsun
            IBAN = IBAN.PadLeft(20, '0');

            // Step 1: ilkin IBAN
            string tempIban = $"{_countryCode}00{_bankCode}{IBAN}";

            // Step 2: hərfləri rəqəmə çevir
            string numericIban = ConvertToNumeric(tempIban);

            // Step 3: mod 97 hesabla
            int mod = Mod97(numericIban);

            // Step 4: check digits = 98 - mod
            int checkDigits = 98 - mod;

            // Step 5: yekun IBAN
            return $"{_countryCode}{checkDigits:D2}{_bankCode}{IBAN}";
        }

        private string ConvertToNumeric(string input)
        {
            var sb = new StringBuilder();
            foreach (char c in input)
            {
                if (char.IsLetter(c))
                    sb.Append((c - 'A' + 10).ToString());
                else
                    sb.Append(c);
            }
            return sb.ToString();
        }

        private int Mod97(string input)
        {
            int chunkSize = 9;
            string remainder = "0";

            for (int i = 0; i < input.Length; i += chunkSize)
            {
                string part = remainder + input.Substring(i, Math.Min(chunkSize, input.Length - i));
                remainder = (long.Parse(part) % 97).ToString();
            }

            return int.Parse(remainder);
        }
    }
}

