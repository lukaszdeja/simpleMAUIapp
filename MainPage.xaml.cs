
using Fitatu.Models;
using Fitatu.Services;
using System.Collections.ObjectModel;

namespace Fitatu
{
    public partial class MainPage : ContentPage
    {

        private DatabaseService baza;

        public ObservableCollection<Zjedzone> ListaSniadanie { get; set; } = new ObservableCollection<Zjedzone>();
        public ObservableCollection<Zjedzone> ListaObiad { get; set; } = new ObservableCollection<Zjedzone>();

        public ObservableCollection<Zjedzone> ListaKolacja { get; set; } = new ObservableCollection<Zjedzone>();



        public MainPage()
        {
            InitializeComponent();

            baza = new DatabaseService();

            kolekcjaSniadanie.ItemsSource = ListaSniadanie;

            kolekcjaObiad.ItemsSource = ListaObiad;

            kolekcjaKolacja.ItemsSource = ListaKolacja;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await baza.Init();

            await ZaladujProduktyDoPickera();

            if (ListaSniadanie.Count == 0)
            {
                var dane = await baza.GetSniadanie();

                foreach (var item in dane)
                {
                    ListaSniadanie.Add(item);
                }
            }
            if (ListaObiad.Count == 0)
            {
                var dane = await baza.GetObiad();

                foreach (var item in dane)
                {
                    ListaObiad.Add(item);
                }
            }
            if (ListaKolacja.Count == 0)
            {
                var dane = await baza.GetKolacja();

                foreach (var item in dane)
                {
                    ListaKolacja.Add(item);
                }
            }

            var obj1 = Zlicz(ListaSniadanie);
            var obj2 = Zlicz(ListaObiad);
            var obj3 = Zlicz(ListaKolacja);
            var kalorie1 = obj1.Kcal;
            var kalorie2 = obj2.Kcal;
            var kalorie3 = obj3.Kcal;
            labelSniadanie.Text = "Suma: " + kalorie1.ToString() + " kcal";
            labelObiad.Text = "Suma: " + kalorie2.ToString() + " kcal";
            labelKolacja.Text = "Suma: " + kalorie3.ToString() + " kcal";
        }

        private async Task ZaladujProduktyDoPickera()
        {
            var produkty = await baza.GetProdukty();
            PickerSniadanie.ItemsSource = produkty;
            PickerObiad.ItemsSource = produkty;
            PickerKolacja.ItemsSource = produkty;
        }

        private Zjedzone Zlicz(ObservableCollection<Zjedzone> lista)
        {
            double sumaKcal = 0;
            double sumaBialko = 0;
            double sumaWeglowodany = 0;
            double sumaTluszcz = 0;
            foreach (var item in lista)
            {
                sumaKcal += item.ZjedzoneKalorie;
                sumaBialko += item.ZjedzoneBialko;
                sumaWeglowodany += item.ZjedzoneWeglowodany;
                sumaTluszcz += item.ZjedzoneTluszcz;
            }
            Zjedzone obj = new Zjedzone();
            obj.Kcal = Math.Round(sumaKcal, 1);
            obj.Bialko = Math.Round(sumaBialko, 2);
            obj.Weglowodany = Math.Round(sumaWeglowodany, 2);
            obj.Tluszcz = Math.Round(sumaTluszcz, 2);
            return obj;
        }

        private async void Button_Sniadanie_Clicked(object sender, EventArgs e)
        {
            if (PickerSniadanie.SelectedIndex != -1)
            {
                var obj = (Produkt)PickerSniadanie.SelectedItem;
                var id = obj.id;
                var tekst = sniadanieIlosc.Text;
                if (tekst != null && tekst != "")
                {
                    int ilosc;
                    if (int.TryParse(tekst, out ilosc))
                    {
                        if (ilosc > 0)
                        {
                            await baza.AddSniadanie(id, ilosc);

                            ListaSniadanie.Add(new Zjedzone
                            {
                                id = obj.id,
                                Nazwa = obj.Nazwa,
                                Kcal = obj.Kcal,
                                Bialko = obj.Bialko,
                                Weglowodany = obj.Weglowodany,
                                Tluszcz = obj.Tluszcz,
                                Ilosc = ilosc
                            });
                        }
                    }
                }
            }
            sniadanieIlosc.Text = "";
            PickerSniadanie.SelectedIndex = -1;

        }

        private async void Button_Obiad_Clicked(object sender, EventArgs e)
        {
            if (PickerObiad.SelectedIndex != -1)
            {
                var obj = (Produkt)PickerObiad.SelectedItem;
                var id = obj.id;
                var tekst = obiadIlosc.Text;
                if (tekst != null && tekst != "")
                {
                    int ilosc;
                    if (int.TryParse(tekst, out ilosc))
                    {
                        if (ilosc > 0)
                        {
                            await baza.AddObiad(id, ilosc);
                            ListaObiad.Add(new Zjedzone
                            {
                                id = obj.id,
                                Nazwa = obj.Nazwa,
                                Kcal = obj.Kcal,
                                Bialko = obj.Bialko,
                                Weglowodany = obj.Weglowodany,
                                Tluszcz = obj.Tluszcz,
                                Ilosc = ilosc
                            });

                        }
                    }
                }
            }
            obiadIlosc.Text = "";
            PickerObiad.SelectedIndex = -1;
        }

        private async void Button_Kolacja_Clicked(object sender, EventArgs e)
        {
            if (PickerKolacja.SelectedIndex != -1)
            {
                var obj = (Produkt)PickerKolacja.SelectedItem;
                var id = obj.id;
                var tekst = kolacjaIlosc.Text;
                if (tekst != null && tekst != "")
                {
                    int ilosc;
                    if (int.TryParse(tekst, out ilosc))
                    {
                        if (ilosc > 0)
                        {
                            await baza.AddKolacja(id, ilosc);
                            ListaKolacja.Add(new Zjedzone
                            {
                                id = obj.id,
                                Nazwa = obj.Nazwa,
                                Kcal = obj.Kcal,
                                Bialko = obj.Bialko,
                                Weglowodany = obj.Weglowodany,
                                Tluszcz = obj.Tluszcz,
                                Ilosc = ilosc
                            });
                        }
                    }
                }
            }
            kolacjaIlosc.Text = "";
            PickerKolacja.SelectedIndex = -1;
        }
    }
}
