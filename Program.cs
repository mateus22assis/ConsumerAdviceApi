using ConsumerAdviceApi.Models;

var enderecoUrl = "https://api.adviceslip.com/advice";
var client = new HttpClient();

try
{
    HttpResponseMessage response = await client.GetAsync(enderecoUrl);
    response.EnsureSuccessStatusCode();

    string responseBody = await response.Content.ReadAsStringAsync();

    Root slip = System.Text.Json.JsonSerializer.Deserialize<Root>(responseBody); 
    
    Console.WriteLine("Conselho de Hoje:\n" + slip.slip.advice);
}
catch (Exception e)
{
    Console.WriteLine("Erro:\n " + e.Message);
}