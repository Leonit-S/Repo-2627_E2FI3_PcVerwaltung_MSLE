using System;

namespace PCVerwaltung.Classes
{
    class Rechnung
    {
        // Attribute
        public int Rechnungsnummer { get; set; }
        public DateTime Rechnungsdatum { get; set; }
        public string Kunde { get; set; }
        public string Beschreibung { get; set; }
        public decimal Nettobetrag { get; set; }
        public decimal Mehrwertsteuer { get; set; }
        public decimal Bruttobetrag { get; set; }
        public bool Bezahlt { get; set; }

        // Konstruktor
        public Rechnung(int rechnungsnummer, DateTime rechnungsdatum,
                        string kunde, string beschreibung,
                        decimal nettobetrag)
        {
            Rechnungsnummer = rechnungsnummer;
            Rechnungsdatum = rechnungsdatum;
            Kunde = kunde;
            Beschreibung = beschreibung;
            Nettobetrag = nettobetrag;
            Mehrwertsteuer = nettobetrag * 0.19m;
            Bruttobetrag = nettobetrag + Mehrwertsteuer;
            Bezahlt = false;
        }

        // Rechnung als bezahlt markieren
        public void RechnungBezahlen()
        {
            Bezahlt = true;
        }

        // Rechnungsinformationen ausgeben
        public void RechnungAnzeigen()
        {
            Console.WriteLine("Rechnungsnummer: " + Rechnungsnummer);
            Console.WriteLine("Rechnungsdatum: " + Rechnungsdatum.ToShortDateString());
            Console.WriteLine("Kunde: " + Kunde);
            Console.WriteLine("Beschreibung: " + Beschreibung);
            Console.WriteLine("Nettobetrag: " + Nettobetrag + " €");
            Console.WriteLine("Mehrwertsteuer: " + Mehrwertsteuer + " €");
            Console.WriteLine("Bruttobetrag: " + Bruttobetrag + " €");
            Console.WriteLine("Bezahlt: " + (Bezahlt ? "Ja" : "Nein"));
        }
    }
}
