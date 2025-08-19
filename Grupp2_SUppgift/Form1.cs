using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grupp2_SUppgift
{
    public partial class frmStart : Form
    {
        public frmStart()
        {
            InitializeComponent();
        }

        private void frmStart_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'lagDBDataSet.tblLag' table. You can move, or remove it, as needed.
            this.tblLagTableAdapter.Fill(this.lagDBDataSet.tblLag);
            // TODO: This line of code loads data into the 'lagDBDataSet.tblSport' table. You can move, or remove it, as needed.
            this.tblSportTableAdapter.Fill(this.lagDBDataSet.tblSport);

        }

        private void btnAvsluta_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRensa_Click(object sender, EventArgs e)
        {
            txtLag1.Clear();
            txtLag2.Clear();
            txtLag3.Clear();
            txtLag4.Clear();
        }

        private void cmbSport_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtLag1.Clear();
            txtLag2.Clear();
            txtLag3.Clear();
            txtLag4.Clear();
        }

        private void btnNyLag_Click(object sender, EventArgs e)
        {
            frmNyaLag nyaLag = new frmNyaLag();

            //Visa det nya formuläret
            nyaLag.Show();
            this.Hide();
        }

        private void dgvLag_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string lagnamn = dgvLag.Rows[e.RowIndex].Cells[0].Value.ToString();

                //Fyll nästa tomma TextBox
                if (string.IsNullOrEmpty(txtLag1.Text) && txtLag2.Text != lagnamn && txtLag3.Text != lagnamn && txtLag4.Text != lagnamn)
                {
                    txtLag1.Text = lagnamn;
                }
                else if (string.IsNullOrEmpty(txtLag2.Text) && txtLag1.Text != lagnamn && txtLag3.Text != lagnamn && txtLag4.Text != lagnamn)
                {
                    txtLag2.Text = lagnamn;
                }
                else if (string.IsNullOrEmpty(txtLag3.Text) && txtLag1.Text != lagnamn && txtLag2.Text != lagnamn && txtLag4.Text != lagnamn)
                {
                    txtLag3.Text = lagnamn;
                }
                else if (string.IsNullOrEmpty(txtLag4.Text) && txtLag1.Text != lagnamn && txtLag2.Text != lagnamn && txtLag3.Text != lagnamn)
                {
                    txtLag4.Text = lagnamn;
                }
                else
                {
                    MessageBox.Show("Välj 4 olika lag eller du har redan 4 lag");
                }
            }
        }

        private void btnSkapaSpelschemaTabell_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLag1.Text) ||  string.IsNullOrEmpty(txtLag2.Text) || string.IsNullOrEmpty(txtLag3.Text) || string.IsNullOrEmpty(txtLag4.Text))
            {
                MessageBox.Show("Du måste välja 4 lag först");
                return;
            }

            //Hämtar lag från textboxar
            string[] lagLista = new string[4] { txtLag1.Text, txtLag2.Text, txtLag3.Text, txtLag4.Text};

            //Sportval från cmbSport
            string sport = cmbSport.Text.Trim();

            //Rensa gamla rader
            dgvSpelschema.Rows.Clear();
            dgvTabell.Rows.Clear();

            //Skapa statistik-array
            LagStatistik[] statistikLista = new LagStatistik[lagLista.Length];
            for (int i = 0; i < lagLista.Length; i++)
            {
                statistikLista[i] = new LagStatistik { LagNamn = lagLista[i] };
            }

            //Skapa matcher (enkelmöte)
            for (int i = 0; i < lagLista.Length; i++)
            {
                for (int j = i + 1; j < lagLista.Length; j++)
                {
                    string hemmalag = lagLista[i];
                    string bortalag = lagLista[j];

                    int malH = GenereraMal(sport);
                    int malB = GenereraMal(sport);

                    //Lägger till i dgvSpelschema
                    dgvSpelschema.Rows.Add(hemmalag, bortalag, malH, malB);

                    UppdateraStatistik(statistikLista, hemmalag, bortalag, malH, malB);
                }
            }

            //Sortera tabellen (poäng, målskillnad, gjorda mål)
            statistikLista = statistikLista.OrderByDescending(l => l.Poang).ThenByDescending(l  => l.MalSkillnad).ThenByDescending(l => l.GjordaMal).ToArray();
            
            //Visa i dgvTabell
            foreach (var lag in statistikLista)
            {
                dgvTabell.Rows.Add(lag.LagNamn, lag.Spelade, lag.Vinst, lag.Ovagjort, lag.Forlust, lag.GjordaMal, lag.InslapptaMal, lag.Poang);
            }
        }

        public Random random = new Random();

        public int GenereraMal(string sport)
        {
            if (string.IsNullOrWhiteSpace(sport))
            {
                return 0;
            }

            sport = sport.Trim().ToLower();

            if (sport.Contains("hockey"))
            {
                return random.Next(0, 7);   // Ishockey
            }
            else if (sport.Contains("fotboll"))
            {
                return random.Next(0, 4);   // Fotboll
            }
            else if (sport.Contains("basket"))
            {
                return random.Next(50, 121); // Basket
            }
            else
            {
                return 0;
            }
        }

        public void UppdateraStatistik(LagStatistik[] lista, string hemmalag, string bortalag, int malH, int malB)
        {
            LagStatistik hem = lista.First(l => l.LagNamn == hemmalag);
            LagStatistik bor = lista.First(l => l.LagNamn == bortalag);

            //Spelade matcher
            hem.Spelade++;
            bor.Spelade++;

            //Mål
            hem.GjordaMal += malH;
            hem.InslapptaMal += malB;
            bor.GjordaMal += malB;
            bor.InslapptaMal += malH;

            //Resultat och poäng
            if (malH > malB)
            {
                hem.Vinst++;
                bor.Forlust++;
            }
            else if (malH < malB)
            {
                hem.Forlust++;
                bor.Vinst++;
            }
            else
            {
                hem.Ovagjort++;
                bor.Ovagjort++;
            }
        }
    }

    public class LagStatistik
    {
        public string LagNamn { get; set; }
        public int Spelade { get; set; } // Spelade matcher
        public int Vinst { get; set; }
        public int Ovagjort { get; set; } 
        public int Forlust { get; set; } 
        public int GjordaMal { get; set; }
        public int InslapptaMal { get; set; }
        public int Poang => Vinst * 3 + Ovagjort; 
        public int MalSkillnad => GjordaMal - InslapptaMal; 
    }
}
