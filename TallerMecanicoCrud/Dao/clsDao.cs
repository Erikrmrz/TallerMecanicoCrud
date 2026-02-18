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
