using System;
using System.Collections.Generic;

namespace HillerødSejlklub
{
    public class MedlemsRegister
    {
        private Dictionary<int, Medlem> _medlemmer = new Dictionary<int, Medlem>();

        public void TilføjMedlem(Medlem medlem)
        {
            if (!_medlemmer.ContainsKey(medlem.MedlemsId))
            {
                _medlemmer.Add(medlem.MedlemsId, medlem);
            }
            else
            {
                throw new ArgumentException("Et medlem med dette ID findes allerede.");
            }
        }

        public Medlem OpdaterMedlem(int medlemsId, string nytNavn, int nyTelefon)
        {
            if (_medlemmer.TryGetValue(medlemsId, out Medlem medlem))
            {
                medlem.Navn = nytNavn;
                medlem.Telefon = nyTelefon;
                return medlem;
            }

            return null; // ikke fundet
        }

        public void VisAlleMedlemmer()
        {
            foreach (var medlem in _medlemmer.Values)
            {
                Console.WriteLine(medlem);
            }
        }

        public Medlem HentMedlem(int medlemsId)
        {
            if (_medlemmer.TryGetValue(medlemsId, out Medlem medlem))
            {
                return medlem;
            }

            throw new KeyNotFoundException("Medlem med dette ID blev ikke fundet.");
        }

        public Medlem HentMedlemUdFraTelefon(int telefon)
        {
            foreach (var medlem in _medlemmer.Values)
            {
                if (medlem.Telefon == telefon)
                {
                    return medlem;
                }
            }

            throw new KeyNotFoundException("Medlem med dette telefonnummer blev ikke fundet.");
        }
        public List<Medlem> HentGuldMedlemmer()
        {
            List<Medlem> guldMedlemmer = new List<Medlem>();

            foreach (Medlem medlem in _medlemmer.Values)
            {
                if (medlem.MedlemsKort == "Guld")
                {
                    guldMedlemmer.Add(medlem);
                }
            }

            return guldMedlemmer;
        }
        
    }
}