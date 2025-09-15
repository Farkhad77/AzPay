using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Shared
{
    public class IbanGenerator
    {
        private readonly string _countryCode = "AZ"; 
        private readonly string _bankCode = "4167";  

        public string GenerateIban(string IBAN)
        {
            
            IBAN = IBAN.PadLeft(20, '0');

            
            string tempIban = $"{_countryCode}00{_bankCode}{IBAN}";

          
            string numericIban = ConvertToNumeric(tempIban);

            
            int mod = Mod97(numericIban);

            
            int checkDigits = 98 - mod;

            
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

