using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using ClinicaTurnos.Dominio;

namespace ClinicaTurnos.Negocio.Datos
{
    internal class UsuarioDatos
    {
        private const int IteracionesClave = 600000;

        private readonly string cadenaConexion = ConfigurationManager.ConnectionStrings["ClinicaTurnos"].ConnectionString;

        public List<Usuario> ListarRecepcionistas()
        {
            List<Usuario> usuarios = new List<Usuario>();
            const string consulta = @"SELECT Id, NombreUsuario, Nombre, Apellido, Email, Perfil, Activo
                                     FROM dbo.Usuarios
                                     WHERE Perfil = @Perfil
                                     ORDER BY Activo DESC, Apellido, Nombre, Id";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        usuarios.Add(new Usuario
                        {
                            Id = (int)lector["Id"],
                            NombreUsuario = (string)lector["NombreUsuario"],
                            Nombre = (string)lector["Nombre"],
                            Apellido = (string)lector["Apellido"],
                            Email = (string)lector["Email"],
                            Perfil = (PerfilUsuario)Convert.ToInt32(lector["Perfil"]),
                            Activo = (bool)lector["Activo"]
                        });
                    }
                }
            }
            return usuarios;
        }

        public Usuario ObtenerRecepcionista(int id)
        {
            const string consulta = @"SELECT Id, NombreUsuario, Nombre, Apellido, Email, Perfil, Activo
                                     FROM dbo.Usuarios
                                     WHERE Id = @Id AND Perfil = @Perfil";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                        return null;
                    return new Usuario
                    {
                        Id = (int)lector["Id"],
                        NombreUsuario = (string)lector["NombreUsuario"],
                        Nombre = (string)lector["Nombre"],
                        Apellido = (string)lector["Apellido"],
                        Email = (string)lector["Email"],
                        Perfil = (PerfilUsuario)Convert.ToInt32(lector["Perfil"]),
                        Activo = (bool)lector["Activo"]
                    };
                }
            }
        }

        public Usuario ObtenerCuenta(Usuario solicitante, int id, PerfilUsuario perfil)
        {
            const string consulta = @"SELECT u.Id, u.NombreUsuario, COALESCE(m.Nombre, u.Nombre) AS Nombre,
                                            COALESCE(m.Apellido, u.Apellido) AS Apellido, COALESCE(m.Email, u.Email) AS Email,
                                            u.Perfil, u.Activo, m.Id AS MedicoId
                                     FROM dbo.Usuarios u
                                     LEFT JOIN dbo.Medicos m ON m.UsuarioId = u.Id
                                     WHERE u.Perfil = @Perfil
                                       AND EXISTS (SELECT 1 FROM dbo.Usuarios s
                                                   WHERE s.Id = @Solicitante AND s.Perfil = @PerfilSolicitante AND s.Activo = 1)
                                       AND ((@Perfil = @PerfilRecepcionista AND u.Id = @Id) OR
                                            (@Perfil = @PerfilMedico AND m.Id = @Id))";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Solicitante", SqlDbType.Int).Value = solicitante.Id;
                comando.Parameters.Add("@PerfilSolicitante", SqlDbType.TinyInt).Value = (byte)solicitante.Perfil;
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)perfil;
                comando.Parameters.Add("@PerfilRecepcionista", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                comando.Parameters.Add("@PerfilMedico", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Medico;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                        return null;
                    return new Usuario
                    {
                        Id = (int)lector["Id"],
                        NombreUsuario = (string)lector["NombreUsuario"],
                        Nombre = (string)lector["Nombre"],
                        Apellido = (string)lector["Apellido"],
                        Email = (string)lector["Email"],
                        Perfil = (PerfilUsuario)Convert.ToInt32(lector["Perfil"]),
                        MedicoId = lector["MedicoId"] == DBNull.Value ? (int?)null : (int)lector["MedicoId"],
                        Activo = (bool)lector["Activo"]
                    };
                }
            }
        }

        public void ModificarRecepcionista(Usuario usuario)
        {
            const string consulta = @"UPDATE dbo.Usuarios
                                     SET NombreUsuario = @NombreUsuario, Nombre = @Nombre,
                                         Apellido = @Apellido, Email = @Email
                                     WHERE Id = @Id AND Perfil = @Perfil";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = usuario.Id;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                comando.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 50).Value = usuario.NombreUsuario;
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = usuario.Nombre;
                comando.Parameters.Add("@Apellido", SqlDbType.NVarChar, 80).Value = usuario.Apellido;
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = usuario.Email;
                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("La cuenta de recepción ya no existe.");
            }
        }

        public void CambiarEstadoRecepcionista(int id, bool activo)
        {
            const string consulta = @"UPDATE dbo.Usuarios SET Activo = @Activo
                                     WHERE Id = @Id AND Perfil = @Perfil";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("La cuenta de recepción ya no existe.");
            }
        }

        public Usuario Autenticar(string identificador, string clave)
        {
            const string consulta = @"SELECT u.Id, u.NombreUsuario, COALESCE(m.Nombre, u.Nombre) AS Nombre,
                                            COALESCE(m.Apellido, u.Apellido) AS Apellido, COALESCE(m.Email, u.Email) AS Email,
                                            u.Perfil, u.Activo, u.ClaveHash, u.ClaveSalt, u.ClaveIteraciones, m.Id AS MedicoId
                                     FROM dbo.Usuarios u LEFT JOIN dbo.Medicos m ON m.UsuarioId = u.Id AND m.Activo = 1
                                     WHERE u.Activo = 1 AND
                                         ((u.Perfil = @Medico AND m.CorreoIngreso = @Identificador)
                                          OR (u.Perfil <> @Medico AND u.NombreUsuario = @Identificador))";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Identificador", SqlDbType.NVarChar, 254).Value = identificador;
                comando.Parameters.Add("@Medico", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Medico;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    Usuario usuario = null;
                    while (lector.Read())
                    {
                        byte[] hashGuardado = (byte[])lector["ClaveHash"];
                        byte[] sal = (byte[])lector["ClaveSalt"];
                        int iteraciones = lector["ClaveIteraciones"] == DBNull.Value ? 0 : (int)lector["ClaveIteraciones"];
                        if (!Coinciden(hashGuardado, CalcularHash(clave, sal, iteraciones)))
                            continue;
                        if (usuario != null)
                            return null;

                        usuario = new Usuario
                        {
                            Id = (int)lector["Id"],
                            NombreUsuario = (string)lector["NombreUsuario"],
                            Nombre = (string)lector["Nombre"],
                            Apellido = (string)lector["Apellido"],
                            Email = (string)lector["Email"],
                            Perfil = (PerfilUsuario)Convert.ToInt32(lector["Perfil"]),
                            MedicoId = lector["MedicoId"] == DBNull.Value ? (int?)null : (int)lector["MedicoId"],
                            Activo = true
                        };
                    }
                    return usuario;
                }
            }
        }

        public byte[] ObtenerSalAdministrador(int id, string claveActual)
        {
            const string consulta = @"SELECT ClaveHash, ClaveSalt, ClaveIteraciones FROM dbo.Usuarios
                                      WHERE Id = @Id AND Perfil = @Perfil AND Activo = 1";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Administrador;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                        return null;

                    byte[] hash = (byte[])lector["ClaveHash"];
                    byte[] sal = (byte[])lector["ClaveSalt"];
                    int iteraciones = lector["ClaveIteraciones"] == DBNull.Value ? 0 : (int)lector["ClaveIteraciones"];
                    return Coinciden(hash, CalcularHash(claveActual, sal, iteraciones)) ? sal : null;
                }
            }
        }
        public bool CambiarClave(int usuarioId, PerfilUsuario perfil, string claveActual, string claveNueva)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (SqlTransaction transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    byte[] hashGuardado;
                    byte[] salGuardada;
                    int iteraciones;
                    const string consulta = @"SELECT u.ClaveHash, u.ClaveSalt, u.ClaveIteraciones
                                              FROM dbo.Usuarios u WITH (UPDLOCK, HOLDLOCK)
                                              WHERE u.Id = @Id AND u.Perfil = @Perfil AND u.Activo = 1
                                                AND ((@Perfil IN (@PerfilAdministrador, @PerfilRecepcionista)) OR
                                                     (@Perfil = @PerfilMedico AND EXISTS
                                                        (SELECT 1 FROM dbo.Medicos m WHERE m.UsuarioId = u.Id AND m.Activo = 1)))";
                    using (SqlCommand comando = new SqlCommand(consulta, conexion, transaccion))
                    {
                        comando.Parameters.Add("@Id", SqlDbType.Int).Value = usuarioId;
                        comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)perfil;
                        comando.Parameters.Add("@PerfilMedico", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Medico;
                        comando.Parameters.Add("@PerfilRecepcionista", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                        comando.Parameters.Add("@PerfilAdministrador", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Administrador;
                        using (SqlDataReader lector = comando.ExecuteReader())
                        {
                            if (!lector.Read())
                                return false;
                            hashGuardado = (byte[])lector["ClaveHash"];
                            salGuardada = (byte[])lector["ClaveSalt"];
                            iteraciones = lector["ClaveIteraciones"] == DBNull.Value ? 0 : (int)lector["ClaveIteraciones"];
                        }
                    }

                    if (!Coinciden(hashGuardado, CalcularHash(claveActual, salGuardada, iteraciones)))
                    {
                        transaccion.Rollback();
                        return false;
                    }

                    byte[] salNueva = new byte[16];
                    using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
                        generador.GetBytes(salNueva);

                    const string actualizar = @"UPDATE u
                                                SET ClaveHash = @Hash, ClaveSalt = @Salt, ClaveIteraciones = @Iteraciones
                                                FROM dbo.Usuarios u
                                                WHERE u.Id = @Id AND u.Perfil = @Perfil AND u.Activo = 1
                                                  AND ((@Perfil IN (@PerfilAdministrador, @PerfilRecepcionista)) OR
                                                       (@Perfil = @PerfilMedico AND EXISTS
                                                          (SELECT 1 FROM dbo.Medicos m WHERE m.UsuarioId = u.Id AND m.Activo = 1)))";
                    using (SqlCommand comando = new SqlCommand(actualizar, conexion, transaccion))
                    {
                        comando.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = CalcularHash(claveNueva, salNueva, IteracionesClave);
                        comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salNueva;
                        comando.Parameters.Add("@Iteraciones", SqlDbType.Int).Value = IteracionesClave;
                        comando.Parameters.Add("@Id", SqlDbType.Int).Value = usuarioId;
                        comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)perfil;
                        comando.Parameters.Add("@PerfilMedico", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Medico;
                        comando.Parameters.Add("@PerfilRecepcionista", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                        comando.Parameters.Add("@PerfilAdministrador", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Administrador;
                        if (comando.ExecuteNonQuery() != 1)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }

                    transaccion.Commit();
                    return true;
                }
            }
        }

        public bool RestablecerClave(Usuario solicitante, int id, PerfilUsuario perfil, string claveNueva)
        {
            byte[] sal = new byte[16];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
                generador.GetBytes(sal);

            string consulta = perfil == PerfilUsuario.Recepcionista
                ? @"UPDATE dbo.Usuarios
                    SET ClaveHash = @Hash, ClaveSalt = @Salt, ClaveIteraciones = @Iteraciones
                    WHERE Id = @Id AND Perfil = @Perfil
                      AND EXISTS (SELECT 1 FROM dbo.Usuarios s
                                  WHERE s.Id = @Solicitante AND s.Perfil = @PerfilSolicitante AND s.Activo = 1)"
                : @"UPDATE u
                    SET ClaveHash = @Hash, ClaveSalt = @Salt, ClaveIteraciones = @Iteraciones
                    FROM dbo.Usuarios u
                    INNER JOIN dbo.Medicos m ON m.UsuarioId = u.Id
                    WHERE m.Id = @Id AND u.Perfil = @Perfil
                      AND EXISTS (SELECT 1 FROM dbo.Usuarios s
                                  WHERE s.Id = @Solicitante AND s.Perfil = @PerfilSolicitante AND s.Activo = 1)";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Solicitante", SqlDbType.Int).Value = solicitante.Id;
                comando.Parameters.Add("@PerfilSolicitante", SqlDbType.TinyInt).Value = (byte)solicitante.Perfil;
                comando.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = CalcularHash(claveNueva, sal, IteracionesClave);
                comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = sal;
                comando.Parameters.Add("@Iteraciones", SqlDbType.Int).Value = IteracionesClave;
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)perfil;
                conexion.Open();
                return comando.ExecuteNonQuery() == 1;
            }
        }

        public bool RecuperarClaveAdministrador(int id, byte[] salAnterior, string claveNueva)
        {
            byte[] sal = new byte[16];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
                generador.GetBytes(sal);

            const string consulta = @"UPDATE dbo.Usuarios
                                      SET ClaveHash = @Hash, ClaveSalt = @Salt, ClaveIteraciones = @Iteraciones
                                      WHERE Id = @Id AND Perfil = @Perfil AND Activo = 1 AND ClaveSalt = @SalAnterior";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = CalcularHash(claveNueva, sal, IteracionesClave);
                comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = sal;
                comando.Parameters.Add("@Iteraciones", SqlDbType.Int).Value = IteracionesClave;
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Administrador;
                comando.Parameters.Add("@SalAnterior", SqlDbType.VarBinary, 16).Value = salAnterior;
                conexion.Open();
                return comando.ExecuteNonQuery() == 1;
            }
        }
        internal int CrearCuentaMedico(Medico medico, string clave, SqlConnection conexion, SqlTransaction transaccion)
        {
            byte[] sal = new byte[16];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
                generador.GetBytes(sal);
            const string consulta = @"INSERT INTO dbo.Usuarios (NombreUsuario, ClaveHash, ClaveSalt, ClaveIteraciones,
                                         Nombre, Apellido, Email, Perfil)
                                     OUTPUT INSERTED.Id
                                     VALUES (@Usuario, @Hash, @Salt, @Iteraciones, @Nombre, @Apellido, @Email, @Perfil)";
            using (SqlCommand comando = new SqlCommand(consulta, conexion, transaccion))
            {
                comando.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = "medico-" + Guid.NewGuid().ToString("N");
                comando.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = CalcularHash(clave, sal, IteracionesClave);
                comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = sal;
                comando.Parameters.Add("@Iteraciones", SqlDbType.Int).Value = IteracionesClave;
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = medico.Nombre;
                comando.Parameters.Add("@Apellido", SqlDbType.NVarChar, 80).Value = medico.Apellido;
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = medico.Email;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Medico;
                try
                {
                    return (int)comando.ExecuteScalar();
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new ArgumentException("Ya existe una cuenta con ese nombre de usuario.");
                }
            }
        }

        internal void CrearCuentaRecepcionista(Usuario usuario, string clave)
        {
            byte[] sal = new byte[16];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
                generador.GetBytes(sal);

            const string consulta = @"INSERT INTO dbo.Usuarios (NombreUsuario, ClaveHash, ClaveSalt, ClaveIteraciones,
                                         Nombre, Apellido, Email, Perfil)
                                     VALUES (@Usuario, @Hash, @Salt, @Iteraciones, @Nombre, @Apellido, @Email, @Perfil)";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = usuario.NombreUsuario;
                comando.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = CalcularHash(clave, sal, IteracionesClave);
                comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = sal;
                comando.Parameters.Add("@Iteraciones", SqlDbType.Int).Value = IteracionesClave;
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = usuario.Nombre;
                comando.Parameters.Add("@Apellido", SqlDbType.NVarChar, 80).Value = usuario.Apellido;
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = usuario.Email;
                comando.Parameters.Add("@Perfil", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        private byte[] CalcularHash(string clave, byte[] sal, int iteraciones)
        {
            if (iteraciones > 0)
            {
                using (Rfc2898DeriveBytes derivador = new Rfc2898DeriveBytes(clave, sal, iteraciones, HashAlgorithmName.SHA256))
                    return derivador.GetBytes(32);
            }

            byte[] claveBytes = Encoding.Unicode.GetBytes(clave);
            byte[] entrada = new byte[sal.Length + claveBytes.Length];
            Buffer.BlockCopy(sal, 0, entrada, 0, sal.Length);
            Buffer.BlockCopy(claveBytes, 0, entrada, sal.Length, claveBytes.Length);
            using (SHA256 sha = SHA256.Create())
                return sha.ComputeHash(entrada);
        }

        private bool Coinciden(byte[] guardado, byte[] recibido)
        {
            if (guardado.Length != recibido.Length)
                return false;

            int diferencia = 0;
            for (int i = 0; i < guardado.Length; i++)
                diferencia |= guardado[i] ^ recibido[i];

            return diferencia == 0;
        }
    }
}
