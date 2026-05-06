using System;

namespace Estacionamento_dapper.Models;

public class Cliente
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Cpf { get; set; }

    // Relacionamento para navegação (útil para lógica interna)
    public List<Veiculo> Veiculos { get; set; } = [];
}