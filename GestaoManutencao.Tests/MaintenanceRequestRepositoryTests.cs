using GestaoManutencao.Core.Entities;
using GestaoManutencao.Infrastructure.Data;
using GestaoManutencao.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace GestaoManutencao.Tests.Infrastructure
{
    public class MaintenanceRequestRepositoryTests
    {
        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllItems()
        {
            using var context = CreateContext();
            context.MaintenanceRequests.AddRange(
                new MaintenanceRequest { Description = "Req 1" },
                new MaintenanceRequest { Description = "Req 2" });
            await context.SaveChangesAsync();

            var repository = new MaintenanceRequestRepository(context);

            var result = await repository.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnItem_WhenExists()
        {
            using var context = CreateContext();
            var entity = new MaintenanceRequest { Description = "Req 1" };
            context.MaintenanceRequests.Add(entity);
            await context.SaveChangesAsync();

            var repository = new MaintenanceRequestRepository(context);

            var result = await repository.GetByIdAsync(entity.Id);

            Assert.NotNull(result);
            Assert.Equal("Req 1", result!.Description);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            using var context = CreateContext();
            var repository = new MaintenanceRequestRepository(context);

            var result = await repository.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_ShouldPersistItem()
        {
            using var context = CreateContext();
            var repository = new MaintenanceRequestRepository(context);

            var request = new MaintenanceRequest
            {
                RequesterName = "João",
                Sector = "Produção",
                Type = "Corretiva",
                Nature = "Mecânica",
                Description = "Máquina parada",
                Priority = "Alta",
                Status = "Em Aberto"
            };

            var result = await repository.AddAsync(request);

            Assert.True(result.Id > 0);
            Assert.Equal(1, await context.MaintenanceRequests.CountAsync());
        }

        [Fact]
        public async Task UpdateAsync_ShouldModifyExistingEntity()
        {
            using var context = CreateContext();
            var entity = new MaintenanceRequest { Description = "Old" };
            context.MaintenanceRequests.Add(entity);
            await context.SaveChangesAsync();

            var repository = new MaintenanceRequestRepository(context);
            entity.Description = "Updated";

            await repository.UpdateAsync(entity);

            var updated = await context.MaintenanceRequests.FindAsync(entity.Id);
            Assert.Equal("Updated", updated!.Description);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveItem_WhenExists()
        {
            using var context = CreateContext();
            var entity = new MaintenanceRequest { Description = "To remove" };
            context.MaintenanceRequests.Add(entity);
            await context.SaveChangesAsync();

            var repository = new MaintenanceRequestRepository(context);

            await repository.DeleteAsync(entity.Id);

            Assert.Null(await context.MaintenanceRequests.FindAsync(entity.Id));
        }
    }
}