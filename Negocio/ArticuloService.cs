using Conecction;
using Dominio;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ArticuloService
    {
        private string _conectionString = "server=NOTVOS\\SQLEXPRESS; database=CATALOGO_DB; integrated security=true";
        private MarcaService _marcaService = new MarcaService();
        private CategoriaService _categoriaService = new CategoriaService();

        public void agregar(Articulo articulo)
        {
            DataAccess datos = new DataAccess(_conectionString);
            string query = "INSERT INTO ARTICULOS (Codigo, Nombre, Descripcion, IdMarca, IdCategoria, ImagenUrl, Precio) VALUES (@codigo, @nombre, @descripcion, @idMarca, @idCategoria, @url, @precio);";

            try
            {
                datos.setearConsulta(query);
                datos.setearParametros("@codigo", articulo.Codigo);
                datos.setearParametros("@nombre", articulo.Nombre);
                datos.setearParametros("@descripcion", articulo.Descripcion);
                datos.setearParametros("@idMarca", articulo.Marca.Id);
                datos.setearParametros("@idCategoria", articulo.Categoria.Id);
                datos.setearParametros("@url", articulo.ImagenUrl);
                datos.setearParametros("@precio", articulo.Precio);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public List<Articulo> busquedaAvanzada(string tipo, string campo, string criterio, string filtro)
        {
            List<Marca> marcas = _marcaService.listar();
            List<Categoria> categorias = _categoriaService.listar();
            DataAccess datos = new DataAccess(_conectionString);
            List<Articulo> articulos = new List<Articulo>();
            string parametro = "";
            string prefijo = "";
            try
            {
                switch (tipo)
                {
                    case "Texto":

                        if (campo == "Marca")
                        {
                            campo = "m.Descripcion";
                        }
                        else if (campo == "Categoria")
                        {
                            campo = "c.Descripcion";
                        }

                        if (criterio == "Comience con")
                        {
                            filtro = filtro + "%";
                        }
                        else if (criterio == "Termine con")
                        {
                            filtro = "%" + filtro;
                        }
                        else if (criterio == "Contenga")
                        {
                            filtro = "%" + filtro + "%";
                        }

                        parametro = campo + " LIKE @Filtro";
                        break;


                    case "Numero":
                        if (criterio == "Mayor a")
                        {
                            prefijo = ">";
                        }
                        else if (criterio == "Menor a")
                        {
                            prefijo = "<";
                        }
                        else
                        {
                            prefijo = "=";
                        }

                        parametro = $"{campo} {prefijo} @Filtro";
                        break;

                    
                    default:
                        filtro = "%%";
                        parametro = $"Nombre LIKE @Filtro";
                        break;
                }
                string query = "SELECT ISNULL(a.Id, 0) as Id, ISNULL(a.Codigo, 0) as Codigo, ISNULL(a.Nombre, 'S/N') as Nombre, ISNULL(a.Descripcion,'S/D' ) as Descripcion, ISNULL(m.Id, 0) as IdMarca, ISNULL(m.Descripcion, 'S/D') as Marca, ISNULL(c.Id, 0) as IdCategoria, ISNULL(c.Descripcion, '') as Categoria, ISNULL(a.ImagenUrl, 'S/D') as UrlImagen, ISNULL(a.Precio, 0) as Precio FROM ARTICULOS as a JOIN CATEGORIAS as c ON a.IdCategoria = c.Id JOIN MARCAS as m ON a.IdMarca = m.Id WHERE " + parametro + " ORDER BY Id";
                datos.setearConsulta(query);
                datos.setearParametros("@Filtro", filtro);
                datos.ejecutarLectura();

                articulos = mapearArticulos(datos, marcas, categorias);

                return articulos;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void eliminar(Articulo articuloEliminar)
        {
            DataAccess datos = new DataAccess(_conectionString);
            string query = "DELETE FROM Articulos WHERE Id = @id;";
            try
            {
                datos.setearConsulta(query);
                datos.setearParametros("@id", articuloEliminar.Id);
                datos.ejecutarAccion();
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public List<Articulo> listar()
        {
            List<Marca> marcas = _marcaService.listar();
            List<Categoria> categorias = _categoriaService.listar();
            List<Articulo> articulos = new List<Articulo>();
            string query = "SELECT ISNULL(a.Id, 0) as Id, ISNULL(a.Codigo, 0) as Codigo, ISNULL(a.Nombre, 'S/N') as Nombre, ISNULL(a.Descripcion,'S/D' ) as Descripcion, ISNULL(m.Id, 0) as IdMarca, ISNULL(c.Id, 0) as IdCategoria, ISNULL(a.ImagenUrl, 'S/D') as UrlImagen, ISNULL(a.Precio, 0) as Precio FROM ARTICULOS as a JOIN CATEGORIAS as c ON a.IdCategoria = c.Id JOIN MARCAS as m ON a.IdMarca = m.Id ";
            DataAccess datos = new DataAccess(_conectionString);
            try
            {
                datos.setearConsulta(query);
                datos.ejecutarLectura();
                articulos = mapearArticulos(datos, marcas, categorias);
                return articulos;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        private List<Articulo> mapearArticulos(DataAccess datos, List<Marca> marcas, List<Categoria> categorias)
        {
            List<Articulo> articulos = new List<Articulo>();
            // creo las listas de las marcas y cateogrias para no crear una para cada articulo



            int idxId = datos.Lector.GetOrdinal("Id");
            int idxCodigo = datos.Lector.GetOrdinal("Codigo");
            int idxNombre = datos.Lector.GetOrdinal("Nombre");
            int idxDescripcion = datos.Lector.GetOrdinal("Descripcion");
            int idxIdMarca = datos.Lector.GetOrdinal("IdMarca");
            int idxIdCategoria = datos.Lector.GetOrdinal("IdCategoria");
            int idxUrl = datos.Lector.GetOrdinal("UrlImagen");
            int idxPrecio = datos.Lector.GetOrdinal("Precio");



            while (datos.Lector.Read())
            {
                Articulo aux = new Articulo();

                aux.Id = datos.Lector.IsDBNull(idxId) ? 0 : datos.Lector.GetInt32(idxId);
                aux.Codigo = datos.Lector.IsDBNull(idxCodigo) ? "" : datos.Lector.GetString(idxCodigo);
                aux.Nombre = datos.Lector.IsDBNull(idxNombre) ? "" : datos.Lector.GetString(idxNombre);
                aux.Descripcion = datos.Lector.IsDBNull(idxDescripcion) ? "" : datos.Lector.GetString(idxDescripcion);
                int idMarca = datos.Lector.IsDBNull(idxIdMarca) ? 0 : datos.Lector.GetInt32(idxIdMarca);
                aux.Marca = marcas.Find(c => c.Id == idMarca);
                int idCatalogo = datos.Lector.IsDBNull(idxIdCategoria) ? 0 : datos.Lector.GetInt32(idxIdCategoria);
                aux.Categoria = categorias.Find(c => c.Id == idCatalogo);
                aux.ImagenUrl = datos.Lector.IsDBNull(idxUrl) ? "" : datos.Lector.GetString(idxUrl);
                aux.Precio = datos.Lector.IsDBNull(idxPrecio) ? 0 : datos.Lector.GetDecimal(idxPrecio);

                articulos.Add(aux);
            }

            return articulos;
        }

        public void modificar(Articulo articulo)
        {
            DataAccess datos = new DataAccess(_conectionString);
            string query = "UPDATE ARTICULOS SET Codigo = @codigo, Nombre = @nombre, Descripcion = @descripcion, IdMarca = @idMarca, IdCategoria = @idCategoria, ImagenUrl = @url, Precio = @precio Where id = @id;";

            try
            {
                datos.setearConsulta(query);
                datos.setearParametros("@id", articulo.Id);
                datos.setearParametros("@codigo", articulo.Codigo);
                datos.setearParametros("@nombre", articulo.Nombre);
                datos.setearParametros("@descripcion", articulo.Descripcion);
                datos.setearParametros("@idMarca", articulo.Marca.Id);
                datos.setearParametros("@idCategoria", articulo.Categoria.Id);
                datos.setearParametros("@url", articulo.ImagenUrl);
                datos.setearParametros("@precio", articulo.Precio);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}
