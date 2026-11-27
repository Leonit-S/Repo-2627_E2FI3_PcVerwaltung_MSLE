using PCVerwaltung.Classes;

using System.Collections.Generic;

using System.Windows;

namespace PCVerwaltung

{

    /// <summary>

    /// Interaction logic for App.xaml

    /// </summary>

    public partial class App : Application

    {

        // Gehäuse

        public static List<Case> Cases { get; } = new()

        {

            new Case("Fractal Design", "Meshify 2",       Formfaktor.ATX),

            new Case("Cooler Master",  "NR400",           Formfaktor.MicroATX),

            new Case("NZXT",           "H1",              Formfaktor.MiniITX),

            new Case("be quiet!",      "Pure Base 500DX", Formfaktor.ATX),

            new Case("Lian Li",        "O11 Dynamic",     Formfaktor.ATX),

        };

        // CPUs

        public static List<CPU> CPUs { get; } = new()

        {

            new CPU("AMD Ryzen 7 7800X3D",  4.2, 5),

            new CPU("Intel Core i5-13600K", 3.5, 4),

            new CPU("AMD Ryzen 5 5600",     3.5, 4),

            new CPU("Intel Core i7-12700F", 2.1, 1),

            new CPU("AMD Ryzen 7 5700G",    3.8, 3),

        };

        // Mainboards

        public static List<Mainboard> Mainboards { get; } = new()

        {

            new Mainboard("ASUS",     "TUF GAMING B650-PLUS", Formfaktor.ATX,      SockelTyp.AM5,     2),

            new Mainboard("MSI",      "PRO B760M-A",          Formfaktor.MicroATX, SockelTyp.LGA1700, 5),

            new Mainboard("Gigabyte", "B550I AORUS PRO AX",   Formfaktor.MiniITX,  SockelTyp.AM4,     4),

            new Mainboard("ASRock",   "B650M Pro RS",         Formfaktor.MicroATX, SockelTyp.AM5,     3),

            new Mainboard("ASUS",     "ROG Strix Z690-A",     Formfaktor.ATX,      SockelTyp.LGA1700, 3),

        };

        // RAM

        public static List<Ram> RAMs { get; } = new()

        {

            new Ram("Corsair",  16, 3200,  39.99m, 3),

            new Ram("Kingston",  8, 3200,  19.99m, 5),

            new Ram("G.Skill",  32, 3600,  74.99m, 4),

            new Ram("Crucial",  16, 3200,  34.99m, 5),

            new Ram("Corsair",  32, 5600, 109.99m, 2)

        };

        // Kunden

        public static List<Kunde> Customers { get; } = new()

        {

            new Kunde

            {

                Vorname = "Max", Nachname = "Mustermann",

                Strasse = "Musterstraße", Hausnummer = "1",

                PLZ = "12345", Ort = "Musterstadt", Email = "",

                Ranking = KundenRanking.PRIME

            },

            new Kunde

            {

                Vorname = "Erika", Nachname = "Musterfrau",

                Strasse = "Hauptstraße", Hausnummer = "5",

                PLZ = "54321", Ort = "Beispielstadt", Email = "",

                Ranking = KundenRanking.STANDARD

            },

            new Kunde

            {

                Vorname = "Tim", Nachname = "Test",

                Strasse = "Nebenweg", Hausnummer = "7",

                PLZ = "11111", Ort = "Teststadt", Email = "",

                Ranking = KundenRanking.LOW

            }

        };

        // Bereits vorhandene PCs

        public static List<PC> PCs { get; } = new()

        {

            new PC(Cases[0], CPUs[0], Mainboards[0], RAMs[0]),

            new PC(Cases[1], CPUs[1], Mainboards[1], RAMs[1]),

            new PC(Cases[2], CPUs[2], Mainboards[2], RAMs[2]),

            new PC(Cases[3], CPUs[3], Mainboards[4], RAMs[3]),

            new PC(Cases[4], CPUs[4], Mainboards[3], RAMs[4]),

        };

    }

}
