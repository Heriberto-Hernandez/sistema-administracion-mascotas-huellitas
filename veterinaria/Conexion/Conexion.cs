using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace veterinaria.Conexion
{
    public class Conexion
    {
        private string cadenaConexion { get; }
        
        public Conexion()
        {
            cadenaConexion = "server=localhost;port=3306;database=sistema_veterinaria;user=root;password=;";
        }
        public virtual MySqlConnection obtenerConexion() { 
            return new MySqlConnection(cadenaConexion);
        }
    }
}
