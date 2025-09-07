using System;
using System.Text.RegularExpressions;

namespace EM.Repository.Utilities
{
    public static class CpfHelper
    {
        public static bool ValidarCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            cpf = Regex.Replace(cpf, "[^0-9]", "");

            if (cpf.Length != 11)
                return false;

            // invalid known CPFs
            var invalids = new string[] {
                "00000000000","11111111111","22222222222","33333333333","44444444444",
                "55555555555","66666666666","77777777777","88888888888","99999999999"
            };
            if (Array.Exists(invalids, s => s == cpf)) return false;

            int[] numbers = new int[11];
            for (int i = 0; i < 11; i++) numbers[i] = int.Parse(cpf[i].ToString());

            for (int j = 9; j < 11; j++)
            {
                int sum = 0;
                for (int i = 0; i < j; i++)
                    sum += numbers[i] * ((j + 1) - i);
                int remainder = (sum * 10) % 11;
                if (remainder == 10) remainder = 0;
                if (remainder != numbers[j]) return false;
            }
            return true;
        }
    }
}
