namespace Mazolatech.OSVeicular.Aplicacao.DTOs;

public record PlacaDTO(
    string Placa,
    string? Marca,
    string? Modelo,
    int? AnoModelo,
    int? AnoFabricacao,
    string? Cor,
    string? Chassi
);
