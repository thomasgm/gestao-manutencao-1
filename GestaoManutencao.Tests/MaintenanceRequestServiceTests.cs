using GestaoManutencao.Core.Entities;
using GestaoManutencao.Core.Interfaces;
using GestaoManutencao.Core.Services;
using Moq;
using System;
using System.Linq;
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

        [Fact]
        public async Task DeleteRequestAsync_ShouldCallRepositoryDeleteAsync()
        {
            // Act
            await _service.DeleteRequestAsync(99);

            // Assert
            _mockRepo.Verify(repo => repo.DeleteAsync(99), Times.Once);
        }

        [Fact]
        public async Task GetAllRequestsAsync_ShouldReturnAllRequests()
        {
            // Arrange
            var requests = new[]
            {
                new MaintenanceRequest { Id = 1, Description = "Req 1" },
                new MaintenanceRequest { Id = 2, Description = "Req 2" }
            };

            _mockRepo.Setup(repo => repo.GetAllAsync())
                     .ReturnsAsync(requests);

            // Act
            var result = await _service.GetAllRequestsAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Collection(result,
                r => Assert.Equal(1, r.Id),
                r => Assert.Equal(2, r.Id));
            _mockRepo.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetRequestByIdAsync_ShouldReturnRequest_WhenRequestExists()
        {
            // Arrange
            var request = new MaintenanceRequest
            {
                Id = 1,
                RequesterName = "Ana",
                Description = "Teste"
            };

            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(request);

            // Act
            var result = await _service.GetRequestByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Ana", result.RequesterName);
            Assert.Equal("Teste", result.Description);
            _mockRepo.Verify(repo => repo.GetByIdAsync(1), Times.Once);
        }

        [Fact]
        public async Task CreateRequestAsync_ShouldSetRequestTimeAndStatus()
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
            Assert.NotEqual(default, result.RequestTime);
            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<MaintenanceRequest>()), Times.Once);
        }

        [Fact]
        public async Task UpdateRequestAsync_ShouldUpdateMultipleFields_WhenRequestExists()
        {
            // Arrange
            var existingRequest = new MaintenanceRequest
            {
                Id = 1,
                Status = "Em Aberto",
                Description = "Old desc",
                Priority = "Média"
            };

            var updateData = new MaintenanceRequest
            {
                Id = 1,
                Status = "Concluído",
                Description = "New desc",
                Priority = "Alta",
                PerformerName = "José"
            };

            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(existingRequest);

            // Act
            await _service.UpdateRequestAsync(updateData);

            // Assert
            Assert.Equal("Concluído", existingRequest.Status);
            Assert.Equal("New desc", existingRequest.Description);
            Assert.Equal("Alta", existingRequest.Priority);
            Assert.Equal("José", existingRequest.PerformerName);
            _mockRepo.Verify(repo => repo.UpdateAsync(existingRequest), Times.Once);
        }

    }
}
