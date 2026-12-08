using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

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
        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize<List<Konyv>>(konyvek, options);
            File.WriteAllText("konyvek.json", fajlba);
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
            var elkeszult = chkFinished.IsChecked.Value;

            var ujkonyv = new Konyv(cim, szerzok, kiado, oldalszam, kategoriak, ar, elkeszult);
            konyvek.Add(ujkonyv);
            datagrid.Items.Refresh();
            datagrid.ItemsSource = konyvek;
            jsonkiiras();
        }

        private void btnUpd_Click(object sender, RoutedEventArgs e)
        {
            if(datagrid.SelectedItem is Konyv selectedKonyv)
            {
                selectedKonyv.cim = txtTitle.Text;
                selectedKonyv.szerzok = txtAuthors.Text.Split(',').Select(s => s.Trim()).ToList();
                selectedKonyv.kiado.nev = txtPublisher.Text;
                selectedKonyv.kiado.kiadas_ev = int.Parse(txtPublishYear.Text);
                selectedKonyv.kiado.orszag = txtCountry.Text;
                selectedKonyv.oldalszam = int.Parse(txtPages.Text);
                selectedKonyv.kategoriak = txtCategories.Text.Split(',').Select(s => s.Trim()).ToList();
                selectedKonyv.ar = int.Parse(txtPrice.Text);
                selectedKonyv.elkeszult = chkFinished.IsChecked.Value;
                datagrid.Items.Refresh();
                jsonkiiras();
            }
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            if(datagrid.SelectedItem is Konyv selectedKonyv)
            {
                konyvek.Remove(selectedKonyv);
                datagrid.Items.Refresh();
                jsonkiiras();
            }
        }
    }
}