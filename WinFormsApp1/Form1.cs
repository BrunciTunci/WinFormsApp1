using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        double ukupniIznos = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void DodajStavku(string nazivArtikla, double cijenaArtikla)
        {
            lstRacun.Items.Add(nazivArtikla + " - " + cijenaArtikla.ToString("0.00") + " €");

            ukupniIznos += cijenaArtikla;

            lblUkupno.Text = "Ukupno: " + ukupniIznos.ToString("0.00") + " €";
        }


        // --- GUMBI ZA PIĆA I HRANU ---
        private void btnKava_Click(object sender, EventArgs e)
        {
            DodajStavku("Kava", 1.50);
        }

        private void btnSok_Click(object sender, EventArgs e)
        {
            DodajStavku("Sok", 2.20);
        }

        private void btnPivo_Click(object sender, EventArgs e)
        {
            DodajStavku("Pivo", 2.80);
        }

        private void btnVoda_Click(object sender, EventArgs e)
        {
            DodajStavku("Voda", 1.20);
        }

        private void btnPizza_Click(object sender, EventArgs e)
        {
            DodajStavku("Pizza", 8.00);
        }

        private void btnCevapi_Click(object sender, EventArgs e)
        {
            DodajStavku("Čevapi", 7.50);
        }

        private void btnVratina_Click(object sender, EventArgs e)
        {
            DodajStavku("Vratina", 8.50);
        }

        private void btnBiftek_Click(object sender, EventArgs e)
        {
            DodajStavku("Biftek", 18.00);
        }


        private void btnNoviRacun_Click(object sender, EventArgs e)
        {
            lstRacun.Items.Clear();

            ukupniIznos = 0;

            lblUkupno.Text = "Ukupno: 0.00 €";
        }

        private void btnNaplati_Click(object sender, EventArgs e)
        {
            if (lstRacun.Items.Count == 0)
            {
                MessageBox.Show("Račun je prazan! Dodajte artikle.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string putanjaDesktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                string imeDatoteke = "Racun_" + DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss") + ".txt";

                string punaPutanja = System.IO.Path.Combine(putanjaDesktop, imeDatoteke);

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(punaPutanja))
                {
                    sw.WriteLine("=================================");
                    sw.WriteLine("          RESTORAN BRUKI          ");
                    sw.WriteLine("=================================");
                    sw.WriteLine("Datum i vrijeme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                    sw.WriteLine("---------------------------------");

                    // Petlja koja prolazi kroz sve stavke na ekranu i zapisuje ih u txt
                    foreach (var artikl in lstRacun.Items)
                    {
                        sw.WriteLine(artikl.ToString());
                    }

                    sw.WriteLine("---------------------------------");
                    sw.WriteLine("UKUPNO ZA PLATITI:   " + ukupniIznos.ToString("0.00") + " €");
                    sw.WriteLine("=================================");
                    sw.WriteLine("        Hvala na posjeti!        ");
                }

                MessageBox.Show("Uspješno naplaćeno: " + ukupniIznos.ToString("0.00") + " €\n\nVaš račun je isprintan na Desktop!", "Ispis računa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri isprintu računa: " + ex.Message, "Greška");
            }

            btnNoviRacun_Click(sender, e);
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (lstRacun.SelectedIndex != -1)
            {
                string odabranaStavka = lstRacun.SelectedItem.ToString();

                try
                {
                    string[] dijelovi = odabranaStavka.Split('-');
                    string cijenaTekst = dijelovi[1].Replace("€", "").Trim();
                    double cijenaZaOduzeti = Convert.ToDouble(cijenaTekst);

                    ukupniIznos -= cijenaZaOduzeti;
                    lblUkupno.Text = "Ukupno: " + ukupniIznos.ToString("0.00") + " €";

                    lstRacun.Items.RemoveAt(lstRacun.SelectedIndex);
                }
                catch
                {
                    MessageBox.Show("Greška pri brisanju stavke.");
                }
            }
            else
            {
                MessageBox.Show("Molim Vas, prvo kliknite na stavku koju želite obrisati!", "Uputa");
            }
        }

        private void Jelovnik_Enter(object sender, EventArgs e)
        {

        }
    }
}