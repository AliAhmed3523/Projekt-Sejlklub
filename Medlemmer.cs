using System;

namespace HillerødSejlklub
{
    public class Medlem
    {
        public int MedlemsId { get; set; }
        public string Navn { get; set; }
        public string Adresse { get; set; }
        public string Email { get; set; }
        public int Telefon { get; set; }
        
        public string MedlemsKort  {get; set; }

        public Medlem(int medlemsId, string navn, string adresse, int telefon, string email, string medlemsKort)
        {
            MedlemsId = medlemsId;
            Navn = navn;
            Adresse = adresse;
            Telefon = telefon;
            Email = email;
            MedlemsKort= medlemsKort;
        }
        
        //Lizste
        public List<Medlem> Medlemmer { get; } = new List<Medlem>();
        
//Metode
        public void TilføjMedlem(Medlem medlem)
        {
            Medlemmer.Add(medlem);
        }


        public override string ToString()
        {
            return $"{MedlemsId} {Navn} {Adresse} {Email} {Telefon} {MedlemsKort} ";
        }
    }
}
