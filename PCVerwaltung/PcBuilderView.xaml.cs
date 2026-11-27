using PCVerwaltung.Classes;
using System;
using System.Windows;
using System.Windows.Controls;
namespace PCVerwaltung
{
    public partial class PcBuilderView : UserControl
    {
        public PcBuilderView()
        {
            InitializeComponent();
            DataContext = (App)Application.Current;
        }
        private void OnSaveClick(object sender, RoutedEventArgs e)
        {
            var selCase = CmbCase.SelectedItem as Case;
            var selMb = CmbMainboard.SelectedItem as Mainboard;
            var selCpu = CmbCpu.SelectedItem as CPU;
            var selRam = CmbRAM.SelectedItem as Ram;
            if (selCase == null || selMb == null ||
                selCpu == null || selRam == null)
            {
                MessageBox.Show(
                    "Bitte Gehaeuse, Mainboard, CPU und RAM auswaehlen.",
                    "Auswahl unvollstaendig",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            bool fits = selCase.Formfaktor switch
            {
                Formfaktor.ATX => true,
                Formfaktor.MicroATX =>
                    selMb.Formfaktor == Formfaktor.MicroATX ||
                    selMb.Formfaktor == Formfaktor.MiniITX,
                Formfaktor.MiniITX =>
                    selMb.Formfaktor == Formfaktor.MiniITX,
                _ => false
            };
            if (!fits)
            {
                MessageBox.Show(
                    $"Formfaktor nicht kompatibel:\nGehäuse {selCase.Formfaktor} - Board {selMb.Formfaktor}",
                    "Inkompatibel",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            var cpuSockelProp = typeof(CPU).GetProperty("Sockel");
            if (cpuSockelProp != null)
            {
                var cpuSockel = cpuSockelProp.GetValue(selCpu);
                if (!Equals(cpuSockel, selMb.Sockel))
                {
                    MessageBox.Show(
                        $"Sockel nicht kompatibel:\nCPU {cpuSockel} - Board {selMb.Sockel}",
                        "Inkompatibel",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }
            var pc = new PC(selCase, selCpu, selMb, selRam);
            App.PCs.Add(pc);
            dgPCs.Items.Refresh();
            MessageBox.Show(
                "PC zur Liste hinzugefuegt.",
                "Gespeichert",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
