using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace TallerMecanicoCrud.Conexion
{
    internal class Conexion
    {
        public MySqlConnection Conectar()
        {
            string cadenaConexion = "server=localhost; database=tallerMecanico; Uid=ErikAdmin; pwd=Erik12345678"; //Cambiar segun usuario de linux
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            try
            {
                conexion.Open();
                Console.WriteLine("Conexión exitosa a la base de datos.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Error al conectar a la base de datos: " + ex.Message);
            }
            return conexion;
        }
    }
}
