using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using ClinicaTurnos.Dominio;

namespace ClinicaTurnos.Negocio.Datos
{
    internal class PacienteDatos
    {
        private readonly string cadenaConexion = ConfigurationManager.ConnectionStrings["ClinicaTurnos"].ConnectionString;

        public List<Paciente> Listar()
        {
            List<Paciente> pacientes = new List<Paciente>();

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand("SELECT Id, Dni, Nombre, Apellido, FechaNacimiento, Telefono, Email, Direccion, Activo FROM dbo.Pacientes ORDER BY Apellido, Nombre, Id", conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Paciente paciente = new Paciente
                        {
                            Id = (int)lector["Id"],
                            Dni = (string)lector["Dni"],
                            Nombre = (string)lector["Nombre"],
                            Apellido = (string)lector["Apellido"],
                            FechaNacimiento = (DateTime)lector["FechaNacimiento"],
                            Telefono = (string)lector["Telefono"],
                            Email = (string)lector["Email"],
                            Direccion = (string)lector["Direccion"],
                            Activo = (bool)lector["Activo"]
                        };
                        pacientes.Add(paciente);
                    }
                }
            }

            return pacientes;
        }

        public void Agregar(Paciente paciente)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand("INSERT INTO dbo.Pacientes (Dni, Nombre, Apellido, FechaNacimiento, Telefono, Email, Direccion) OUTPUT INSERTED.Id VALUES (@Dni, @Nombre, @Apellido, @FechaNacimiento, @Telefono, @Email, @Direccion)", conexion))
            {
                comando.Parameters.Add("@Dni", SqlDbType.NVarChar, 20).Value = paciente.Dni;
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = paciente.Nombre;
                comando.Parameters.Add("@Apellido", SqlDbType.NVarChar, 80).Value = paciente.Apellido;
                comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = paciente.FechaNacimiento.Date;
                comando.Parameters.Add("@Telefono", SqlDbType.NVarChar, 30).Value = paciente.Telefono;
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = paciente.Email;
                comando.Parameters.Add("@Direccion", SqlDbType.NVarChar, 250).Value = paciente.Direccion;
                conexion.Open();
                paciente.Id = (int)comando.ExecuteScalar();
            }
        }

        public Paciente Obtener(int id)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand("SELECT Id, Dni, Nombre, Apellido, FechaNacimiento, Telefono, Email, Direccion, Activo FROM dbo.Pacientes WHERE Id = @Id", conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read()) return null;
                    return new Paciente
                    {
                        Id = (int)lector["Id"],
                        Dni = (string)lector["Dni"],
                        Nombre = (string)lector["Nombre"],
                        Apellido = (string)lector["Apellido"],
                        FechaNacimiento = (DateTime)lector["FechaNacimiento"],
                        Telefono = (string)lector["Telefono"],
                        Email = (string)lector["Email"],
                        Direccion = (string)lector["Direccion"],
                        Activo = (bool)lector["Activo"]
                    };
                }
            }
        }

        public void Modificar(Paciente paciente)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand("UPDATE dbo.Pacientes SET Dni = @Dni, Nombre = @Nombre, Apellido = @Apellido, FechaNacimiento = @FechaNacimiento, Telefono = @Telefono, Email = @Email, Direccion = @Direccion WHERE Id = @Id", conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = paciente.Id;
                comando.Parameters.Add("@Dni", SqlDbType.NVarChar, 20).Value = paciente.Dni;
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = paciente.Nombre;
                comando.Parameters.Add("@Apellido", SqlDbType.NVarChar, 80).Value = paciente.Apellido;
                comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = paciente.FechaNacimiento.Date;
                comando.Parameters.Add("@Telefono", SqlDbType.NVarChar, 30).Value = paciente.Telefono;
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = paciente.Email;
                comando.Parameters.Add("@Direccion", SqlDbType.NVarChar, 250).Value = paciente.Direccion;
                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("El paciente ya no existe. Volvé al listado.");
            }
        }

        public void CambiarEstado(int id, bool activo)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand("UPDATE dbo.Pacientes SET Activo = @Activo WHERE Id = @Id", conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("El paciente ya no existe.");
            }
        }

        public bool ExisteDni(string dni, int idExcluir)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand("SELECT COUNT(*) FROM dbo.Pacientes WHERE Dni = @Dni AND Id <> @Id", conexion))
            {
                comando.Parameters.Add("@Dni", SqlDbType.NVarChar, 20).Value = dni;
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = idExcluir;
                conexion.Open();
                return (int)comando.ExecuteScalar() > 0;
            }
        }
    }
}
