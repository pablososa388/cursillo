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
    public partial class FrmAltaPokemon : Form
    {

        private Pokemon pokemon = null;
        public FrmAltaPokemon()
        {
            InitializeComponent();
        }
        public FrmAltaPokemon(Pokemon pokkemon)
        {
            InitializeComponent();
            this.pokemon = pokkemon;
            Text = "Modificar Pokemon";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            PokemonNegocio negocio = new PokemonNegocio();


            try
            {   if (pokemon == null)
                    pokemon = new Pokemon();
                pokemon.Numero = int.Parse(txtNro.Text);
                pokemon.Nombre = txtName.Text;
                pokemon.Descripcion = txtDescript.Text;
                pokemon.UrlImagen = txtImg.Text;
                pokemon.Tipo = (Elemento)CBXtipo.SelectedItem;
                pokemon.Debilidad = (Elemento)CBXdebilidad.SelectedItem;


                if (pokemon.Id != 0)
                {
                    negocio.modificar(pokemon);
                    MessageBox.Show("Modificado exitosamente");

                }
                else
                {
                    negocio.Agregar(pokemon);
                    MessageBox.Show("Agregado correctamente");

                }

                Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void FrmAltaPokemon_Load(object sender, EventArgs e)
        {
            ElementoNegocio elementoNegocio = new ElementoNegocio();
            try
            {
                CBXtipo.DataSource = elementoNegocio.listar();
                CBXtipo.ValueMember = "Id";
                CBXtipo.DisplayMember = "Descripcion";

                CBXdebilidad.DataSource = elementoNegocio.listar();
                CBXdebilidad.ValueMember = "Id";
                CBXdebilidad.DisplayMember = "Descripcion";

                if (pokemon != null) //si pokemon no es nulo tengo q precargar
                {
                    txtNro.Text = pokemon.Numero.ToString();
                    txtName.Text = pokemon.Nombre;
                    txtDescript.Text = pokemon.Descripcion;
                    txtImg.Text = pokemon.UrlImagen;
                    cargarImg(pokemon.UrlImagen);
                    CBXtipo.SelectedValue = pokemon.Tipo.Id;
                    CBXdebilidad.SelectedValue = pokemon.Tipo.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString()); 
            }
        }

        private void txtImg_Leave(object sender, EventArgs e)
        {
            cargarImg(txtImg.Text);
        }


        private void cargarImg(string imagen)
        {
            try
            {
                ptbxPokemon.Load(imagen);
            }
            catch (Exception ex)
            {

                ptbxPokemon.Load("https://media.istockphoto.com/id/1980276924/vector/no-photo-thumbnail-graphic-element-no-found-or-available-image-in-the-gallery-or-album-flat.jpg?s=612x612&w=0&k=20&c=ZBE3NqfzIeHGDPkyvulUw14SaWfDj2rZtyiKv3toItk=");
            }
        }



    }



}
