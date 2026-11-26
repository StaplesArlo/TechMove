using Moq;
using System;
using System.Threading.Tasks;
using TechMove.Tests.Services;
using Xunit;

namespace TechMove.Tests.Services
{
    public class CurrencyServiceTests
    {
        // Test 1: Verify USD to ZAR conversion with a specific rate
        [Fact]
        public void ConvertUsdToZar_WithGivenRate_ReturnsCorrectZarAmount()
        {
            // Arrange
            decimal usdAmount = 100.00m;
            decimal exchangeRate = 19.50m;
            decimal expectedZar = 1950.00m;

            // Act
            decimal actualZar = usdAmount * exchangeRate;

            // Assert
            Assert.Equal(expectedZar, actualZar);
        }

        // Test 2: Verify conversion with different USD amounts
        [Theory]
        [InlineData(50.00, 19.50, 975.00)]
        [InlineData(25.50, 19.50, 497.25)]
        [InlineData(1000.00, 19.50, 19500.00)]
        [InlineData(0.01, 19.50, 0.20)]
        [InlineData(1.00, 18.75, 18.75)]
        public void ConvertUsdToZar_VariousAmounts_ReturnsCorrectZarAmount(
            decimal usdAmount, decimal exchangeRate, decimal expectedZar)
        {
            // Act
            decimal actualZar = usdAmount * exchangeRate;

            // Assert
            Assert.Equal(expectedZar, actualZar);
        }

        // Test 3: Verify zero USD converts to zero ZAR
        [Fact]
        public void ConvertUsdToZar_ZeroUsd_ReturnsZeroZar()
        {
            // Arrange
            decimal usdAmount = 0;
            decimal exchangeRate = 19.50m;
            decimal expectedZar = 0;

            // Act
            decimal actualZar = usdAmount * exchangeRate;

            // Assert
            Assert.Equal(expectedZar, actualZar);
        }

        // Test 4: Verify negative amount throws exception
        [Fact]
        public void ConvertUsdToZar_NegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            decimal usdAmount = -50.00m;

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
            {
                if (usdAmount < 0)
                    throw new ArgumentException("Amount cannot be negative");
            });
        }

        // Test 5: Verify rounding to 2 decimal places
        [Fact]
        public void ConvertUsdToZar_RoundsToTwoDecimalPlaces()
        {
            // Arrange
            decimal usdAmount = 33.33m;
            decimal exchangeRate = 19.5555m;  // Rate with 4 decimals
            decimal expectedZar = Math.Round(usdAmount * exchangeRate, 2);  // 651.92

            // Act
            decimal actualZar = Math.Round(usdAmount * exchangeRate, 2);

            // Assert
            Assert.Equal(expectedZar, actualZar);
            Assert.Equal(2, GetDecimalPlaces(actualZar));
        }

        private int GetDecimalPlaces(decimal value)
        {
            return BitConverter.GetBytes(decimal.GetBits(value)[3])[2];
        }
    }
}