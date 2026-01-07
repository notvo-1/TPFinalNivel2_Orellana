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

namespace Presentacion
{
    public partial class DetalleProducto : Form
    {
        Articulo _articulo;
        ArticuloService _service;
        MarcaService _marcaService;
        CategoriaService _categoriaService;
        public DetalleProducto(Articulo articulo)
        {
            InitializeComponent();
            _articulo = articulo;
            _service = new ArticuloService();
            _marcaService = new MarcaService();
            _categoriaService = new CategoriaService();
        }

        private void DetalleProducto_Load(object sender, EventArgs e)
        {
            List<Marca> marcas = _marcaService.listar();
            List<Categoria> categorias = _categoriaService.listar();

            try
            {

                if (_articulo != null)
                {
                    lblVerCodigo.Text = _articulo.Codigo;
                    lblVerNombre.Text = _articulo.Nombre;
                    lblVerDesc.Text = _articulo.Descripcion;
                    if (!string.IsNullOrWhiteSpace(_articulo.ImagenUrl))
                    {
                        cargarImagen(_articulo.ImagenUrl);
                    }
                    lblVerPrecio.Text = _articulo.Precio.ToString("C");
                    if (_articulo.Marca != null)
                    {
                        lvlVerMarca.Text = _articulo.Marca.Descripcion;
                    }
                    if (_articulo.Categoria != null)
                    {
                        lblVerCategoria.Text = _articulo.Categoria.Descripcion;
                    }

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error inesperado " + ex.ToString());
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
                pbDetalle.LoadAsync(urlImagen);
            }
            catch (Exception ex)
            {
                mostrarImagenDefault();
                MessageBox.Show("Problema para carga la imagen" + ex.ToString());
            }
        }
        private void mostrarImagenDefault()
        {
            pbDetalle.LoadAsync("https://media.istockphoto.com/id/1147544807/vector/thumbnail-image-vector-graphic.jpg?s=612x612&w=0&k=20&c=rnCKVbdxqkjlcs3xH87-9gocETqpspHFXu5dIGB4wuM=");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_articulo.ImagenUrl))
            {
                Clipboard.SetText(_articulo.ImagenUrl);
                MessageBox.Show("Link copiado al portapapeles!");
            }
        }
    }
}
