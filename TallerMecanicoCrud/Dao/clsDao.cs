using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TallerMecanicoCrud.Clases;

namespace TallerMecanicoCrud.Dao
{
    internal class clsDao
    {
        Conexion.Conexion con = new Conexion.Conexion();
        /// <summary>
        /// Metodo que inserta una nueva refaccion en la base de datos
        /// </summary>
        /// <param name="refa"> Objeto de tipo clsRefaccion </param>
        /// <returns>retorna true si se inserto una fila, de lo contrario retorna false</returns>
        public bool InsertarRefaccion(clsRefacciones refa)
        {
            string consulta = "insert into refacciones values (@codigo, @nombre, @marca, @precio, @stocka, @stockm, @proveedor)";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(consulta, connection);
                cmd.Parameters.AddWithValue("@codigo", refa.codigoRefaccion);
                cmd.Parameters.AddWithValue("@nombre", refa.nombre);
                cmd.Parameters.AddWithValue("@marca", refa.marca);
                cmd.Parameters.AddWithValue("@precio", refa.precioUnitario);
                cmd.Parameters.AddWithValue("@stocka", refa.stockActual);
                cmd.Parameters.AddWithValue("@stockm", refa.stockMinimo);
                cmd.Parameters.AddWithValue("@proveedor", refa.proveedor);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        /// <summary>
        /// Consulta todas las refacciones de la base de datos
        /// </summary>
        /// <returns>Retorna un DateTable con la lista de todas las refacciones</returns>
        public DataTable ConsultarRefacciones()
        {
            string consulta = "select * from refacciones";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(consulta, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        /// <summary>
        /// Elimina una refaccion de la base de datos basandose en el codigo de la refaccion.
        /// </summary>
        /// <param name="codigo">Codigo unico de la refaccion a eliminar </param>
        /// <returns>Retorna true si se logro eliminar la refaccion</returns>
        public bool EliminarRefaccion(string codigo)
        {
            string consulta = "delete from refacciones where codigoRefaccion = @codigo";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(consulta, connection);
                cmd.Parameters.AddWithValue("@codigo", codigo);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        /// <summary>
        /// Modifica una refaccion de la base de datos, se puede modificar todo menos el codigo de la refaccion.
        /// </summary>
        /// <param name="refa"> Objeto de tipo clsRefaccion</param>
        /// <returns>Retorna true si la refaccion fue modificada exitosamente</returns>
        public bool ModificarRefaccion(clsRefacciones refa)
        {
            string consulta = "update refacciones set nombre=@nombre, marca=@marca, precioUnitario=@precio, " +
                           "stockActual=@stocka, stockMinimo=@stockm, proveedor=@proveedor where codigoRefaccion=@codigo";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(consulta, connection);
                cmd.Parameters.AddWithValue("@nombre", refa.nombre);
                cmd.Parameters.AddWithValue("@marca", refa.marca);
                cmd.Parameters.AddWithValue("@precio", refa.precioUnitario);
                cmd.Parameters.AddWithValue("@stocka", refa.stockActual);
                cmd.Parameters.AddWithValue("@stockm", refa.stockMinimo);
                cmd.Parameters.AddWithValue("@proveedor", refa.proveedor);
                cmd.Parameters.AddWithValue("@codigo", refa.codigoRefaccion);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        /// <summary>
        /// Inserta un nuevo servicio en la base de datos.
        /// </summary>
        /// <param name="servicio"> Objeto de tipo clsServicio</param>
        /// <returns> Retorna true si el servicio fue insertado correctamente.</returns>
        public bool InsertarServicio(clsServicios servicio)
        {
            string consulta = "insert into servicios values (@clave, @nombre, @descripcion, @costo, @tiempo)";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(consulta, connection);
                cmd.Parameters.AddWithValue("@clave", servicio.claveServicio);
                cmd.Parameters.AddWithValue("@nombre", servicio.nombreServicio);
                cmd.Parameters.AddWithValue("@descripcion", servicio.descripcion);
                cmd.Parameters.AddWithValue("@costo", servicio.costoBase);
                cmd.Parameters.AddWithValue("@tiempo", servicio.tiempoEstimadoHoras);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        /// <summary>
        /// Devuelve una lista de todos los servicios registrados en la base de datos.
        /// </summary>
        /// <returns>Retorna un DateTable con todos los servicios en la base de datos</returns>
        public DataTable ConsultarServicios()
        {
            string consulta = "select * from servicios";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(consulta, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }

        }
        /// <summary>
        /// Elimina un servicio de la base de datos basandose en la clave del servicio.
        /// </summary>
        /// <param name="clave"> Clave unica del servicio a eliminar</param>
        /// <returns>Retorna true si el servicio fue eliminado exitosamente.</returns>
        public bool EliminarServicio(string clave)
        {
            string consulta = "delete from servicios where claveServicio = @clave";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(consulta, connection);
                cmd.Parameters.AddWithValue("@clave", clave);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        /// <summary>
        /// Modifica un servicio de la base de datos, se puede modificar todo menos la clave del servicio.
        /// </summary>
        /// <param name="servicio"> Objeto de tipo clsServicio</param>
        /// <returns>Retorna true si el servicio fue modificado correctamente</returns>
        public bool ModificarServicio(clsServicios servicio)
        {
            string consulta = "update servicios set nombreServicio=@nombre, descripcion=@descripcion, costoBase=@costo, " +
                           "tiempoEstimadoHoras=@tiempo where claveServicio=@clave";
            using (MySqlConnection connection = con.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(consulta, connection);
                cmd.Parameters.AddWithValue("@nombre", servicio.nombreServicio);
                cmd.Parameters.AddWithValue("@descripcion", servicio.descripcion);
                cmd.Parameters.AddWithValue("@costo", servicio.costoBase);
                cmd.Parameters.AddWithValue("@tiempo", servicio.tiempoEstimadoHoras);
                cmd.Parameters.AddWithValue("@clave", servicio.claveServicio);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
