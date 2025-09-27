using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace FrontEnd.Models;
public class PokemonModel
{
    [BsonId]
    public Guid IdGuid { get; set; } = Guid.NewGuid();

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("weight")]
    public int Weight { get; set; }

    [JsonPropertyName("sprites")]
    public Sprites? Sprites { get; set; }

    [JsonPropertyName("stats")]
    public List<Stat>? Stats { get; set; }

    [JsonPropertyName("types")]
    public List<Type>? Types { get; set; }
}

public class Type
{
    [JsonPropertyName("slot")]
    public int Slot { get; set; }

    [JsonPropertyName("type")]
    public Type2 Types { get; set; }
}

public class Type2
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; }
}

public class Stat
{
    [JsonPropertyName("base_stat")]
    public int BaseStat { get; set; }

    [JsonPropertyName("effort")]
    public int Effort { get; set; }

    [JsonPropertyName("stat")]
    public Stat2 Stats { get; set; }
}

public class Stat2
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; }
}

public class Sprites
{
    //public string? BackDefault;
    //public object? BackFemale;
    //public string? BackShiny;
    //public object? BackShinyFemale;
    [JsonPropertyName("front_default")]
    public string FrontDefault { get; set; }
    //public object? FrontFemale;
    //public string? FrontShiny;
    //public object? FrontShinyFemale;
}
