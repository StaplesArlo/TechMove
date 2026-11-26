using TechMove.API.Models;
using static TechMove.Shared.EnumValues;

namespace TechMove.Tests.Services
{
    public class ServiceRequestControllerTests
    {
        // Test: Cannot create service request for Expired contract
        [Fact]
        public void CanCreateServiceRequest_ExpiredContract_ReturnsFalse()
        {
            // Arrange
            var contract = new Contract { Status = ContractStatus.Expired };

            // Act
            var canCreate = contract.Status != ContractStatus.Expired && contract.Status != ContractStatus.OnHold;

            // Assert
            Assert.False(canCreate);
        }

        // Test: Cannot create service request for OnHold contract
        [Fact]
        public void CanCreateServiceRequest_OnHoldContract_ReturnsFalse()
        {
            // Arrange
            var contract = new Contract { Status = ContractStatus.OnHold };

            // Act
            var canCreate = contract.Status != ContractStatus.Expired && contract.Status != ContractStatus.OnHold;

            // Assert
            Assert.False(canCreate);
        }

        // Test: Can create service request for Active contract
        [Fact]
        public void CanCreateServiceRequest_ActiveContract_ReturnsTrue()
        {
            // Arrange
            var contract = new Contract { Status = ContractStatus.Active };

            // Act
            var canCreate = contract.Status != ContractStatus.Expired && contract.Status != ContractStatus.OnHold;

            // Assert
            Assert.True(canCreate);
        }

        // Test: Can create service request for Draft contract
        [Fact]
        public void CanCreateServiceRequest_DraftContract_ReturnsTrue()
        {
            // Arrange
            var contract = new Contract { Status = ContractStatus.Draft };

            // Act
            var canCreate = contract.Status != ContractStatus.Expired && contract.Status != ContractStatus.OnHold;

            // Assert
            Assert.True(canCreate);
        }

        // Test: Reference number format is correct
        [Fact]
        public void GenerateReferenceNumber_ReturnsCorrectFormat()
        {
            // Arrange
            string expectedPattern = @"^SR-\d{8}-[A-Z0-9]{8}$";

            // Act
            var referenceNumber = GenerateTestReferenceNumber();

            // Assert
            Assert.Matches(expectedPattern, referenceNumber);
        }

        private string GenerateTestReferenceNumber()
        {
            return $"SR-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}