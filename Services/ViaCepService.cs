namespace DriveNow.Api.Services;

using System.Net.Http.Json;

public class ViaCepService
{
    private readonly HttpClient _http;

    public ViaCepService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ViaCepResponse> BuscarEndereco(string cep)
    {
        return await _http.GetFromJsonAsync<ViaCepResponse>($"https://viacep.com.br/ws/{cep}/json/");
    }
}

public class ViaCepResponse
{
    public string logradouro { get; set; }
    public string bairro { get; set; }
    public string localidade { get; set; }
    public string uf { get; set; }
}