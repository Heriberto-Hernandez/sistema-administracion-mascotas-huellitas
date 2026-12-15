using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using veterinaria.Models;

namespace veterinaria.Datos
{
    public class PropietarioDAO : Conexion.Conexion
    {
        public List<Models.Propietario> ListarPropietarios()
        {
            List<Models.Propietario> listaPropietarios = new List<Models.Propietario>();
            string query = "SELECT * FROM propietario";
            using (MySqlConnection conn = obtenerConexion())
            {
                // Implementation for listing propietarios
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    Models.Propietario propietario = new Models.Propietario();
                    propietario.idPropietario = Convert.ToInt32(row["id_propietario"]);
                    propietario.nombre = row["nombre"].ToString();
                    propietario.email = row["email"].ToString();
                    propietario.direccion = row["direccion"].ToString();
                    propietario.telefono = row["telefono"].ToString();
                    listaPropietarios.Add(propietario);
                }
                return listaPropietarios;
            }
        }
        public void AgregarPropietario(Models.Propietario propietario)
        {
            string query = "INSERT INTO propietario (nombre, telefono, email, direccion) VALUES (@nombre, @telefono, @email, @direccion)";
            using (MySqlConnection conn = obtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", propietario.nombre);
                cmd.Parameters.AddWithValue("@telefono", propietario.telefono);
                cmd.Parameters.AddWithValue("@email", propietario.email);
                cmd.Parameters.AddWithValue("@direccion", propietario.direccion);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void ActualizarPropietario(Models.Propietario propietario)
        {
            string query = "UPDATE propietario SET nombre = @nombre, telefono = @telefono, email = @email, direccion = @direccion WHERE id_propietario = @id_propietario";
            using (MySqlConnection conn = obtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", propietario.nombre);
                cmd.Parameters.AddWithValue("@telefono", propietario.telefono);
                cmd.Parameters.AddWithValue("@email", propietario.email);
                cmd.Parameters.AddWithValue("@direccion", propietario.direccion);
                cmd.Parameters.AddWithValue("@id_propietario", propietario.idPropietario);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void EliminarPropietario(int idPropietario)
        {
            string query = "DELETE FROM propietario WHERE id_propietario = @id_propietario";
            using (MySqlConnection conn = obtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_propietario", idPropietario);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
