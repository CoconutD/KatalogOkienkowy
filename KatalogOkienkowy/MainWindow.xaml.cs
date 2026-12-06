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
    }
}