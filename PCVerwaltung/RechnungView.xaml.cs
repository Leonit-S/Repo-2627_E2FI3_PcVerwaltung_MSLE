using System;

using System.Collections.Generic;

using System.Collections.ObjectModel;

using System.Diagnostics;

using System.Globalization;

using Microsoft.Win32;

using System.Windows;

using System.Windows.Controls;

using PCVerwaltung.Classes;

namespace PCVerwaltung

{

    public partial class RechnungView : UserControl

    {

        private readonly RechnungsKonfig _konfig = RechnungsKonfig.Laden();

        private readonly ObservableCollection<Rechnungsposition> _pos = new();

        private Rechnung? _rechnung;

        private bool _bereit;

        public RechnungView(IEnumerable<Kunde> kunden, IEnumerable<PC> pcs)

        {

            InitializeComponent();

            CmbKunde.ItemsSource = kunden;

            CmbPc.ItemsSource = pcs;

            CmbZahlung.ItemsSource = Enum.GetValues(typeof(Finanzierung));

            CmbZahlung.SelectedItem = Finanzierung.Bar;

            TxtPrime.Text = _konfig.Rabatte[KundenRanking.PRIME].ToString();

            TxtStandard.Text = _konfig.Rabatte[KundenRanking.STANDARD].ToString();

            TxtLow.Text = _konfig.Rabatte[KundenRanking.LOW].ToString();

            DgPos.ItemsSource = _pos;

            _pos.CollectionChanged += (s, e) =>

            {

                if (e.NewItems != null)

                    foreach (Rechnungsposition p in e.NewItems) p.PropertyChanged += (_, _) => Neu(null, null);

                Neu(null, null);

            };

            _bereit = true;

            Neu(null, null);

        }

        private void AuswahlGeaendert(object sender, SelectionChangedEventArgs e) => Neu(null, null);

        private void TextGeaendert(object sender, TextChangedEventArgs e) => Neu(null, null);

        // Berechnet die Rechnung bei jeder Änderung neu

        private void Neu(object? sender, RoutedEventArgs? e)

        {

            if (!_bereit) return;

            var kunde = CmbKunde.SelectedItem as Kunde;

            var zahlung = (Finanzierung)CmbZahlung.SelectedItem;

            bool low = kunde?.Ranking == KundenRanking.LOW;

            CmbZahlung.IsEnabled = !low;

            if (low && zahlung != Finanzierung.Bar) { CmbZahlung.SelectedItem = Finanzierung.Bar; return; }

            PnlFinanz.IsEnabled = Rechnung.IstFinanzierung(zahlung);

            try

            {

                _rechnung = new Rechnung(kunde, _pos, zahlung, _konfig, Zahl(TxtRaten), Dez(TxtZins), Zahl(TxtLaufzeit));

                TxtInfo.Text = low ? "Ranking LOW: nur Barzahlung möglich." : "";

            }

            catch (Exception ex)

            {

                _rechnung = null;

                TxtInfo.Text = ex.Message;

            }

            LstSummen.ItemsSource = _rechnung?.Summen;

            DgRaten.ItemsSource = _rechnung?.Raten;

        }

        private void PcUebernehmen(object sender, RoutedEventArgs e)

        {

            if (CmbPc.SelectedItem is not PC pc) return;

            _pos.Clear();

            void Add(string text, decimal preis = 0) => _pos.Add(new Rechnungsposition { Bezeichnung = text, Einzelpreis = preis });

            Add($"Gehäuse {pc.Case.Hersteller} {pc.Case.Modell}");

            Add($"CPU {pc.Cpu.Modell}");

            Add($"Mainboard {pc.Mainboard}");

            if (pc.Ram != null) Add($"RAM {pc.Ram.DisplayName}", pc.Ram.Preis);

        }

        private void PositionNeu(object sender, RoutedEventArgs e)

            => _pos.Add(new Rechnungsposition { Bezeichnung = "Neue Position" });

        private void RabatteSpeichern(object sender, RoutedEventArgs e)

        {

            _konfig.Rabatte[KundenRanking.PRIME] = Math.Clamp(Dez(TxtPrime), 0, 100);

            _konfig.Rabatte[KundenRanking.STANDARD] = Math.Clamp(Dez(TxtStandard), 0, 100);

            _konfig.Rabatte[KundenRanking.LOW] = Math.Clamp(Dez(TxtLow), 0, 100);

            _konfig.Speichern();

            Neu(null, null);

        }

        private void Erstellen(object sender, RoutedEventArgs e)

        {

            DgPos.CommitEdit(DataGridEditingUnit.Row, true);

            Neu(null, null);

            if (_rechnung == null) { MessageBox.Show(TxtInfo.Text, "Rechnung unvollständig"); return; }

            var dialog = new SaveFileDialog

            {

                Filter = "PDF-Datei (*.pdf)|*.pdf",

                FileName = $"Rechnung_{_rechnung.Kunde.Nachname}_{DateTime.Today:yyyy-MM-dd}.pdf"

            };

            if (dialog.ShowDialog() != true) return;   // abgebrochen -> keine Nummer verbrauchen

            try

            {

                _rechnung.Nummer = $"RE-{DateTime.Today:yyyy}-{_konfig.LetzteNummer + 1:D4}";

                _rechnung.AlsPdfSpeichern(dialog.FileName);

                _konfig.LetzteNummer++;

                _konfig.Speichern();

                // PDF direkt öffnen

                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });

            }

            catch (Exception ex)

            {

                MessageBox.Show($"PDF konnte nicht gespeichert werden:\n{ex.Message}", "Fehler");

            }

        }

        private static readonly CultureInfo De = new("de-DE");

        private static int Zahl(TextBox t) => int.TryParse(t.Text, out var v) ? v : 0;

        private static decimal Dez(TextBox t)

            => decimal.TryParse(t.Text.Replace('.', ','), NumberStyles.Number, De, out var v) ? v : 0;

    }

}
