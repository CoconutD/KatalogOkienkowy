using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KatalogOkienkowy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Produkt> produkty;

        public MainWindow()
        {
            InitializeComponent();

            produkty = new List<Produkt>
            {
                new Produkt("Mleko", 2.5, "Nabiał", 10),
                new Produkt("Chleb", 3.0, "Pieczywo", 5),
                new Produkt("Jajka", 1.5, "Nabiał", 20),
                new Produkt("Masło", 4.0, "Nabiał", 8),
                new Produkt("Ser żółty", 6.0, "Nabiał", 12)
            };
            OdswiezPodsumowanie();
            CheckBoxCzyProduktDostepny.IsChecked = true;
        }

        // Pokazuje liczbę produktów i wartość magazynu
        private void OdswiezPodsumowanie()
        {
            EtykietaLiczbaProduktow.Text = $"{produkty.Count}";
            EtykietaWartoscMagazyn.Text = $"{Produkt.ObliczWartoscMagazynu(produkty)} zł";
        }

        private void OdswiezClick(object sender, RoutedEventArgs e)
        {
            OdswiezPodsumowanie();
        }

        // Usuwa ostatni produkt z listy po potwierdzeniu
        private void UsunClick(object sender, RoutedEventArgs e)
        {
            if (produkty.Count == 0)
            {
                MessageBox.Show("Lista produktów jest pusta.", "Usuwanie", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Produkt ostatni = produkty[produkty.Count - 1];
            MessageBoxResult odpowiedz = MessageBox.Show($"Usunąć produkt {ostatni.Nazwa}?", "Usuwanie", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (odpowiedz == MessageBoxResult.Yes)
            {
                produkty.Remove(ostatni);
                OdswiezPodsumowanie();
            }
        }

        private void ZamknijClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Pyta, czy na pewno zamknąć okno
        private void OknoZamykane(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxResult odpowiedz = MessageBox.Show("Czy na pewno chcesz zamknąć katalog?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (odpowiedz == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        // Sprawdza pole, w którym coś wpisano, i koloruje je
        private void PoleZmienione(object sender, TextChangedEventArgs e)
        {
            TextBox pole = (TextBox)sender;
            bool poprawne;

            if (pole == TextBoxNazwaProduktu)
            {
                poprawne = !string.IsNullOrWhiteSpace(pole.Text);
            }
            else
            {
                poprawne = double.TryParse(pole.Text, out double liczba) && liczba >= 0;
            }

            if (poprawne)
            {
                pole.Background = Brushes.White;
            }
            else
            {
                pole.Background = Brushes.MistyRose;
            }

            DodajProdukty.IsEnabled = CzyFormularzPoprawny();
            PokazPodglad();
        }

        // Przycisk "Dodaj" działa tylko gdy wszystkie pola są dobre
        private bool CzyFormularzPoprawny()
        {
            bool nazwaOk = !string.IsNullOrWhiteSpace(TextBoxNazwaProduktu.Text);
            bool cenaOk = double.TryParse(TextBoxCenaProduktu.Text, out double cena) && cena >= 0;
            bool iloscOk = int.TryParse(TextBoxIloscProduktu.Text, out int ilosc) && ilosc >= 0;

            return nazwaOk && cenaOk && iloscOk;
        }

        private string WybranaKategoria()
        {
            if (ComboBoxKategoriaProduktu.SelectedItem == null)
            {
                return "";
            }

            ComboBoxItem pozycja = (ComboBoxItem)ComboBoxKategoriaProduktu.SelectedItem;
            return pozycja.Content.ToString();
        }

        private void KategoriaZmieniona(object sender, SelectionChangedEventArgs e)
        {
            PokazPodglad();
        }

        private void DostepnoscZmieniona(object sender, RoutedEventArgs e)
        {
            if (CheckBoxCzyProduktDostepny.IsChecked == true)
            {
                CheckBoxCzyProduktDostepny.Content = "Produkt dostępny";
            }
            else
            {
                CheckBoxCzyProduktDostepny.Content = "Produkt niedostępny";
            }

            PokazPodglad();
        }

        // Pokazuje pod formularzem jak będzie wyglądał produkt
        private void PokazPodglad()
        {
            string dostepnosc = "Nie";
            if (CheckBoxCzyProduktDostepny.IsChecked == true)
            {
                dostepnosc = "Tak";
            }

            EtykietaPodglad.Text = "Nazwa: " + TextBoxNazwaProduktu.Text + "\n"
                + "Cena: " + TextBoxCenaProduktu.Text + " zł\n"
                + "Ilość: " + TextBoxIloscProduktu.Text + "\n"
                + "Kategoria: " + WybranaKategoria() + "\n"
                + "Dostępny: " + dostepnosc;
        }

        private void DodajClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBoxNazwaProduktu.Text))
            {
                MessageBox.Show("Wpisz nazwę produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (double.TryParse(TextBoxCenaProduktu.Text, out double cena) == false || cena < 0)
            {
                MessageBox.Show("Cena musi być liczbą od 0 w górę.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (int.TryParse(TextBoxIloscProduktu.Text, out int ilosc) == false || ilosc < 0)
            {
                MessageBox.Show("Ilość musi być liczbą całkowitą od 0 w górę.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (WybranaKategoria() == "")
            {
                MessageBox.Show("Wybierz kategorię.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Produkt nowy = new Produkt(TextBoxNazwaProduktu.Text, cena, WybranaKategoria(), ilosc);
            nowy.Dostepny = CheckBoxCzyProduktDostepny.IsChecked == true;
            produkty.Add(nowy);

            OdswiezPodsumowanie();
            WyczyscFormularz();
            EtykietaKomunikat.Text = "Dodano produkt: " + nowy.Nazwa;
        }

        private void WyczyscFormularz()
        {
            TextBoxNazwaProduktu.Text = "";
            TextBoxCenaProduktu.Text = "";
            TextBoxIloscProduktu.Text = "";
            TextBoxNazwaProduktu.Background = Brushes.White;
            TextBoxCenaProduktu.Background = Brushes.White;
            TextBoxIloscProduktu.Background = Brushes.White;
            ComboBoxKategoriaProduktu.SelectedIndex = -1;
            CheckBoxCzyProduktDostepny.IsChecked = true;
            DodajProdukty.IsEnabled = false;
            PokazPodglad();
            TextBoxNazwaProduktu.Focus();
        }

        private void WyczyscClick(object sender, RoutedEventArgs e)
        {
            WyczyscFormularz();
            EtykietaKomunikat.Text = "";
        }
    }
}