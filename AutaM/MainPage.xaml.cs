namespace AutaM
{
    public class Auto
    {
        public string Kolor { get; set; }
        public string Felgi { get; set; }
        public bool[] Dodatki { get; set; }

        public Auto()
        {
            Kolor = "szary";
            Felgi = "stalowe";
            Dodatki = new bool[3] { false, false, false };
        }

        public Auto(string kolor, string felgi, bool[] dodatki)
        {
            Kolor = kolor;
            Felgi = felgi;
            Dodatki = dodatki;
        }

        public int ObliczCene()
        {
            int CenaBazowa = 75000;

            if (Kolor.ToLower() != "szary")
                CenaBazowa += 9000;

            if (Felgi.ToLower() == "aluminiowe")
                CenaBazowa += 7000;

            if (Dodatki[0]) CenaBazowa += 6000;
            if (Dodatki[1]) CenaBazowa += 8500;
            if (Dodatki[2]) CenaBazowa += 5000;

            return CenaBazowa;
        }

        public string Opis()
        {
            string opis = $"Kolor: {Kolor}\n";
            opis += $"Felgi: {Felgi}\n";
            string[] nazwyDodatkow = { "Czujniki parkowania", "Climatronic", "Nawigacja" };

            opis += "Dodatki:\n";
            for (int i = 0; i < Dodatki.Length; i++)
            {
                if (Dodatki[i])
                    opis += "- " + nazwyDodatkow[i] + "\n";
            }

            opis += $"\nCena bazowa: 75000 PLN\n";
            opis += $"RAZEM: {ObliczCene()} PLN";

            return opis;
        }
    }

    public partial class MainPage : ContentPage
    {
        Auto mojeAuto;

        public MainPage()
        {
            InitializeComponent();
            mojeAuto = new Auto();
            WycenaBox.Text = mojeAuto.Opis();
        }

        private void OnColorChanged(object? sender, EventArgs e)
        {
            string kolor = ColorPicker.SelectedItem.ToString()!;
            mojeAuto.Kolor = kolor;

            switch (kolor.ToLower())
            {
                case "czerwony":
                    CarImage.Source = "https://i.ibb.co/n8L6FVH1/czerwony.png";
                    break;
                case "zielony":
                    CarImage.Source = "https://i.ibb.co/8gBFDg2Y/zielony.png";
                    break;
                case "zolty":
                case "żółty":
                    CarImage.Source = "https://i.ibb.co/SDCZTqWN/zolty.png";
                    break;
                case "granatowy":
                    CarImage.Source = "https://i.ibb.co/n8Np5q7B/granatowy.png";
                    break;
                default:
                    CarImage.Source = "https://i.ibb.co/JwHHNHKJ/szary.png";
                    break;
            }

            WycenaBox.Text = mojeAuto.Opis();
        }

        private void OnFelgiChanged(object? sender, CheckedChangedEventArgs e)
        {
            var radio = (RadioButton)sender;
            if (radio.IsChecked)
            {
                mojeAuto.Felgi = radio.Content.ToString()!;
                WycenaBox.Text = mojeAuto.Opis();
            }
        }

        private void OnDodatkiChanged(object? sender, CheckedChangedEventArgs e)
        {
            var checkbox = (CheckBox)sender;
            string nazwaDodatku = checkbox.ClassId ?? "";

            switch (nazwaDodatku)
            {
                case "Czujniki parkowania":
                    mojeAuto.Dodatki[0] = checkbox.IsChecked;
                    break;
                case "Climatronic":
                    mojeAuto.Dodatki[1] = checkbox.IsChecked;
                    break;
                case "Nawigacja":
                    mojeAuto.Dodatki[2] = checkbox.IsChecked;
                    break;
            }

            WycenaBox.Text = mojeAuto.Opis();
        }
    }
}

