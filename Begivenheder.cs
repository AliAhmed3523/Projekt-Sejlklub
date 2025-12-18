namespace HillerødSejlklub;

public class Begivenheder
{
    public string StanderHejsning { get; set;}
    public string Arbejdsdag {get; set;}
    public string Sommerfrokost {get; set;}
    public string BroOptagning { get; set;}

    public Begivenheder(string standerHejsning, string arbejdsdag, string sommmerfrokost, string broOptagning)
    {
        StanderHejsning = standerHejsning;
        Arbejdsdag = arbejdsdag;
        Sommerfrokost = sommmerfrokost;
        BroOptagning = broOptagning;
    }

    public override string ToString()
    {
        return $"{StanderHejsning} {Arbejdsdag} {Sommerfrokost} {BroOptagning}";
    }
}


