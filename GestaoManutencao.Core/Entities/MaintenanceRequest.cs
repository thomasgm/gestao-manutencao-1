/*
Esta classe representa todos os dados necessários para gerenciar uma Ordem de Serviço na fábrica:
*/
using System;
namespace GestaoManutencao.Core.Entities
{
    public class MaintenanceRequest
    {
        public int Id { get; set; } // Identificador único gerado automaticamente pelo banco
        public DateTime RequestDate { get; set; } // Data em que o problema foi relatado
        public TimeSpan RequestTime { get; set; } // Horário em que foi relatado
        public string RequesterName { get; set; } = string.Empty; // Quem pediu o reparo
        public string Sector { get; set; } = string.Empty; // Setor da fábrica (ex: Produção)
        public string Type { get; set; } = string.Empty; // Corretiva, Preventiva, Preditiva
        public string Nature { get; set; } = string.Empty; // Mecânica, Elétrica, Civil
        public string Description { get; set; } = string.Empty; // Descrição detalhada do defeito
        public string Priority { get; set; } = string.Empty; // Alta, Média, Baixa
        
        // Campos que podem ser nulos (opcionais na abertura, preenchidos na execução)
        public DateTime? ScheduledDate { get; set; } // Quando o técnico agendou o reparo
        public DateTime? CompletionDate { get; set; } // Data em que o serviço foi finalizado
        public string? ServicePerformed { get; set; } // O que o técnico de fato fez
        public string? PerformerName { get; set; } // Nome do técnico executante
        
        public string Status { get; set; } = "Em Aberto"; // Status: Em Aberto, Em Andamento, Concluído
    }
}