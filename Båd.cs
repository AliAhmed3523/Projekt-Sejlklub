namespace HillerødSejlklub;

public class Båd
{
    public int ByggeÅr { get; set; }
    public int BådMål { get; set; }
    public double BådMotor { get; set; }
    public string BådType { get; set; }
    public int Bådnummer { get; set; }
    public string BådNavn { get; set; }
    public string Vedligholdelse { get; set; }

    public Båd(int byggeÅr, int bådMål, double bådMotor, string bådType, int bådnummer, string bådNavn, string vedligholdelse)
    {
        ByggeÅr = byggeÅr;
        BådMål = bådMål;
        BådMotor = bådMotor;
        BådType = bådType;
        Bådnummer = bådnummer;
        BådNavn = bådNavn;
        Vedligholdelse = vedligholdelse;
    }

    public override string ToString()
    {
        return $"{BådType} {BådNavn} - Bådnummer: {Bådnummer}, Byggeår: {ByggeÅr}, Motor: {BådMotor}, Mål: {BådMål}, Status: {Vedligholdelse}";
    }
}


