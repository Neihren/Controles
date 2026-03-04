using _01_CL_Achat;
using _01_CL_Api_Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_WF_Validation
{
    public partial class FormListe : Form
    {
        private List<Achat>? achats;
        public FormListe()
        {
            achats = new();
            InitializeComponent();
        }

        public async void Form_Load(object sender, EventArgs args)
        {
            achats = await ApiClient.GetAchatsAsync();

            bindingSource1.DataSource = achats;

            dataGridView1.DataSource = bindingSource1;


        }
    }
}
