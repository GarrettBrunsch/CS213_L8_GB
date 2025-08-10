// Garrett Brunsch
// Lab #8 - Gui Translator

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LatinTranslator
{
    public partial class frmTranslator : Form
    {
        public frmTranslator()
        {
            InitializeComponent();
        }

        private void btnSinister_Click(object sender, EventArgs e)
        {
            HideAllTranslations();
            lblSinisterTranslation.Visible = true;
        }

        private void btnDexter_Click(object sender, EventArgs e)
        {
            HideAllTranslations();
            lblDexterTranslation.Visible = true;
        }

        private void btnMedium_Click(object sender, EventArgs e)
        {
            HideAllTranslations();
            lblMediumTranslation.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblSinisterTranslation_Click(object sender, EventArgs e)
        {

        }

        private void HideAllTranslations()
        {
            lblSinisterTranslation.Visible = false;
            lblDexterTranslation.Visible = false;
            lblMediumTranslation.Visible = false;
        }

        private void frmTranslator_Load(object sender, EventArgs e)
        {

        }

        private void lblMediumTranslation_Click(object sender, EventArgs e)
        {

        }

        private void lblEnglish_Click(object sender, EventArgs e)
        {

        }
    }
}