/*
O AppDbContext é a classe que traduz os nossos objetos C# em tabelas relacionais do banco de dados:
*/
using GestaoManutencao.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestaoManutencao.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Esta propriedade criará a tabela "MaintenanceRequests" no nosso banco
    public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }

    // OnModelCreating serve para definir as regras das colunas (tamanhos de texto, obrigatoriedades)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MaintenanceRequest>(entity =>
        {
            entity.HasKey(e => e.Id); // Chave Primária
            
            // Definições de Limites de Texto e Campos Obrigatórios
            entity.Property(e => e.RequesterName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Sector).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Nature).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Priority).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ServicePerformed).HasMaxLength(500);
            entity.Property(e => e.PerformerName).HasMaxLength(100);
        });
    }
}
