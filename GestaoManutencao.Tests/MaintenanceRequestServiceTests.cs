using GestaoManutencao.Core.Entities;
using GestaoManutencao.Core.Interfaces;
using GestaoManutencao.Core.Services;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace GestaoManutencao.Tests.Services
{
    public class MaintenanceRequestServiceTests
    {
        private readonly Mock<IMaintenanceRequestRepository> _mockRepo;
        private readonly MaintenanceRequestService _service;

        public MaintenanceRequestServiceTests()
        {
            _mockRepo = new Mock<IMaintenanceRequestRepository>();
            _service = new MaintenanceRequestService(_mockRepo.Object);
        }

        [Fact]
        public async Task CreateRequestAsync_ShouldSetInitialStatusAndDate()
        {
            // Arrange
            var request = new MaintenanceRequest
            {
                RequesterName = "João",
                Sector = "Produção",
                Type = "Corretiva",
                Nature = "Mecânica",
                Description = "Máquina parada",
                Priority = "Alta"
            };

            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<MaintenanceRequest>()))
                     .ReturnsAsync((MaintenanceRequest r) => r);

            // Act
            var result = await _service.CreateRequestAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Em Aberto", result.Status);
            Assert.Equal(DateTime.Today, result.RequestDate.Date);
            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<MaintenanceRequest>()), Times.Once);
        }

        [Fact]
        public async Task UpdateRequestAsync_ShouldThrowException_WhenRequestNotFound()
        {
            // Arrange
            var request = new MaintenanceRequest { Id = 99 };
            _mockRepo.Setup(repo => repo.GetByIdAsync(99))
                     .ReturnsAsync((MaintenanceRequest?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateRequestAsync(request));
        }

        [Fact]
        public async Task UpdateRequestAsync_ShouldUpdateFields_WhenRequestExists()
        {
            // Arrange
            var existingRequest = new MaintenanceRequest
            {
                Id = 1,
                Status = "Em Aberto",
                Description = "Old desc"
            };

            var updateData = new MaintenanceRequest
            {
                Id = 1,
                Status = "Concluído",
                Description = "New desc"
            };

            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(existingRequest);

            // Act
            await _service.UpdateRequestAsync(updateData);

            // Assert
            Assert.Equal("Concluído", existingRequest.Status);
            Assert.Equal("New desc", existingRequest.Description);
            _mockRepo.Verify(repo => repo.UpdateAsync(existingRequest), Times.Once);
        }
    }
}
