using System;

using System.Collections.Generic;

using System.ComponentModel;

using System.Globalization;

using System.IO;

using System.Linq;

using System.Text;

using System.Text.Json;

namespace PCVerwaltung.Classes

{

    public class Rechnungsposition : INotifyPropertyChanged

    {

        private int _menge = 1;

        private decimal _preis;

        public string Bezeichnung { get; set; } = "";

        public int Menge { get => _menge; set { _menge = value; Geaendert(); } }

        public decimal Einzelpreis { get => _preis; set { _preis = value; Geaendert(); } }

        public decimal Gesamt => Rechnung.Runden(Menge * Einzelpreis);

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Geaendert() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));

    }

    public class RechnungsKonfig

    {

        public Dictionary<KundenRanking, decimal> Rabatte { get; set; } = new()

        {

            [KundenRanking.PRIME] = 14,
            [KundenRanking.STANDARD] = 5,
            [KundenRanking.LOW] = 0

        };

        public int LetzteNummer { get; set; }

        private static string Pfad => Path.Combine(

            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PCVerwaltung", "rechnung.json");

        public static RechnungsKonfig Laden()

        {

            try { return JsonSerializer.Deserialize<RechnungsKonfig>(File.ReadAllText(Pfad)) ?? new(); }

            catch { return new(); }

        }

        public void Speichern()

        {

            Directory.CreateDirectory(Path.GetDirectoryName(Pfad)!);

            File.WriteAllText(Pfad, JsonSerializer.Serialize(this));

        }

    }

    public record Rate(int Nr, DateTime Faellig, decimal Betrag, decimal Zinsen, decimal Rest);

    public record Summe(string Text, decimal Betrag);

    public class Rechnung

    {

        public const decimal MwStSatz = 0.19m;

        public string Nummer { get; set; } = "ENTWURF";

        public DateTime Datum { get; } = DateTime.Today;

        public Kunde Kunde { get; }

        public Finanzierung Zahlungsart { get; }

        public List<Rechnungsposition> Positionen { get; }

        public decimal RabattSatz { get; }

        public decimal Netto { get; }

        public decimal Rabatt { get; }

        public decimal MwSt { get; }

        public decimal Brutto { get; }

        public List<Rate> Raten { get; } = new();

        public decimal Gesamt => Raten.Any() ? Raten.Sum(r => r.Betrag) : Brutto;

        public static bool IstFinanzierung(Finanzierung z) => z is Finanzierung.Ratenzahlung or Finanzierung.Leasing;

        public Rechnung(Kunde? kunde, IEnumerable<Rechnungsposition> positionen, Finanzierung zahlungsart,

                        RechnungsKonfig konfig, int raten = 0, decimal zinsProzent = 0, int laufzeitMonate = 0)

        {

            Kunde = kunde ?? throw new ArgumentException("Bitte einen Kunden auswählen.");

            if (kunde.Ranking == KundenRanking.LOW && zahlungsart != Finanzierung.Bar)

                throw new ArgumentException("Kunden mit Ranking LOW können nur bar zahlen.");

            Positionen = positionen.Select(p => new Rechnungsposition

            { Bezeichnung = p.Bezeichnung, Menge = p.Menge, Einzelpreis = p.Einzelpreis }).ToList();

            Netto = Positionen.Sum(p => p.Gesamt);

            if (Netto <= 0) throw new ArgumentException("Der Rechnungsbetrag muss größer als 0 € sein.");

            Zahlungsart = zahlungsart;

            RabattSatz = zahlungsart == Finanzierung.Bar ? konfig.Rabatte[kunde.Ranking] : 0; // Rabatt nur bei Barzahlung

            Rabatt = Runden(Netto * RabattSatz / 100);

            MwSt = Runden((Netto - Rabatt) * MwStSatz);   // Rabatt mindert die MwSt-Bemessungsgrundlage

            Brutto = Netto - Rabatt + MwSt;

            if (IstFinanzierung(zahlungsart)) RatenBerechnen(raten, zinsProzent, laufzeitMonate);

        }

        // Annuitätendarlehen: gleiche Raten, letzte Rate gleicht Rundung aus

        private void RatenBerechnen(int n, decimal zinsProzent, int laufzeit)

        {

            if (n < 1 || laufzeit < n || laufzeit % n != 0)

                throw new ArgumentException("Laufzeit (Monate) muss ein Vielfaches der Ratenanzahl sein.");

            if (zinsProzent < 0) throw new ArgumentException("Der Zinssatz darf nicht negativ sein.");

            int intervall = laufzeit / n;

            decimal i = zinsProzent / 100 * intervall / 12;

            decimal rate = i == 0 ? Runden(Brutto / n)

                                  : Runden(Brutto * i / (1 - (decimal)Math.Pow((double)(1 + i), -n)));

            decimal rest = Brutto;

            for (int k = 1; k <= n; k++)

            {

                decimal zinsen = Runden(rest * i);

                decimal tilgung = k == n ? rest : Math.Min(rate - zinsen, rest);

                rest -= tilgung;

                Raten.Add(new Rate(k, Datum.AddMonths(k * intervall), tilgung + zinsen, zinsen, rest));

            }

        }

        public IEnumerable<Summe> Summen

        {

            get

            {

                yield return new Summe("Netto", Netto);

                if (Rabatt > 0) yield return new Summe($"Barzahlungsrabatt {RabattSatz:0.##} %", -Rabatt);

                yield return new Summe("MwSt. 19 %", MwSt);

                yield return new Summe("Brutto", Brutto);

                if (Raten.Any()) yield return new Summe("Gesamt inkl. Zinsen", Gesamt);

            }

        }

        public static decimal Runden(decimal b) => Math.Round(b, 2, MidpointRounding.AwayFromZero);

        public static string Euro(decimal b) => b.ToString("C", new CultureInfo("de-DE"));

        // Schreibt die Rechnung direkt als PDF-Datei (ohne Zusatzpaket)

        public void AlsPdfSpeichern(string pfad)

        {

            var pdf = new EinfachesPdf();

            pdf.Text(50, $"Rechnung {Nummer}", 18, true); pdf.Zeile(30);

            pdf.Text(50, $"Datum: {Datum:dd.MM.yyyy}"); pdf.Zeile(22);

            pdf.Text(50, $"{Kunde.Vorname} {Kunde.Nachname}"); pdf.Zeile();

            pdf.Text(50, $"{Kunde.Strasse} {Kunde.Hausnummer}"); pdf.Zeile();

            pdf.Text(50, $"{Kunde.PLZ} {Kunde.Ort}"); pdf.Zeile(22);

            pdf.Text(50, $"Ranking: {Kunde.Ranking}     Zahlungsart: {Zahlungsart}"); pdf.Zeile(26);

            double[] spalten = { 50, 330, 390, 470 };

            pdf.Spalten(spalten, true, "Bezeichnung", "Menge", "Einzelpreis", "Gesamt");

            pdf.Linie();

            foreach (var p in Positionen)

                pdf.Spalten(spalten, false, Kuerzen(p.Bezeichnung, 48), p.Menge.ToString(), Euro(p.Einzelpreis), Euro(p.Gesamt));

            pdf.Linie();

            pdf.Zeile(6);

            foreach (var s in Summen)

            {

                bool fett = s.Text is "Brutto" or "Gesamt inkl. Zinsen";

                pdf.Spalten(new double[] { 330, 470 }, fett, s.Text, Euro(s.Betrag));

            }

            if (Raten.Any())

            {

                pdf.Zeile(20);

                pdf.Text(50, "Ratenplan", 12, true); pdf.Zeile(18);

                double[] rs = { 50, 90, 180, 280, 380 };

                pdf.Spalten(rs, true, "Nr.", "Fällig", "Rate", "Zinsen", "Restschuld");

                foreach (var r in Raten)

                    pdf.Spalten(rs, false, r.Nr.ToString(), r.Faellig.ToString("dd.MM.yyyy"),

                                Euro(r.Betrag), Euro(r.Zinsen), Euro(r.Rest));

            }

            pdf.Speichern(pfad);

        }

        private static string Kuerzen(string text, int max) => text.Length <= max ? text : text[..(max - 1)] + "…";

    }

    // Minimaler PDF-Erzeuger (A4, Helvetica, Umlaute und € werden unterstützt)

    internal class EinfachesPdf

    {

        private readonly List<StringBuilder> _seiten = new();

        private StringBuilder _seite = new();

        private double _y;

        public EinfachesPdf() => NeueSeite();

        private void NeueSeite()

        {

            _seite = new StringBuilder();

            _seiten.Add(_seite);

            _y = 790;

        }

        public void Text(double x, string text, double groesse = 10, bool fett = false)

            => _seite.Append($"BT /{(fett ? "F2" : "F1")} {Z(groesse)} Tf {Z(x)} {Z(_y)} Td ({Escape(text)}) Tj ET\n");

        public void Spalten(double[] x, bool fett, params string[] texte)

        {

            for (int i = 0; i < texte.Length; i++) Text(x[i], texte[i], 10, fett);

            Zeile();

        }

        public void Linie() => _seite.Append($"0.5 w 50 {Z(_y + 10)} m 545 {Z(_y + 10)} l S\n");

        public void Zeile(double abstand = 15)

        {

            _y -= abstand;

            if (_y < 50) NeueSeite();

        }

        public void Speichern(string pfad)

        {

            using var ms = new MemoryStream();

            var offsets = new List<long>();

            void Schreib(string s) { var b = Kodieren(s); ms.Write(b, 0, b.Length); }

            void Objekt(string inhalt) { offsets.Add(ms.Position); Schreib($"{offsets.Count} 0 obj\n{inhalt}\nendobj\n"); }

            Schreib("%PDF-1.4\n");

            string kids = string.Join(" ", Enumerable.Range(0, _seiten.Count).Select(i => $"{5 + 2 * i} 0 R"));

            Objekt("<< /Type /Catalog /Pages 2 0 R >>");

            Objekt($"<< /Type /Pages /Kids [{kids}] /Count {_seiten.Count} >>");

            Objekt("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");

            Objekt("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");

            foreach (var seite in _seiten)

            {

                int inhaltNr = offsets.Count + 2;

                Objekt("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] " +

                       $"/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {inhaltNr} 0 R >>");

                string inhalt = seite.ToString();

                Objekt($"<< /Length {Kodieren(inhalt).Length} >>\nstream\n{inhalt}endstream");

            }

            long xref = ms.Position;

            Schreib($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");

            foreach (var o in offsets) Schreib($"{o:D10} 00000 n \n");

            Schreib($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");

            File.WriteAllBytes(pfad, ms.ToArray());

        }

        private static string Z(double d) => d.ToString("0.##", CultureInfo.InvariantCulture);

        private static string Escape(string s) => s.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");

        // WinAnsi-Kodierung: Latin-1 + Sonderzeichen €, –, …

        private static byte[] Kodieren(string s) => s.Select(c => c switch

        {

            '€' => (byte)0x80,

            '–' => (byte)0x96,

            '…' => (byte)0x85,

            _ when c < 256 => (byte)c,

            _ => (byte)'?'

        }).ToArray();

    }

}
