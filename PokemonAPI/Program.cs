using System.Text.Json;

HttpClient httpClient = new();
httpClient.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
HttpResponseMessage respons = httpClient.GetAsync("pokemon/snorlax").Result;

if(respons.StatusCode == System.Net.HttpStatusCode.OK)
{
    Pokemon pokemon = new();
    pokemon = JsonSerializer.Deserialize<Pokemon>(respons.Content.ReadAsStringAsync().Result);
    File.WriteAllText("slop.json", JsonSerializer.Serialize(pokemon));    
}
Console.ReadLine();

public class Pokemon()
{
    public int id { get; set; }
}

/*

REST = när man gör en http request för databaser

Http:
 GET
 DELETE
 POST
 PUT

Databaser: kallas för C.R.U.D
 CREATE
 READ
 UPDATE
 DELETE


*/
