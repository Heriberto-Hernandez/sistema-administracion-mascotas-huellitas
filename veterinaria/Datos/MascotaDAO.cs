using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using veterinaria.Models;

namespace veterinaria.Data
{
    public class MascotaDAO : Conexion.Conexion
    {
        public List<Mascota> ListarMascotas()
        {
            List<Mascota> listaMascotas = new List<Mascota>();
            string query = "SELECT * FROM mascota";

            using (MySqlConnection conn = this.obtenerConexion())
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    Mascota mascota = new Mascota();

                    mascota.id = row["id"] != DBNull.Value
                        ? Convert.ToInt32(row["id"])
                        : 0;

                    mascota.idPropietario = row["id_propietario"] != DBNull.Value
                        ? Convert.ToInt32(row["id_propietario"])
                        : 0;

                    mascota.idEspecie = row["id_especie"] != DBNull.Value
                        ? Convert.ToInt32(row["id_especie"])
                        : 0;

                    mascota.nombre = row["nombre"] != DBNull.Value
                        ? row["nombre"].ToString() ?? string.Empty
                        : string.Empty;

                    mascota.raza = row["raza"] != DBNull.Value
                        ? row["raza"].ToString() ?? string.Empty
                        : string.Empty;

                    if (row["fecha_nacimiento"] != DBNull.Value)
                    {
                        DateTime fechaDt = Convert.ToDateTime(row["fecha_nacimiento"]);
                        mascota.fechaNacimiento = DateOnly.FromDateTime(fechaDt);
                    }
                    else
                    {
                        mascota.fechaNacimiento = default;
                    }

                    if (row["sexo"] != DBNull.Value)
                    {
                        string sexoTexto = (row["sexo"].ToString() ?? string.Empty).Trim();
                        if (Enum.TryParse<SexoMascota>(sexoTexto, true, out SexoMascota sexoEnum))
                        {
                            mascota.sexo = sexoEnum;
                        }
                        else
                        {
                            mascota.sexo = SexoMascota.Macho;
                        }
                    }
                    else
                    {
                        mascota.sexo = SexoMascota.Macho;
                    }

                    mascota.peso = row["peso"] != DBNull.Value
                        ? Convert.ToSingle(row["peso"])
                        : 0f;

                    listaMascotas.Add(mascota);
                }
            }

            return listaMascotas;
        }
    }
}