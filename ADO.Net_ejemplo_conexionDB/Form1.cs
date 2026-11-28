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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private List<Pokemon> listaPokemon;

        private void dgbPokemons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cargar();
            cboxCampo.Items.Add("Número");
            cboxCampo.Items.Add("Nombre");
            cboxCampo.Items.Add("Descripción");
        }
            

        private void dgbPokemons_SelectionChanged(object sender, EventArgs e)
        {
            if (dgbPokemons.CurrentRow != null)
            {
                Pokemon pokeimagen = (Pokemon)dgbPokemons.CurrentRow.DataBoundItem; //casteo explicito con el (Pokemon), igual q con el string antes
                cargarImg(pokeimagen.UrlImagen);
            }
                
        }
        
        private void cargarImg(string imagen)
        {
            try
            {
                PBoxPokemon.Load(imagen);
            }
            catch (Exception ex)
            {

                PBoxPokemon.Load("https://media.istockphoto.com/id/1980276924/vector/no-photo-thumbnail-graphic-element-no-found-or-available-image-in-the-gallery-or-album-flat.jpg?s=612x612&w=0&k=20&c=ZBE3NqfzIeHGDPkyvulUw14SaWfDj2rZtyiKv3toItk=");
            }
        }

        private void cargar()
        {
            PokemonNegocio negocio = new PokemonNegocio();
            try
            {
                listaPokemon = negocio.listar();
                dgbPokemons.DataSource = listaPokemon;
               
                ocultarColumnas();
                cargarImg(listaPokemon[0].UrlImagen);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }
        private void ocultarColumnas()
        {
            dgbPokemons.Columns["UrlImagen"].Visible = false;//oculto la columna de url
            dgbPokemons.Columns["Id"].Visible = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmAltaPokemon alta = new FrmAltaPokemon();
            alta.ShowDialog();
            cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Pokemon seleccionado;
            seleccionado = (Pokemon)dgbPokemons.CurrentRow.DataBoundItem;
            FrmAltaPokemon modificar = new FrmAltaPokemon(seleccionado);//duplique el construcctor de frmAltaPokemon pasandole por param un obj pokemon
            modificar.ShowDialog();
            cargar();
        }

        private void btnEliminarFisico_Click(object sender, EventArgs e)
        {

            eliminar();
        }

        private void btnElimLogico_Click(object sender, EventArgs e)
        {
            eliminar(true);
        }

        private void eliminar(bool logico = false)
        {
            PokemonNegocio negocio = new PokemonNegocio();
            Pokemon seleccionado;
            try
            {
                DialogResult respuesta = MessageBox.Show("¿Seguro que querés eliminar?", "Eliminando...", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (respuesta == DialogResult.Yes)
                {
                    seleccionado = (Pokemon)dgbPokemons.CurrentRow.DataBoundItem;
                    if (logico)
                        negocio.eliminarLogico(seleccionado.Id);
                    else
                        negocio.eliminar(seleccionado.Id);
                    cargar();

                }

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            PokemonNegocio negocio = new PokemonNegocio();
            string campo = cboxCampo.SelectedItem.ToString();
            string criterio = cboxCampo.SelectedItem.ToString();
            string filtro = txtFiltroAvanzado.Text;
            dgbPokemons.DataSource = negocio.filtrar(campo, criterio, filtro);
            try
            {

            }
            catch (Exception ex)
            {

                MessageBox.Show(ToString());
            }
        }

        private void txtFiltro_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            //este filtro sirve usandolo instanciado acá, no consultando directo a la DB pq consumiría mucho.
            List<Pokemon> listaFiltrada;
            string filtrado = txtFiltro.Text;

            if (filtrado.Length>=2)
            {
                listaFiltrada = listaPokemon.FindAll(x => x.Nombre.ToUpper().Contains(filtrado.ToUpper()) || x.Tipo.Descripcion.ToUpper().Contains(filtrado.ToUpper()));

            }
            else
            {
                listaFiltrada = listaPokemon;

            }
            dgbPokemons.DataSource = null;
            dgbPokemons.DataSource = listaFiltrada;
            ocultarColumnas();
        }

        private void cboxCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opt = cboxCampo.SelectedItem.ToString();

            if (opt== "Número")
            {
                cboxCriterio.Items.Clear();
                cboxCriterio.Items.Add("Mayor a ");
                cboxCriterio.Items.Add("Menor a ");
                cboxCriterio.Items.Add("Igual a ");
            }
            else
            {
                cboxCriterio.Items.Clear();
                cboxCriterio.Items.Add("Comienza con ");
                cboxCriterio.Items.Add("Termina con ");
                cboxCriterio.Items.Add("Contiene ");
            }
        }
    }
   
    
}
