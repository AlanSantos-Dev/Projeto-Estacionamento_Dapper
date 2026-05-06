using System;

namespace Estacionamento_dapper.Models;

public class Ticket
{
    public int Id { get; set; } = default!;
    public DateTime DataEntrada { get; set; } =default!;
    public DateTime? DataSaida { get; set; }
    public float Valor { get; set; } = default!;
    public required int VeiculoId { get; set; } = default!;
    public required int VagaId { get; set; } = default!;
}