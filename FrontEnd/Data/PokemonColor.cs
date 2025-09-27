namespace FrontEnd.Data;

public static class PokemonColor
{
    public static string GetTypeColor(string type)
    {
        string color = type switch
        {
            "bug" => "#26de81",
            "dragon" => "#ffeaa7",
            "electric" => "#26de81",
            "fairy" => "#ffeaa7",
            "fire" => "#26de81",
            "flying" => "#ffeaa7",
            "fighting" => "#26de81",
            "grass" => "#ffeaa7",
            "ground" => "#26de81",
            "ghost" => "#ffeaa7",
            "ice" => "#26de81",
            "normal" => "#ddeea1",
            "poison" => "#2fde31",
            "rock" => "#ffeaa7",
            _ => "#0190FF"
        };

        return color;
    }
}
