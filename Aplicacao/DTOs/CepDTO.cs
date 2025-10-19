namespace Mazolatech.OSVeicular.Aplicacao.DTOs;

public record CepDTO(
    string Cep,
    string Logradouro,
    string Bairro,
    string Localidade,
    string Uf
);
