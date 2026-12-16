using System;

namespace LuhnNet.Test
{
    /// <summary>
    /// Frozen copy of the string-based implementation published in LuhnNet 2.0.0.
    /// Used as the reference for equivalence tests and as the benchmark baseline. Do not improve it.
    /// </summary>
    internal static class LegacyLuhn
    {
        private static readonly byte[] _doubledValues = new byte[] { 0, 2, 4, 6, 8, 1, 3, 5, 7, 9 };

        public static bool IsValid(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                throw new ArgumentNullException();
            }

            var sum = Sum(number.Replace(" ", ""));

            return sum > 0 && sum % 10 == 0;
        }

        public static byte CalculateCheckDigit(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                throw new ArgumentNullException();
            }

            var sum = Sum((number + "0").Replace(" ", ""));
            var lastDigit = sum % 10;

            return (byte)(lastDigit == 0 ? 0 : 10 - lastDigit);
        }

        private static byte Sum(string number)
        {
            var length = number.Length;
            byte sum = 0;
            var shouldBeDoubled = true;

            while (length > 0)
            {
                if (!byte.TryParse(number[--length].ToString(), out byte digit))
                {
                    throw new Exception($"Invalid character found at position {length}.");
                }

                sum += (shouldBeDoubled ^= true) ? _doubledValues[digit] : digit;
            }

            return sum;
        }
    }
}
