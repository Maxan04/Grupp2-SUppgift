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
    public partial class frmNyaLag : Form
    {
        public frmNyaLag()
        {
            InitializeComponent();
        }

        private void frmNyaLag_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'lagDBDataSet.tblLag' table. You can move, or remove it, as needed.
            this.tblLagTableAdapter.Fill(this.lagDBDataSet.tblLag);
            // TODO: This line of code loads data into the 'lagDBDataSet.tblSport' table. You can move, or remove it, as needed.
            this.tblSportTableAdapter.Fill(this.lagDBDataSet.tblSport);

        }

        
        private void btnClose_Click(object sender, EventArgs e)
        {
            frmStart Start = new frmStart();
            Start.Show();
            this.Close();
        }

        private void btnSpara_Click(object sender, EventArgs e)
        {
            this.tblLagTableAdapter.Update(this.lagDBDataSet.tblLag);
            this.tblSportTableAdapter.Update(this.lagDBDataSet.tblSport);
        }
    }
}
