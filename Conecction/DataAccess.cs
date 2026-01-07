using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conecction
{
    public class DataAccess
    {
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;
        public SqlDataReader Lector { get { return lector; } }

        public DataAccess(string conectionString)
        {
            this.conexion = new SqlConnection(conectionString);
            this.comando = new SqlCommand();
        }

        public void setearConsulta(string consulta)
        {
            this.comando.CommandType = System.Data.CommandType.Text;
            this.comando.CommandText = consulta;
        }

        public void ejecutarLectura()
        {
            this.comando.Connection = conexion;
            try
            {
                this.conexion.Open();
                this.lector = this.comando.ExecuteReader();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void ejecutarAccion()
        {
            this.comando.Connection = conexion;
            try
            {
                this.conexion.Open();
                this.comando.ExecuteNonQuery();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void cerrarConexion()
        {
            this.conexion.Close();

        }

        public void setearParametros(string nombre, object valor)
        {
            this.comando.Parameters.AddWithValue(nombre, valor);
        }


    }
}
