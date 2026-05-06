using System;

namespace Estacionamento_dapper.Models;

public class Veiculo
{
    public int Id { get; set; }= default!;
    public required string Placa { get; set; }= default!;
    public required string Modelo { get; set; }= default!;
    public required int ClienteId { get; set; }= default!;
}