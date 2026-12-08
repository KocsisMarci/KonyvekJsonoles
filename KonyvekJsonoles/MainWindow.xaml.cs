using System.Runtime.InteropServices.ObjectiveC;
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
using System.Text.Encodings.Web;
namespace KonyvekJsonoles
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary
    /// 
    public class Konyv {
      

        public string cim { get; set; }
        public List<string> szerzok { get; set; }

        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }

        public bool elkeszult { get; set; }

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

    };

    public class Kiado {
        

        public string nev { get; set; }

        public int kiadas_ev { get; set; }

        public string orszag { get; set; }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }


        public override string ToString() {
            return "A kiadó neve: " + nev +  ", kiadási éve: " + kiadas_ev + " országa: " + orszag ;
        }
    };

    public class Konyvtar {
        public List<Konyv> konyvek;

        public Konyvtar(List<Konyv>konyvek) {
            this.konyvek = konyvek;
        }
    };


    public partial class MainWindow : Window
    {

        
        public MainWindow()
        {
            InitializeComponent();
        }

        List<Konyv> konyvek;

        Konyvtar konyvtar;
        private void listazas(object sender, RoutedEventArgs e) {
            string json = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(json);
            konyvtar = new Konyvtar(konyvek);
            dataGrid.ItemsSource = konyvtar.konyvek;

        }

        private void jsonbeIras(object sender, RoutedEventArgs e) {
            var options = new JsonSerializerOptions {
                WriteIndented=true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string fajlba = JsonSerializer.Serialize<List<Konyv>>(konyvtar.konyvek);
            File.WriteAllText("konyvek.json", fajlba);
        }    

        private void hozzaad(object sender, RoutedEventArgs e) {
            Kiado kiado = new Kiado(kiadoNev.Text, int.Parse(kiadasEv.Text), kiadoOrszag.Text);

            List<string> szerzok = szerzo.Text.Split(',').ToList();
            List<string> kategoriak = kategoria.Text.Split(',').ToList();
            Konyv konyv = new Konyv(cim.Text, szerzok, kiado, int.Parse(oldalszam.Text), kategoriak, int.Parse(ar.Text), (bool)elkeszultE.IsChecked);

            konyvtar.konyvek.Add(konyv);

            dataGrid.Items.Refresh();
            jsonbeIras(sender, e);

        }


        private void torol(object sender, RoutedEventArgs e) {

            if (dataGrid.SelectedItem is Konyv) {
                Konyv torlendo = (Konyv)dataGrid.SelectedItem;
                konyvtar.konyvek.Remove(torlendo);

                dataGrid.Items.Refresh();
                jsonbeIras(sender, e);

            }
        }


        private void kivalasztottValtva(object sender, RoutedEventArgs e) {
            if (dataGrid.SelectedItem is Konyv) {
                Konyv kivalasztott = (Konyv)dataGrid.SelectedItem;
                cim.Text=kivalasztott.cim;

                szerzo.Text=string.Join(",", kivalasztott.szerzok);
                kiadoNev.Text=kivalasztott.kiado.nev;
                kiadasEv.Text=kivalasztott.kiado.kiadas_ev.ToString();

                kiadoOrszag.Text=kivalasztott.kiado.orszag;

                oldalszam.Text=kivalasztott.oldalszam.ToString();

                kategoria.Text=string.Join(",", kivalasztott.kategoriak);

                ar.Text=kivalasztott.ar.ToString();

                elkeszultE.IsChecked=kivalasztott.elkeszult;

             
            }
        }


        private void modosit(object sender, RoutedEventArgs e) {
            if (dataGrid.SelectedItem is not null) {
                torol(sender, e);
                hozzaad(sender, e);

            }

            else
            {
                MessageBox.Show("Először ki kell választani egy könyvet", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        
        
        
        
        }

    }
}