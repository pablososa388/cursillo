using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using negocio;

namespace ADO.Net_ejemplo_conexionDB
{
    public partial class ventana2 : Form
    {
        public ventana2()
        {
            InitializeComponent();
        }
        private List<Elemento> ListaElementos;

        private void ventana2_Load(object sender, EventArgs e)
        {
            ElementoNegocio negocio = new ElementoNegocio();
            ListaElementos = negocio.listar();
            dgvPokeprueba.DataSource = ListaElementos;

        }
    }
}
