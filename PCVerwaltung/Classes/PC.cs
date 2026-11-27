using System;

namespace PCVerwaltung.Classes

{

    public class PC

    {

        public Case Case { get; }

        public CPU Cpu { get; }

        public Mainboard Mainboard { get; }

        public Ram? Ram { get; }

        public PC(Case @case, CPU cpu, Mainboard mainboard, Ram? ram)

        {

            Case = @case ?? throw new ArgumentNullException(nameof(@case));

            Cpu = cpu ?? throw new ArgumentNullException(nameof(cpu));

            Mainboard = mainboard ?? throw new ArgumentNullException(nameof(mainboard));

            Ram = ram; // RAM ist optional

        }

        public PC(Case @case, CPU cpu, Mainboard mainboard)

            : this(@case, cpu, mainboard, null)

        {

        }

        public override string ToString()

            => $"{Cpu.Modell} | {Ram?.DisplayName} | {Mainboard.Hersteller} {Mainboard.Modell} ({Mainboard.Formfaktor}) | {Case.Hersteller} {Case.Modell}";

    }

}
