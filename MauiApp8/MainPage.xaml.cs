using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp8
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new Bmi();
        }
        public partial class Bmi : INotifyPropertyChanged
        {
            private double wzrost;
            private double waga;

            public event PropertyChangedEventHandler? PropertyChanged;

            public double Wzrost
            {
                get => wzrost;
                set
                {
                    if (wzrost != value)
                    {
                        wzrost = value;
                        OnPropertyChanged(nameof(Wzrost));
                        OnPropertyChanged(nameof(Bmii));
                        OnPropertyChanged(nameof(Kategoria));
                    }
                }
            }
            public double Waga
            {
                get => waga;
                set
                {
                    if (waga != value)
                    {
                        waga = value;
                        OnPropertyChanged(nameof(Waga));
                        OnPropertyChanged(nameof(Bmii));
                        OnPropertyChanged(nameof(Kategoria));
                    }
                }
            }
            public double Bmii => Waga / (Wzrost * Wzrost);

            public string Kategoria
            {
                get
                {

                    if (Bmii < 18.5)
                        return "Niedowaga";
                    else if (Bmii < 25)
                        return "Norma";
                    else if (Bmii <= 29.9)
                        return "Nadwaga";
                    else
                        return "Otylosc";

                }
            }
            protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }
}
