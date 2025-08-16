using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp14
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string name=textBox1.Text.Trim();
            string mothertounge = "";
            List<string> knownloangauges = new List<string>();

            if (radioButton1.Checked)
                mothertounge = "Telugu";
            else if (radioButton2.Checked)
                mothertounge = "Hindi";
            else if (radioButton3.Checked)
                mothertounge = "English";
            else
                mothertounge = "Not  selected";

            if (checkBox1.Checked)
                knownloangauges.Add("Telug");
            if (checkBox2.Checked)
                knownloangauges.Add("English");
            if (checkBox3.Checked)
                knownloangauges.Add("Tamil");

            string result=$"Name:{name}\n Mother Tonguke :{mothertounge}\n knownlangaues:{string.Join(",",knownloangauges)}";
            lblMesg.Text    = result ;
            ;
        }
    }
}
