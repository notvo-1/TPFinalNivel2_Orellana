using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Form1 : Form
    {
        private List<Articulo> _articulos = null;
        private List<Marca> _marcas = null;
        private List<Categoria> _categorias = null;
        private ArticuloService _service;
        public Form1()
        {
            InitializeComponent();
            _service = new ArticuloService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cargarArticulos();
            cbCampo.Items.Add("Codigo");
            cbCampo.Items.Add("Nombre");
            cbCampo.Items.Add("Marca");
            cbCampo.Items.Add("Categoria");
            cbCampo.Items.Add("Precio");

        }

        private void cargarArticulos()
        {
            try
            {
                _articulos = _service.listar();
                if (_articulos?.Count > 0)
                {
                    showGreed(_articulos);
                }
                else
                {
                    mostrarImagenDefault();
                }
                dgvPrincipal.Rows[0].Selected = true;
            }
            catch (Exception ex)
            {

                MessageBox.Show("Problemas al cargar los datos" + ex.ToString());
            }
        }

        private void mostrarImagenDefault()
        {
            pbPrincipal.LoadAsync("https://media.istockphoto.com/id/1147544807/vector/thumbnail-image-vector-graphic.jpg?s=612x612&w=0&k=20&c=rnCKVbdxqkjlcs3xH87-9gocETqpspHFXu5dIGB4wuM=");
        }

        private void showGreed(List<Articulo> articulos)
        {
            dgvPrincipal.DataSource = null;
            dgvPrincipal.DataSource = articulos;
            dgvPrincipal.Columns["Id"].Visible = false;
            dgvPrincipal.Columns["ImagenUrl"].Visible = false;
            dgvPrincipal.Columns["Precio"].DefaultCellStyle.Format = "C";
        }

        private void dgvPrincipal_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPrincipal.Rows.Count == 0 || dgvPrincipal.CurrentRow == null)
            {
                return;
            }
            else if (dgvPrincipal.CurrentRow.DataBoundItem is Articulo articulo)
            {
                string urlImagen = articulo.ImagenUrl;
                cargarImagen(urlImagen);
            }
        }

        private void cargarImagen(string urlImagen)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(urlImagen))
                {
                    mostrarImagenDefault();
                    return;
                }
                pbPrincipal.LoadAsync(urlImagen);
            }
            catch (Exception ex)
            {
                mostrarImagenDefault();
                MessageBox.Show("Problema para carga la imagen" + ex.ToString());
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            VentanaAgregarModificar ventana = new VentanaAgregarModificar();
            ventana.ShowDialog();
            cargarArticulos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (articuloNull())
                return;

            Articulo articulo = (Articulo)dgvPrincipal.CurrentRow.DataBoundItem;
            VentanaAgregarModificar ventana = new VentanaAgregarModificar(articulo);
            ventana.ShowDialog();
            cargarArticulos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (articuloNull())
                return;
            Articulo articuloEliminar = (Articulo)dgvPrincipal.CurrentRow.DataBoundItem;
            DialogResult resultado = MessageBox.Show("Seguro que quiere borrar el articulo " + articuloEliminar.Nombre + "?", "Eliminando!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            try
            {
                if (resultado == DialogResult.Yes)
                {
                    _service.eliminar(articuloEliminar);
                    MessageBox.Show($"El articulo {articuloEliminar.Nombre} ah sido eliminado", "Eliminado!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                cargarArticulos();
            }
            catch (Exception ex)
            {

                MessageBox.Show("No se pudo eliminar el Articulo" + ex.Message);
            }


        }
        private bool articuloNull()
        {
            if (dgvPrincipal.CurrentRow == null)
            {
                lblNotificacion.Text = "¡Seleccione un articulo!";
                lblNotificacion.Visible = true;
                return true;
            }
            lblNotificacion.Visible = false;
            return false;
        }

        private void btnAvanzado_Click(object sender, EventArgs e)
        {
            if (validarFiltro())
                return;
            string tipo;
            if (cbCampo.Text == "Codigo" || cbCampo.Text == "Nombre" || cbCampo.Text == "Marca" || cbCampo.Text == "Categoria")
            {
                tipo = "Texto";
            }
            else
            {
                tipo = "Numero";
            }
            string campo = cbCampo.Text;
            string criterio = cbCriterio.Text;
            string filtro = tbFiltro.Text;

            try
            {
                _articulos = _service.busquedaAvanzada(tipo, campo, criterio, filtro);

                if (_articulos.Count > 0)
                {
                    showGreed(_articulos);
                }
                else
                {
                    MessageBox.Show("No se encontro ningun resultado para la busqueda", "Atencion!", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    dgvPrincipal.DataSource = null;
                    mostrarImagenDefault();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Erro al buscar " + ex.ToString());
            }
        }

        private bool validarFiltro()
        {
            if (cbCampo.SelectedIndex < 0)
            {
                lblBuscar.Text = "Seleccione un campo para buscar.";
                lblBuscar.Visible = true;
                return true;
            }
            if (cbCriterio.SelectedIndex < 0)
            {
                lblBuscar.Text = "Seleccione un Criterio para buscar.";
                lblBuscar.Visible = true;
                return true;
            }
            if (string.IsNullOrEmpty(tbFiltro.Text))
            {
                lblBuscar.Text = "Ingrese un valor para buscar";
                lblBuscar.Visible = true;
                return true;
            }
            lblBuscar.Visible = false;
            return false;
        }

        private void cbCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFiltro.Text = "";
            if (cbCampo.Text == "Codigo")
            {
                cbCriterio.Items.Clear();
                cbCriterio.Items.Add("Contenga");
                cbCriterio.SelectedIndex = 0;
            }
            else if (cbCampo.Text == "Nombre" || cbCampo.Text == "Marca" || cbCampo.Text == "Categoria")
            {
                cbCriterio.Items.Clear();
                cbCriterio.Items.Add("Comience con");
                cbCriterio.Items.Add("Termine con");
                cbCriterio.Items.Add("Contenga");
                cbCriterio.SelectedIndex = 0;
            }
            else
            {
                cbCriterio.Items.Clear();
                cbCriterio.Items.Add("Mayor a");
                cbCriterio.Items.Add("Menor a");
                cbCriterio.Items.Add("Igual a");
                cbCriterio.SelectedIndex = 0;
            }
        }

        private void tbFiltro_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbCampo.Text == "Precio")
            {
                if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != '\b')
                {
                    e.Handled = true;
                }
            }
        }

        private void btnBorrarFiltro_Click(object sender, EventArgs e)
        {
            cbCampo.SelectedIndex = -1;
            cbCriterio.SelectedIndex = -1;
            tbFiltro.Text = "";
            cargarArticulos();
        }

        private void dgvPrincipal_DoubleClick(object sender, EventArgs e)
        {
            Articulo seleccion = (Articulo)dgvPrincipal.CurrentRow.DataBoundItem;
            DetalleProducto ventana = new DetalleProducto(seleccion);
            ventana.ShowDialog();
            cargarArticulos();
        }
    }
}
