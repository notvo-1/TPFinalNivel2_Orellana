using Conecction;
using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class CategoriaService
    {

        private string _conectionString = "server=NOTVOS\\SQLEXPRESS; database=CATALOGO_DB; integrated security=true";
        public List<Categoria> listar()
        {
            List<Categoria> categorias = new List<Categoria>();
            string query = "SELECT ISNULL(Id, 0) as Id, ISNULL(Descripcion, 'S/D') as Descripcion FROM CATEGORIAS;";
            DataAccess datos = new DataAccess(_conectionString);
            try
            {
                datos.setearConsulta(query);
                datos.ejecutarLectura();

                int idxId = datos.Lector.GetOrdinal("Id");
                int idxDes = datos.Lector.GetOrdinal("Descripcion");

                while (datos.Lector.Read())
                {
                    Categoria aux = new Categoria();

                    aux.Id = datos.Lector.IsDBNull(idxId) ? 0 : datos.Lector.GetInt32(idxId);
                    aux.Descripcion = datos.Lector.IsDBNull(idxDes) ? "" : datos.Lector.GetString(idxDes);

                    categorias.Add(aux);

                }

                return categorias;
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
