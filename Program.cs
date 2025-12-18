using System;
using System.Collections.Generic;
using HillerødSejlklub;

class Program
{
    static void Main()
    {
        List<Båd> både = new List<Båd>
        {
            new Båd(2024, 5, 2.4, "RoBåd", 101, "Tera Jolle", "God"),
            new Båd(2023, 7, 3.6, "Kajak", 102, "Optimist Jolle", "Fin"),
            new Båd(2025, 6, 1.8, "SpeedBåd", 103, "Feva Jolle", "Ny"),
            new Båd(2025, 2, 1.9, "Yacht", 104, "Wayfarer", "Defekt"),
            new Båd(2026, 5, 3.6, "SpeedBåd 2.0", 105, "Snipe Jolle", "Kan ikke bruges"),
            new Båd(2022, 4, 5.0, "Yacht", 106, "Big Boy", "Motor fungerer ikke"),
            // Nye både
            new Båd(2027, 3, 2.5, "Kajak", 107, "Mini Jolle", "Helt Ny"),
            new Båd(2021, 6, 4.2, "RoBåd", 108, "Old Timer", "God"),
            new Båd(2023, 5, 3.0, "SpeedBåd", 109, "Rocket", "Fin")
        };

        Console.WriteLine("Liste over alle både:");
        foreach (Båd båd in både)
        {
            Console.WriteLine(båd);
        }
        
        Console.WriteLine("Vælg hvilken båd du vil have:");
        for (int i = 0; i < både.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {både[i].BådType} - {både[i].BådNavn} (Bådnummer: {både[i].Bådnummer})"
            );
        }

        int bådValg;
        while (!int.TryParse(Console.ReadLine(), out bådValg) || bådValg < 1 || bådValg > både.Count)
        {
            Console.WriteLine("Ugyldigt valg. Vælg et nummer fra listen:");
        }

        Båd valgtBåd = både[bådValg - 1];
        
       
        
       

        // --------- BOOKING DEL ---------
        List<int> optagedeTider = new List<int> { 12, 16 };

        try
        {
            Console.Write("Vælg tidspunkt til din bådtur (f.eks. 14): ");
            int ønsketTid = int.Parse(Console.ReadLine());

            while (optagedeTider.Contains(ønsketTid))
            {
                Console.WriteLine("Tiden er optaget, vælg ny tid:");
                ønsketTid = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Tid " + ønsketTid + " er nu booket!");

            DateTime startTid = DateTime.Today.AddHours(ønsketTid);
            DateTime slutTid = startTid.AddHours(2);

            Booking booking1 = new Booking(
                bookingId: "B001",
                boatId: valgtBåd.Bådnummer, //  bruger valgt bådnummer
                medlemskabId: 1,
                startTid: startTid,
                slutTid: slutTid,
                destination: "Damhussøen"
            );

            Console.WriteLine();
            Console.WriteLine("=== Booking Oprettet ===");
            Console.WriteLine(booking1);

            booking1.AfslutBooking();

            Console.WriteLine();
            Console.WriteLine("=== Booking Efter Afslutning ===");
            Console.WriteLine(booking1);

            // --------- BESKED MED BÅDTYPE + BÅDNUMMER ---------
            Console.WriteLine();
            Console.WriteLine(
                $"Ordre godkendt, tak for din bestilling Ahmed. Du har valgt en {valgtBåd.BådType} " +
                $"med bådnummer {valgtBåd.Bådnummer}. " +
                $"Båden står klar ved Damhussøen ved aftalt tid kl. {ønsketTid}."
            );
        }
        catch (FormatException)
        {
            Console.WriteLine("Fejl: Du skal skrive et tal (f.eks. 14).");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Der skete en fejl: " + ex.Message);
        }

        // --------- MEDLEMSREGISTER DEL ---------
        MedlemsRegister register = new MedlemsRegister();

        Medlem medlem1 = new Medlem(3453, "Yousef", "Yousefsvej 90", 34235423, "Yousefersej@gmail.com", "Guld");
        Medlem medlem2 = new Medlem(1829, "Abdi", "Abdishovedgade 32", 29483922, "Abdi3456@gmail.com","sølv");
        Medlem medlem3 = new Medlem(2381, "Hassan", "Hassansfarsvej 12", 23003322, "Hassan45@gmail.com ","Bronze");
        Medlem medlem4 = new Medlem(4001, "Ali", "Nørrebrogade 45", 20112233, "ali@gmail.com", "Sølv");
        Medlem medlem5 = new Medlem(4002, "Sara", "Østerbrogade 12", 22334455, "sara@hotmail.com","Guld");
        Medlem medlem6 = new Medlem(4003, "Jens", "Vesterbrogade 88", 33445566, "Jens@yahoo.com","Sølv");
        Medlem medlem7 = new Medlem(4004, "Sofie", "Amagerbrogade 101", 44556677, "Sofie@gmail.com","Bronze");
        Medlem medlem8 = new Medlem(4005, "Kasper", "Frederiksberg Allé 9", 55667788, "Kasper@hotmail.com","Guld");
        Medlem medlem9 = new Medlem(2331, "Ahmed", "Mortensmamsvej 23", 23040011, "Ahmad242345@gmail.com", "Bronze");
      

        register.TilføjMedlem(medlem1);
        register.TilføjMedlem(medlem2);
        register.TilføjMedlem(medlem3);
        register.TilføjMedlem(medlem4);
        register.TilføjMedlem(medlem5);
        register.TilføjMedlem(medlem6);
        register.TilføjMedlem(medlem7);
        register.TilføjMedlem(medlem8);
        register.TilføjMedlem(medlem9);
        
        Medlem opdaterResultat = register.OpdaterMedlem(2331, "Ahmad", 88866622);
    
        if (opdaterResultat == null)
        {
            Console.WriteLine("Medlem blev ikke fundet");
        }
        else
        {
            Console.WriteLine("Medlem opdateret: " + opdaterResultat);
        }

        Console.WriteLine("\nMedlemsregister:");
        register.VisAlleMedlemmer();

        Medlem fundetMedlem = register.HentMedlem(medlem3.MedlemsId);

        if (fundetMedlem == null)
        {
            Console.WriteLine("Medlem blev ikke fundet");
        }
        else
        {
            Console.WriteLine("\nFundet medlem: " + fundetMedlem);
        }


        try
        {
            Medlem medlemTelefon = register.HentMedlemUdFraTelefon(23003322);
            Console.WriteLine($"\nFundet medlem ud fra telefon: {medlemTelefon}");
        }
        catch (KeyNotFoundException knfe)
        {
            Console.WriteLine("Fejl: " + knfe.Message);
        }
        
        List<Medlem> guldListe = register.HentGuldMedlemmer();

        Console.WriteLine("\n=== ALLE GULD MEDLEMMER ===");

        foreach (Medlem medlem in guldListe)
        {
            Console.WriteLine(medlem);
        }
        // --------- TILMELDING TIL BEGIVENHED DEL ---------
        List<string> tilmeldinger = new List<string>();

        Console.WriteLine("\nVil du tilmelde dig en begivenhed? (ja/nej)");
        string svarEvent = Console.ReadLine()?.Trim().ToLower();

        while (svarEvent == "ja")
        {
            TilmeldTilBegivenhed(register, tilmeldinger);

            Console.WriteLine("\nVil du tilmelde dig en begivenhed mere? (ja/nej)");
            svarEvent = Console.ReadLine()?.Trim().ToLower();
        }

// Vis alle tilmeldinger
        Console.WriteLine("\n=== TILMELDINGER ===");
        if (tilmeldinger.Count == 0)
        {
            Console.WriteLine("Ingen tilmeldinger endnu.");
        }
        else
        {
            foreach (string t in tilmeldinger)
            {
                // split format: "medlemsId|begivenhed"
                string[] dele = t.Split('|');
                int medlemsId = int.Parse(dele[0]);
                string begivenhed = dele[1];

                Medlem medlem = register.HentMedlem(medlemsId);
                Console.WriteLine($"- {medlem.Navn} (ID: {medlemsId}) er tilmeldt: {begivenhed}");
            }
        }
        static string VælgBegivenhed()
        {
            List<string> begivenheder = new List<string>
            {
                "Stander Hejsning",
                "Arbejdsdag",
                "Sommer frokost",
                "Bro Optagning",
                "Social sejltur"
            };

            Console.WriteLine("\n=== Vælg en begivenhed ===");
            for (int i = 0; i < begivenheder.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {begivenheder[i]}");
            }

            int valg;
            while (!int.TryParse(Console.ReadLine(), out valg) || valg < 1 || valg > begivenheder.Count)
            {
                Console.WriteLine("Ugyldigt valg. Vælg et nummer fra listen:");
            }

            return begivenheder[valg - 1];
        }

        static int VælgMedlemsId(MedlemsRegister register)
        {
            Console.Write("\nIndtast dit MedlemsId for at tilmelde dig: ");
            int medlemsId;

            while (!int.TryParse(Console.ReadLine(), out medlemsId))
            {
                Console.WriteLine("Ugyldigt input. Indtast et tal:");
            }

            Medlem medlem = register.HentMedlem(medlemsId);

            while (medlem == null)
            {
                Console.WriteLine("Medlem blev ikke fundet. Prøv igen:");
                while (!int.TryParse(Console.ReadLine(), out medlemsId))
                {
                    Console.WriteLine("Ugyldigt input. Indtast et tal:");
                }

                medlem = register.HentMedlem(medlemsId);
            }

            Console.WriteLine($"Tilmelding for: {medlem.Navn}");
            return medlemsId;
        }

        static void TilmeldTilBegivenhed(
            MedlemsRegister register,
            List<string> tilmeldinger)
        {
            string begivenhed = VælgBegivenhed();
            int medlemsId = VælgMedlemsId(register);

            // Undgå dobbelt tilmelding
            string nøgle = $"{medlemsId}|{begivenhed}";
            if (tilmeldinger.Contains(nøgle))
            {
                Console.WriteLine("Du er allerede tilmeldt denne begivenhed!");
                return;
            }

            tilmeldinger.Add(nøgle);
            Console.WriteLine($"\n✅ Du er nu tilmeldt: {begivenhed}");
        }

    }
}

 