using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Presentacion
{
    public partial class VentanaAgregarModificar : Form
    {
        private Articulo _articulo = null;
        private MarcaService _marcaService;
        private CategoriaService _categoriaService;
        private ArticuloService _articuloService;
        public VentanaAgregarModificar()
        {
            InitializeComponent();
            this._articuloService = new ArticuloService();
            this._categoriaService = new CategoriaService();
            this._marcaService = new MarcaService();
            asignarEventoCuadros();
        }

        public VentanaAgregarModificar(Articulo articulo)
        {
            InitializeComponent();
            this._articuloService = new ArticuloService();
            this._categoriaService = new CategoriaService();
            this._marcaService = new MarcaService();
            this._articulo = articulo;
            btnAceptar.Text = "Modificar";
            Text = "Modificar Articulo";
            asignarEventoCuadros();
        }
        private void asignarEventoCuadros()
        {
            List<TextBox> cuadros = new List<TextBox> { txbCodigo, txbNombre, txbPrecio, txbDescripcion };
            foreach (var item in cuadros)
            {
                item.TextChanged += txbGenerico_TextChanged;
            }
        }
        private void VentanaAgregarModificar_Load(object sender, EventArgs e)
        {

            try
            {
                List<Marca> marcas = _marcaService.listar();
                List<Categoria> categorias = _categoriaService.listar();
                if (marcas.Count > 0)
                {
                    cbMarca.DataSource = marcas;
                    cbMarca.ValueMember = "Id";
                    cbMarca.DisplayMember = "Descripcion";
                }

                if (categorias.Count > 0)
                {
                    cbCategoria.DataSource = categorias;
                    cbCategoria.ValueMember = "Id";
                    cbCategoria.DisplayMember = "Descripcion";
                }

                if (_articulo != null)
                {
                    txbCodigo.Text = _articulo.Codigo;
                    txbNombre.Text = _articulo.Nombre;
                    txbDescripcion.Text = _articulo.Descripcion;
                    txbUrl.Text = _articulo.ImagenUrl;
                    txbPrecio.Text = _articulo.Precio.ToString();
                    if (_articulo.Marca != null)
                    {
                        cbMarca.SelectedValue = _articulo.Marca.Id;
                    }
                    if (_articulo.Categoria != null)
                    {
                        cbCategoria.SelectedValue = _articulo.Categoria.Id;
                    }

                    cargarImagen(_articulo.ImagenUrl);
                }
                else
                {
                    cbMarca.SelectedIndex = -1;
                    cbCategoria.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al cargar el articulo " + ex.ToString());
            }
        }

        private void txbUrl_Leave(object sender, EventArgs e)
        {
            string url = txbUrl.Text;
            cargarImagen(url);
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
                pbAgregar.LoadAsync(urlImagen);
            }
            catch (Exception ex)
            {
                mostrarImagenDefault();
                MessageBox.Show("Problema para carga la imagen" + ex.ToString());
            }
        }

        private void mostrarImagenDefault()
        {
            pbAgregar.LoadAsync("https://media.istockphoto.com/id/1147544807/vector/thumbnail-image-vector-graphic.jpg?s=612x612&w=0&k=20&c=rnCKVbdxqkjlcs3xH87-9gocETqpspHFXu5dIGB4wuM=");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (_articulo == null)
            {
                _articulo = new Articulo();
            }

            try
            {
                if (!configurarArticulo())
                    return;
                if (_articulo.Id != 0)
                {
                    _articuloService.modificar(_articulo);
                    MessageBox.Show("Articulo modificado con exito");
                    Close();
                }
                else
                {
                    _articuloService.agregar(_articulo);
                    MessageBox.Show("Articulo agregado con exito");
                    Close();
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al cargar el articulo "+ ex.ToString());
            }
        }

        private bool configurarArticulo()
        {
            if (!validarCampos())
                return false;
            
            _articulo.Codigo = txbCodigo.Text;
            _articulo.Nombre = txbNombre.Text;
            _articulo.Descripcion = txbDescripcion.Text;
            _articulo.ImagenUrl = txbUrl.Text;
            if (txbPrecio.Text == "")
            {
                txbPrecio.Text = "0";
            }
            if (decimal.TryParse(txbPrecio.Text, out decimal precio))
            {
                _articulo.Precio = precio;
            }

            _articulo.Marca = agregarMarca();
            _articulo.Categoria = agregarCategoria();

            return true;
        }

        private bool validarCampos()
        {
            if (cbMarca.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una Marca");
                return false;
            }

            if (cbCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una Categoria");
                return false;
            }
            if (marcarVacios())
            {
                return false;
            }



            return true;
        }

        private bool marcarVacios()
        {
            List<TextBox> cuadros = new List<TextBox>();
            cuadros.Add(txbCodigo);
            cuadros.Add(txbNombre);
            cuadros.Add(txbDescripcion);
            cuadros.Add(txbPrecio);
            int count = 0;
            foreach (TextBox item in cuadros)
            {
                if (string.IsNullOrWhiteSpace(item.Text))
                {
                    item.BackColor = Color.Red;
                    count += 1;
                }
                else
                {
                    item.BackColor = default;
                }
            }
            if (count > 0)
            {
                MessageBox.Show("Complete los Campos necesarios");
                return true;
            }
            return false;
        }

        private Categoria agregarCategoria()
        {
            Categoria categoria;
            try
            {
                categoria = (Categoria)cbCategoria.SelectedItem;
                return categoria;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private Marca agregarMarca()
        {
            Marca marca;
            try
            {
                marca = (Marca)cbMarca.SelectedItem;
                return marca;
            }
            catch (Exception ex )
            {

                throw ex;
            }
        }


        private void txbPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != '\b' && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ','  && ((TextBox)sender).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txbGenerico_TextChanged(object sender, EventArgs e)
        {
            ((TextBox)sender).BackColor = SystemColors.Window;
        }
    }
}
