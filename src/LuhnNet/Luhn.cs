using System;
#if NET
using Chars = System.ReadOnlySpan<char>;
#else
using Chars = System.String;
#endif

namespace LuhnNet
{
    /// <summary>
    /// Validates numbers and calculates check digits using the Luhn (mod 10) algorithm.
    /// </summary>
    /// <remarks>
    /// Input may contain ASCII digits (<c>0</c>-<c>9</c>) and spaces. Spaces are ignored wherever they appear.
    /// Any other character, including tabs, hyphens and non-ASCII digits, is rejected.
    /// </remarks>
    public static class Luhn
    {
        /// <summary>
        /// Checks whether a number is valid according to the Luhn algorithm.
        /// </summary>
        /// <param name="number">Number to be checked, including its check digit.</param>
        /// <returns>
        /// <see langword="true"/> if the number is valid; otherwise <see langword="false"/>.
        /// A number made only of zeros is considered invalid.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="number"/> is empty or white space.</exception>
        /// <exception cref="FormatException"><paramref name="number"/> contains an invalid character.</exception>
        public static bool IsValid(string number)
        {
            ThrowIfNull(number);

            return IsValidCore(number);
        }

        /// <summary>
        /// Calculates the check digit that, appended to the number, makes it valid according to the Luhn algorithm,
        /// unless the number contains only zeros.
        /// </summary>
        /// <remarks>
        /// For a number made only of zeros the check digit is 0, but the resulting number is still invalid,
        /// because <see cref="IsValid(string)"/> rejects numbers made only of zeros.
        /// </remarks>
        /// <param name="number">Number without its check digit.</param>
        /// <returns>The check digit, from 0 to 9.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="number"/> is empty or white space.</exception>
        /// <exception cref="FormatException"><paramref name="number"/> contains an invalid character.</exception>
        public static byte CalculateCheckDigit(string number)
        {
            ThrowIfNull(number);

            return CalculateCheckDigitCore(number);
        }

        /// <summary>
        /// Tries to calculate the check digit of a number. This method does not throw.
        /// </summary>
        /// <remarks>
        /// For a number made only of zeros the check digit is 0, but the resulting number is still invalid,
        /// because <see cref="IsValid(string)"/> rejects numbers made only of zeros.
        /// </remarks>
        /// <param name="number">Number without its check digit.</param>
        /// <param name="checkDigit">The check digit, or 0 when the method returns <see langword="false"/>.</param>
        /// <returns>
        /// <see langword="false"/> if <paramref name="number"/> is <see langword="null"/>, has no digits
        /// or contains an invalid character; otherwise <see langword="true"/>.
        /// </returns>
        public static bool TryCalculateCheckDigit(string? number, out byte checkDigit)
        {
            if (number is null)
            {
                checkDigit = 0;
                return false;
            }

            return TryCalculateCheckDigitCore(number, out checkDigit);
        }

#if NET
        /// <inheritdoc cref="IsValid(string)"/>
        /// <exception cref="ArgumentException"><paramref name="number"/> is empty or white space.</exception>
        /// <exception cref="FormatException"><paramref name="number"/> contains an invalid character.</exception>
        public static bool IsValid(ReadOnlySpan<char> number) => IsValidCore(number);

        /// <inheritdoc cref="CalculateCheckDigit(string)"/>
        /// <exception cref="ArgumentException"><paramref name="number"/> is empty or white space.</exception>
        /// <exception cref="FormatException"><paramref name="number"/> contains an invalid character.</exception>
        public static byte CalculateCheckDigit(ReadOnlySpan<char> number) => CalculateCheckDigitCore(number);

        /// <inheritdoc cref="TryCalculateCheckDigit(string, out byte)"/>
        public static bool TryCalculateCheckDigit(ReadOnlySpan<char> number, out byte checkDigit) =>
            TryCalculateCheckDigitCore(number, out checkDigit);
#endif

        private static bool IsValidCore(Chars number)
        {
            if (!TrySum(number, doubleNext: false, out var sum, out var invalidIndex))
            {
                throw CreateInputException(number, invalidIndex);
            }

            return sum > 0 && sum % 10 == 0;
        }

        private static byte CalculateCheckDigitCore(Chars number)
        {
            // The check digit will occupy the rightmost position, so the last payload digit is doubled.
            if (!TrySum(number, doubleNext: true, out var sum, out var invalidIndex))
            {
                throw CreateInputException(number, invalidIndex);
            }

            return ToCheckDigit(sum);
        }

        private static bool TryCalculateCheckDigitCore(Chars number, out byte checkDigit)
        {
            var success = TrySum(number, doubleNext: true, out var sum, out _);
            checkDigit = success ? ToCheckDigit(sum) : (byte)0;

            return success;
        }

        private static byte ToCheckDigit(long sum) => (byte)((10 - sum % 10) % 10);

        /// <summary>
        /// Computes the Luhn sum in a single right-to-left pass, without allocating.
        /// </summary>
        /// <returns>
        /// <see langword="false"/> when the input has no digits (<paramref name="invalidIndex"/> is -1)
        /// or has an invalid character (<paramref name="invalidIndex"/> is its position).
        /// </returns>
        private static bool TrySum(Chars number, bool doubleNext, out long sum, out int invalidIndex)
        {
            // A long, because an int overflows beyond about 238 million digits.
            var total = 0L;
            var hasDigit = false;

            for (var i = number.Length - 1; i >= 0; i--)
            {
                var character = number[i];

                if (character == ' ')
                {
                    continue;
                }

                // Characters below '0' wrap around to large values, so one comparison covers both bounds.
                var digit = (uint)(character - '0');

                if (digit > 9)
                {
                    sum = 0;
                    invalidIndex = i;
                    return false;
                }

                var value = (int)digit;

                if (doubleNext)
                {
                    // Same as adding the two digits of value * 2.
                    value = value > 4 ? value * 2 - 9 : value * 2;
                }

                total += value;
                doubleNext = !doubleNext;
                hasDigit = true;
            }

            sum = total;
            invalidIndex = -1;
            return hasDigit;
        }

        private static Exception CreateInputException(Chars number, int invalidIndex)
        {
            if (IsWhiteSpace(number))
            {
                return new ArgumentException("The number must contain at least one digit.", nameof(number));
            }

            return new FormatException($"Invalid character found at position {invalidIndex}.");
        }

        private static bool IsWhiteSpace(Chars number)
        {
            for (var i = 0; i < number.Length; i++)
            {
                if (!char.IsWhiteSpace(number[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static void ThrowIfNull(string number)
        {
#if NET
            ArgumentNullException.ThrowIfNull(number);
#else
            if (number is null)
            {
                throw new ArgumentNullException(nameof(number));
            }
#endif
        }
    }
}
