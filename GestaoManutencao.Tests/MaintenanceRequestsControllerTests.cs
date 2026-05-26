using GestaoManutencao.Api.Controllers;
using GestaoManutencao.Core.Entities;
using GestaoManutencao.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace GestaoManutencao.Tests.Controllers
{
    public class MaintenanceRequestsControllerTests
    {
        private readonly Mock<IMaintenanceRequestService> _mockService;
        private readonly MaintenanceRequestsController _controller;

        public MaintenanceRequestsControllerTests()
        {
            _mockService = new Mock<IMaintenanceRequestService>();
            _controller = new MaintenanceRequestsController(_mockService.Object);
        }

        [Fact]
        public async Task GetRequests_ShouldReturnOkWithList()
        {
            // Arrange
            var requests = new[]
            {
                new MaintenanceRequest { Id = 1, Description = "Req 1" },
                new MaintenanceRequest { Id = 2, Description = "Req 2" }
            };
            _mockService.Setup(s => s.GetAllRequestsAsync())
                        .ReturnsAsync(requests);

            // Act
            var result = await _controller.GetRequests();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returned = Assert.IsAssignableFrom<IEnumerable<MaintenanceRequest>>(okResult.Value);
            Assert.Equal(2, returned.Count());
        }

        [Fact]
        public async Task GetRequest_ShouldReturnOk_WhenFound()
        {
            // Arrange
            var request = new MaintenanceRequest { Id = 1, Description = "Teste" };
            _mockService.Setup(s => s.GetRequestByIdAsync(1))
                        .ReturnsAsync(request);

            // Act
            var result = await _controller.GetRequest(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returned = Assert.IsType<MaintenanceRequest>(okResult.Value);
            Assert.Equal(1, returned.Id);
        }

        [Fact]
        public async Task GetRequest_ShouldReturnNotFound_WhenMissing()
        {
            // Arrange
            _mockService.Setup(s => s.GetRequestByIdAsync(99))
                        .ReturnsAsync((MaintenanceRequest?)null);

            // Act
            var result = await _controller.GetRequest(99);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateRequest_ShouldReturnCreatedAtAction()
        {
            // Arrange
            var request = new MaintenanceRequest { Id = 1, Description = "Teste" };
            _mockService.Setup(s => s.CreateRequestAsync(It.IsAny<MaintenanceRequest>()))
                        .ReturnsAsync(request);

            // Act
            var result = await _controller.CreateRequest(request);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(_controller.GetRequest), created.ActionName);
            var returned = Assert.IsType<MaintenanceRequest>(created.Value);
            Assert.Equal(1, returned.Id);
        }

        [Fact]
        public async Task UpdateRequest_ShouldReturnBadRequest_WhenIdMismatch()
        {
            // Arrange
            var request = new MaintenanceRequest { Id = 1 };

            // Act
            var result = await _controller.UpdateRequest(2, request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("ID mismatch", badRequest.Value);
        }

        [Fact]
        public async Task UpdateRequest_ShouldReturnNoContent_WhenUpdated()
        {
            // Arrange
            var request = new MaintenanceRequest { Id = 1 };
            _mockService.Setup(s => s.UpdateRequestAsync(request))
                        .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.UpdateRequest(1, request);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteRequest_ShouldReturnNoContent()
        {
            // Arrange
            _mockService.Setup(s => s.DeleteRequestAsync(1))
                        .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteRequest(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}