using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegExpert
{
    public partial class frmSettings : Form
    {
        public frmSettings()
        {
            InitializeComponent();

            txtForeColour.Text = Properties.Settings.Default.HighlightColour.ToString();
            txtTextColour.Text = Properties.Settings.Default.TextColour.ToString();
        }

        private void btnSetForeColour_Click(object sender, EventArgs e)
        {
            DialogResult result = colourPicker.ShowDialog(this);

            if(result == DialogResult.OK)
            {
                txtForeColour.Text = colourPicker.Color.ToString();

                Properties.Settings.Default.HighlightColour = colourPicker.Color;
            }
        }

        private void btnSetTextColour_Click(object sender, EventArgs e)
        {
            DialogResult result = colourPicker.ShowDialog(this);

            if (result == DialogResult.OK)
            {
                txtTextColour.Text = colourPicker.Color.ToString();

                Properties.Settings.Default.TextColour = colourPicker.Color;
            }
        }

        private void frmSettings_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.Save();
        }
    }
}
