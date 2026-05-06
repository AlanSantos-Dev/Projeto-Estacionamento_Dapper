using System;

namespace Estacionamento_dapper.Models;

public class Vaga
{
    public int Id { get; set; } = default!;
    public required string? CodigoLocalizacao { get; set; }= default!;
    public bool Ocupada { get; set; } = default!;
}