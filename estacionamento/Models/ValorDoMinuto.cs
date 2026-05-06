using System;

namespace Estacionamento_dapper.Models;

public class Valores
{
    public int Id { get; init; }= default!;
    public int Minutos { get; set; }= default!;
    public float Valor { get; set; }= default!;
}