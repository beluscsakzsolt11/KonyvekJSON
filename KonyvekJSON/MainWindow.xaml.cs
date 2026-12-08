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
using System.IO;
using System.Text.Json;

namespace KonyvekJSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class Kiado
        {
            public string nev { get; set; }
            public int kiadas_ev { get; set; }
            public string orszag { get; set; }
            public Kiado(string nev, int kiadas_ev, string orszag)
            {
                this.nev = nev;
                this.kiadas_ev = kiadas_ev;
                this.orszag = orszag;
            }
        }
        public class Konyv
        {
            public string cim { get; set; }
            public List<string> szerzok { get; set; }
            public Kiado kiado { get; set; }
            public int oldalszam { get; set; }
            public List<string> kategoriak { get; set; }
            public int ar { get; set; }
            public bool elkeszult { get; set; }

            public string SzerzokSzoveg => string.Join(", ", szerzok);
            public string KategoriakSzoveg => string.Join(", ", kategoriak);

            public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
            {
                this.cim = cim;
                this.szerzok = szerzok;
                this.kiado = kiado;
                this.oldalszam = oldalszam;
                this.kategoriak = kategoriak;
                this.ar = ar;
                this.elkeszult = elkeszult;
            }
        }
        public class Konyvtar
        {
            public List<Konyv> konyvtar { get; set; }
        }
        public List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            var json = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<Konyvtar>(json).konyvtar;
            datagrid.ItemsSource = konyvek;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var cim = txtTitle.Text;
            var szerzok = txtAuthors.Text.Split(',').Select(s => s.Trim()).ToList();
            var kiado = new Kiado(txtPublisher.Text, int.Parse(txtPublishYear.Text), txtCountry.Text);
            var oldalszam = int.Parse(txtPages.Text);
            var kategoriak = txtCategories.Text.Split(',').Select(s => s.Trim()).ToList();
            var ar = int.Parse(txtPrice.Text);
            var elkeszult = chkFinished.IsChecked ?? false;

            var ujkonyv = new Konyv(cim, szerzok, kiado, oldalszam, kategoriak, ar, elkeszult);
            konyvek.Add(ujkonyv);
            datagrid.Items.Refresh();
            datagrid.ItemsSource = konyvek;
        }
    }
}