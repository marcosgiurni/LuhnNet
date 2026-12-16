using System;
using System.Linq;
using NUnit.Framework;

namespace LuhnNet.Test
{
    [TestFixture]
    public class LuhnTests
    {
        [TestCase("5555 6666 7777 8884", true)]
        [TestCase("5555 6666 7777 8888", false)]
        [TestCase("4012001037141112", true)]
        [TestCase("4012001037141111", false)]
        [TestCase("376449047333005", true)]
        [TestCase("376449047333000", false)]
        [TestCase("6362970000457013", true)]
        [TestCase("6362970000457012", false)]
        [TestCase("36490102462661", true)]
        [TestCase("36490102462660", false)]
        [TestCase("6370950000000005", true)]
        [TestCase("6370950000000000", false)]
        [TestCase("  1  8  ", true)]
        [TestCase("18", true)]
        [TestCase("0", false)]
        [TestCase("00", false)]
        public void IsValid_Number_ExpectedResult(string number, bool expected)
        {
            Assert.That(Luhn.IsValid(number), Is.EqualTo(expected));
        }

        [TestCase("5555 6666 7777 888", 4)]
        [TestCase("401200103714111", 2)]
        [TestCase("37644904733300", 5)]
        [TestCase("636297000045701", 3)]
        [TestCase("3649010246266", 1)]
        [TestCase("637095000000000", 5)]
        [TestCase("1", 8)]
        [TestCase("0", 0)]
        public void CalculateCheckDigit_Number_ExpectedDigit(string number, byte expected)
        {
            Assert.That(Luhn.CalculateCheckDigit(number), Is.EqualTo(expected));

            Assert.That(Luhn.TryCalculateCheckDigit(number, out var checkDigit), Is.True);
            Assert.That(checkDigit, Is.EqualTo(expected));
        }

        [Test]
        public void NullNumber_ThrowsArgumentNullException()
        {
            string number = null!;

            Assert.That(() => Luhn.IsValid(number),
                Throws.ArgumentNullException.With.Property("ParamName").EqualTo("number"));
            Assert.That(() => Luhn.CalculateCheckDigit(number),
                Throws.ArgumentNullException.With.Property("ParamName").EqualTo("number"));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("\t\r\n")]
        public void BlankNumber_ThrowsArgumentException(string number)
        {
            Assert.That(() => Luhn.IsValid(number), Throws.TypeOf<ArgumentException>());
            Assert.That(() => Luhn.CalculateCheckDigit(number), Throws.TypeOf<ArgumentException>());
        }

        [TestCase("abc", 2)]
        [TestCase("12 3a 45", 4)]
        [TestCase("1234-5678", 4)]
        [TestCase("-18", 0)]
        [TestCase("18\t", 2)]
        [TestCase("1٠", 1)] // Arabic-Indic digit zero.
        public void InvalidCharacter_ThrowsFormatExceptionWithOriginalPosition(string number, int position)
        {
            var message = $"Invalid character found at position {position}.";

            Assert.That(() => Luhn.IsValid(number), Throws.TypeOf<FormatException>().With.Message.EqualTo(message));
            Assert.That(() => Luhn.CalculateCheckDigit(number),
                Throws.TypeOf<FormatException>().With.Message.EqualTo(message));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("12a")]
        public void TryCalculateCheckDigit_InvalidInput_ReturnsFalse(string? number)
        {
            Assert.That(Luhn.TryCalculateCheckDigit(number, out var checkDigit), Is.False);
            Assert.That(checkDigit, Is.Zero);
        }

        // 2.0.0 accumulated the sum in a byte, which silently overflowed on long numbers.
        [TestCase(30)]
        [TestCase(50)]
        [TestCase(100)]
        [TestCase(10_000)]
        public void LongNumber_DoesNotOverflow(int length)
        {
            // Every 9 adds 9 to the sum, doubled or not, so the expected values are easy to derive.
            var number = new string('9', length);
            var expectedCheckDigit = (byte)((10 - (9 * length) % 10) % 10);

            Assert.That(Luhn.CalculateCheckDigit(number), Is.EqualTo(expectedCheckDigit));
            Assert.That(Luhn.IsValid(number), Is.EqualTo(length % 10 == 0));
        }

#if NET
        // The sum of this input exceeds int.MaxValue. It takes about 477 MB, hence the 64-bit requirement.
        [Test]
        [Category("LargeInput")]
        public void NumberAboveInt32SumLimit_DoesNotOverflow()
        {
            Assume.That(Environment.Is64BitProcess, Is.True);

            var number = new string('9', 238_609_300);

            Assert.That(Luhn.IsValid(number), Is.True);
            Assert.That(Luhn.CalculateCheckDigit(number), Is.Zero);
            Assert.That(Luhn.TryCalculateCheckDigit(number, out var checkDigit), Is.True);
            Assert.That(checkDigit, Is.Zero);
        }
#endif

        [Test]
        public void CalculatedCheckDigit_AlwaysProducesValidNumber()
        {
            var random = new Random(12345);

            for (var i = 0; i < 10_000; i++)
            {
                // Starts with a non-zero digit because all-zero numbers are invalid by design.
                var payload = "1" + RandomText(random, "0123456789 ", random.Next(0, 60));

                var number = payload + Luhn.CalculateCheckDigit(payload);

                Assert.That(Luhn.IsValid(number), Is.True, number);
            }
        }

        [Test]
        public void UpTo28Digits_MatchesVersion2()
        {
            var random = new Random(12345);

            for (var i = 0; i < 20_000; i++)
            {
                // 2.0.0 sums in a byte. Up to 28 digits the sum is at most 252, so it cannot overflow.
                var number = "1" + RandomText(random, "0123456789 ", random.Next(0, 28));

                Assert.That(Luhn.IsValid(number), Is.EqualTo(LegacyLuhn.IsValid(number)), number);
                Assert.That(Luhn.CalculateCheckDigit(number),
                    Is.EqualTo(LegacyLuhn.CalculateCheckDigit(number)), number);
            }
        }

        [Test]
        public void Version2OverflowBoundary()
        {
            var largestSafe = new string('9', 28); // Sum 252.
            var overflowing = new string('9', 29); // Sum 261, which 2.0.0 truncates to 5.

            Assert.That(Luhn.IsValid(largestSafe), Is.EqualTo(LegacyLuhn.IsValid(largestSafe)));
            Assert.That(Luhn.CalculateCheckDigit(largestSafe),
                Is.EqualTo(LegacyLuhn.CalculateCheckDigit(largestSafe)));

            Assert.That(Luhn.IsValid(overflowing), Is.False);
            Assert.That(Luhn.CalculateCheckDigit(overflowing), Is.EqualTo(9));
            Assert.That(LegacyLuhn.IsValid(overflowing), Is.False);
            Assert.That(LegacyLuhn.CalculateCheckDigit(overflowing), Is.EqualTo(5));
        }

        [Test]
        public void ZeroOnlyNumber_WithCheckDigit_IsStillInvalid()
        {
            var checkDigit = Luhn.CalculateCheckDigit("0");

            Assert.That(checkDigit, Is.Zero);
            Assert.That(Luhn.IsValid("0" + checkDigit), Is.False);
        }

        [Test]
        public void AcceptedCharacters_MatchVersion2()
        {
            var differences = Enumerable.Range(char.MinValue, char.MaxValue + 1)
                .Select(code => "1" + (char)code + "8")
                .Where(number => Accepts(Luhn.IsValid, number) != Accepts(LegacyLuhn.IsValid, number))
                .Select(number => (int)number[1])
                .ToArray();

            Assert.That(differences, Is.Empty);
        }

#if NET
        [Test]
        public void SpanOverloads_MatchStringOverloads()
        {
            const string text = "id=5555 6666 7777 8884;";
            var number = text.AsSpan(3, 19);

            Assert.That(Luhn.IsValid(number), Is.True);
            Assert.That(Luhn.CalculateCheckDigit(number[..^1]), Is.EqualTo(4));
            Assert.That(Luhn.TryCalculateCheckDigit(number[..^1], out var checkDigit), Is.True);
            Assert.That(checkDigit, Is.EqualTo(4));
        }

        [Test]
        public void SpanOverloads_InvalidInput_Throws()
        {
            Assert.That(() => Luhn.IsValid(ReadOnlySpan<char>.Empty), Throws.TypeOf<ArgumentException>());
            Assert.That(() => Luhn.CalculateCheckDigit("1a".AsSpan()), Throws.TypeOf<FormatException>());
            Assert.That(Luhn.TryCalculateCheckDigit(ReadOnlySpan<char>.Empty, out _), Is.False);
        }

        [Test]
        public void ValidInput_DoesNotAllocate()
        {
            const string number = "5555 6666 7777 8884";
            Luhn.IsValid(number);
            Luhn.CalculateCheckDigit(number);

            var before = GC.GetAllocatedBytesForCurrentThread();

            for (var i = 0; i < 1_000; i++)
            {
                Luhn.IsValid(number);
                Luhn.CalculateCheckDigit(number);
            }

            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.Zero);
        }
#endif

        private static string RandomText(Random random, string alphabet, int length) =>
            new string(Enumerable.Range(0, length).Select(_ => alphabet[random.Next(alphabet.Length)]).ToArray());

        private static bool Accepts(Func<string, bool> validate, string number)
        {
            try
            {
                validate(number);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
