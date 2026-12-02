using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using ClinicaTurnos.Dominio;

namespace ClinicaTurnos.Negocio.Datos
{
    internal class TurnoDatos
    {
        private readonly string cadenaConexion = ConfigurationManager.ConnectionStrings["ClinicaTurnos"].ConnectionString;

        public List<Turno> Listar(int? id = null, int? medicoId = null, int? pacienteId = null,
            DateTime? hasta = null, bool incluirDiagnostico = false, DateTime? fecha = null)
        {
            List<Turno> turnos = new List<Turno>();
            string consulta = @"SELECT t.Id, t.FechaHora, t.Estado, t.MotivoConsulta,
                                      CASE WHEN @IncluirDiagnostico = 1 THEN t.ObservacionesDiagnostico END AS ObservacionesDiagnostico,
                                      p.Id AS PacienteId, p.Dni, p.Nombre AS PacienteNombre, p.Apellido AS PacienteApellido,
                                      m.Id AS MedicoId, m.Nombre AS MedicoNombre, m.Apellido AS MedicoApellido, m.Matricula,
                                      e.Id AS EspecialidadId, e.Nombre AS EspecialidadNombre,
                                      u.Id AS RecepcionistaId, u.NombreUsuario AS UsuarioRecepcion
                               FROM dbo.Turnos t
                               INNER JOIN dbo.Pacientes p ON p.Id = t.PacienteId
                               INNER JOIN dbo.Medicos m ON m.Id = t.MedicoId
                               INNER JOIN dbo.Especialidades e ON e.Id = t.EspecialidadId
                               LEFT JOIN dbo.Usuarios u ON u.Id = t.RecepcionistaId AND @MedicoId IS NULL
                               WHERE (@Id IS NULL OR t.Id = @Id) AND (@MedicoId IS NULL OR (t.MedicoId = @MedicoId AND m.Activo = 1))
                                 AND (@PacienteId IS NULL OR t.PacienteId = @PacienteId)
                                 AND (@Hasta IS NULL OR t.FechaHora <= @Hasta)
                                 AND (@Fecha IS NULL OR (t.FechaHora >= @Fecha AND t.FechaHora < DATEADD(day, 1, @Fecha)))
                               ORDER BY t.FechaHora, t.Id";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = (object)id ?? DBNull.Value;
                comando.Parameters.Add("@MedicoId", SqlDbType.Int).Value = (object)medicoId ?? DBNull.Value;
                comando.Parameters.Add("@PacienteId", SqlDbType.Int).Value = (object)pacienteId ?? DBNull.Value;
                comando.Parameters.Add("@Hasta", SqlDbType.DateTime2).Value = (object)hasta ?? DBNull.Value;
                comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha.HasValue ? (object)fecha.Value.Date : DBNull.Value;
                comando.Parameters.Add("@IncluirDiagnostico", SqlDbType.Bit).Value = incluirDiagnostico;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        turnos.Add(new Turno
                        {
                            Id = (int)lector["Id"],
                            FechaHora = (DateTime)lector["FechaHora"],
                            Estado = (EstadoTurno)Convert.ToInt32(lector["Estado"]),
                            MotivoConsulta = (string)lector["MotivoConsulta"],
                            ObservacionesDiagnostico = lector["ObservacionesDiagnostico"] == DBNull.Value
                                ? null
                                : (string)lector["ObservacionesDiagnostico"],
                            Recepcionista = lector["RecepcionistaId"] == DBNull.Value ? null : new Usuario
                            {
                                Id = (int)lector["RecepcionistaId"],
                                NombreUsuario = (string)lector["UsuarioRecepcion"]
                            },
                            Paciente = new Paciente
                            {
                                Id = (int)lector["PacienteId"],
                                Dni = (string)lector["Dni"],
                                Nombre = (string)lector["PacienteNombre"],
                                Apellido = (string)lector["PacienteApellido"]
                            },
                            Medico = new Medico
                            {
                                Id = (int)lector["MedicoId"],
                                Nombre = (string)lector["MedicoNombre"],
                                Apellido = (string)lector["MedicoApellido"],
                                Matricula = (string)lector["Matricula"]
                            },
                            Especialidad = new Especialidad
                            {
                                Id = (int)lector["EspecialidadId"],
                                Nombre = (string)lector["EspecialidadNombre"]
                            }
                        });
                    }
                }
            }

            return turnos;
        }

        public List<Turno> ListarPorMedico(int medicoId)
        {
            return Listar(medicoId: medicoId, incluirDiagnostico: true);
        }

        public void GuardarDiagnostico(int turnoId, int medicoId, string observaciones)
        {
            if (!GuardarConsulta(turnoId, medicoId, observaciones, null))
                throw new InvalidOperationException("No se pudo guardar el diagnóstico de este turno.");
        }

        public void MarcarRevisado(int id, int medicoId)
        {
            const string consulta = @"UPDATE dbo.Turnos
                                     SET Estado = @Revisado
                                     WHERE Id = @Id AND MedicoId = @MedicoId
                                       AND Estado IN (@Nuevo, @Reprogramado)
                                       AND EXISTS (SELECT 1 FROM dbo.Medicos WHERE Id = @MedicoId AND Activo = 1)";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@MedicoId", SqlDbType.Int).Value = medicoId;
                comando.Parameters.Add("@Revisado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Revisado;
                comando.Parameters.Add("@Nuevo", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Nuevo;
                comando.Parameters.Add("@Reprogramado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Reprogramado;
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public bool GuardarConsulta(int id, int medicoId, string observacion, EstadoTurno? estado)
        {
            const string consulta = @"UPDATE dbo.Turnos
                                     SET ObservacionesDiagnostico = COALESCE(@Observacion, ObservacionesDiagnostico),
                                         Estado = COALESCE(@Estado, Estado)
                                     WHERE Id = @Id AND MedicoId = @MedicoId AND Estado IN (@Nuevo, @Reprogramado, @Revisado)
                                       AND (@Estado IS NULL OR FechaHora <= @Ahora)
                                       AND EXISTS (SELECT 1 FROM dbo.Medicos WHERE Id = @MedicoId AND Activo = 1)";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@MedicoId", SqlDbType.Int).Value = medicoId;
                comando.Parameters.Add("@Observacion", SqlDbType.NVarChar, 1000).Value = (object)observacion ?? DBNull.Value;
                comando.Parameters.Add("@Estado", SqlDbType.TinyInt).Value = estado.HasValue ? (object)(byte)estado.Value : DBNull.Value;
                comando.Parameters.Add("@Nuevo", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Nuevo;
                comando.Parameters.Add("@Reprogramado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Reprogramado;
                comando.Parameters.Add("@Revisado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Revisado;
                comando.Parameters.Add("@Ahora", SqlDbType.DateTime2).Value = DateTime.Now;
                conexion.Open();
                return comando.ExecuteNonQuery() == 1;
            }
        }

        public void Agregar(Turno turno)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (SqlTransaction transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    ValidarDisponibilidad(turno, conexion, transaccion);
                    string consulta = @"INSERT INTO dbo.Turnos (PacienteId, MedicoId, EspecialidadId, FechaHora, Estado, MotivoConsulta, RecepcionistaId)
                                        OUTPUT INSERTED.Id
                                        SELECT @Paciente, @Medico, @Especialidad, @FechaHora, @Estado, @Motivo, Id
                                        FROM dbo.Usuarios
                                        WHERE Id = @Usuario AND Activo = 1 AND Perfil IN (@Recepcionista, @Administrador)";
                    using (SqlCommand comando = new SqlCommand(consulta, conexion, transaccion))
                    {
                        comando.Parameters.Add("@Paciente", SqlDbType.Int).Value = turno.Paciente.Id;
                        comando.Parameters.Add("@Medico", SqlDbType.Int).Value = turno.Medico.Id;
                        comando.Parameters.Add("@Especialidad", SqlDbType.Int).Value = turno.Especialidad.Id;
                        comando.Parameters.Add("@FechaHora", SqlDbType.DateTime2).Value = turno.FechaHora;
                        comando.Parameters.Add("@Estado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Nuevo;
                        comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 500).Value = turno.MotivoConsulta;
                        comando.Parameters.Add("@Usuario", SqlDbType.Int).Value = turno.Recepcionista.Id;
                        comando.Parameters.Add("@Recepcionista", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Recepcionista;
                        comando.Parameters.Add("@Administrador", SqlDbType.TinyInt).Value = (byte)PerfilUsuario.Administrador;
                        if (!(comando.ExecuteScalar() is int id))
                            throw new ArgumentException("Esta cuenta no puede registrar turnos.");
                        transaccion.Commit();
                        turno.Id = id;
                        turno.Estado = EstadoTurno.Nuevo;
                    }
                }
            }
        }

        public void Cancelar(int id)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(
                @"UPDATE dbo.Turnos
                  SET Estado = @Cancelado
                  WHERE Id = @Id
                    AND Estado IN (@Nuevo, @Reprogramado, @Revisado)
                    AND FechaHora > @Ahora", conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                comando.Parameters.Add("@Cancelado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Cancelado;
                comando.Parameters.Add("@Nuevo", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Nuevo;
                comando.Parameters.Add("@Reprogramado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Reprogramado;
                comando.Parameters.Add("@Revisado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Revisado;
                comando.Parameters.Add("@Ahora", SqlDbType.DateTime2).Value = DateTime.Now;
                conexion.Open();
                if (comando.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("El turno no existe, ya pasó o ya no se puede cancelar.");
            }
        }

        public List<Turno> ListarOcupados(int pacienteId, int medicoId, DateTime desde, DateTime hasta, int turnoId)
        {
            List<Turno> ocupados = new List<Turno>();
            string consulta = @"SELECT PacienteId, MedicoId, FechaHora
                                FROM dbo.Turnos
                                WHERE Estado <> @Cancelado AND Id <> @Id
                                  AND FechaHora > @Desde AND FechaHora < @Hasta
                                  AND (@Medico = 0 OR MedicoId = @Medico OR PacienteId = @Paciente)";
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@Cancelado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Cancelado;
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = turnoId;
                comando.Parameters.Add("@Paciente", SqlDbType.Int).Value = pacienteId;
                comando.Parameters.Add("@Medico", SqlDbType.Int).Value = medicoId;
                comando.Parameters.Add("@Desde", SqlDbType.DateTime2).Value = desde;
                comando.Parameters.Add("@Hasta", SqlDbType.DateTime2).Value = hasta;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        ocupados.Add(new Turno
                        {
                            Paciente = new Paciente { Id = (int)lector["PacienteId"] },
                            Medico = new Medico { Id = (int)lector["MedicoId"] },
                            FechaHora = (DateTime)lector["FechaHora"]
                        });
                    }
                }
            }
            return ocupados;
        }

        public void Reprogramar(Turno turno, DateTime fechaAnterior)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (SqlTransaction transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    ValidarDisponibilidad(turno, conexion, transaccion, turno.Id);
                    string consulta = @"UPDATE dbo.Turnos
                                        SET FechaHora = @FechaHora, Estado = @Reprogramado
                                        WHERE Id = @Id AND FechaHora = @FechaAnterior
                                          AND FechaHora > @Ahora AND @FechaHora > @Ahora
                                          AND Estado IN (@Nuevo, @Reprogramado, @Revisado)";
                    using (SqlCommand comando = new SqlCommand(consulta, conexion, transaccion))
                    {
                        comando.Parameters.Add("@Id", SqlDbType.Int).Value = turno.Id;
                        comando.Parameters.Add("@FechaHora", SqlDbType.DateTime2).Value = turno.FechaHora;
                        comando.Parameters.Add("@FechaAnterior", SqlDbType.DateTime2).Value = fechaAnterior;
                        comando.Parameters.Add("@Ahora", SqlDbType.DateTime2).Value = DateTime.Now;
                        comando.Parameters.Add("@Nuevo", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Nuevo;
                        comando.Parameters.Add("@Reprogramado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Reprogramado;
                        comando.Parameters.Add("@Revisado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Revisado;
                        if (comando.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("El turno cambió o ya no se puede reprogramar. Volvé al listado.");
                    }
                    transaccion.Commit();
                }
            }
        }

        private void ValidarDisponibilidad(Turno turno, SqlConnection conexion, SqlTransaction transaccion, int turnoId = 0)
        {
            string consultas = @"SELECT CASE
                                    WHEN NOT EXISTS (SELECT 1 FROM dbo.Pacientes WHERE Id = @Paciente AND Activo = 1) THEN 1
                                    WHEN NOT EXISTS (
                                        SELECT 1 FROM dbo.MedicosEspecialidades me
                                        INNER JOIN dbo.Medicos m ON m.Id = me.MedicoId
                                        INNER JOIN dbo.Especialidades e ON e.Id = me.EspecialidadId
                                        WHERE me.MedicoId = @Medico AND me.EspecialidadId = @Especialidad
                                            AND me.Activo = 1 AND m.Activo = 1 AND e.Activo = 1
                                    ) THEN 2
                                    WHEN NOT EXISTS (
                                        SELECT 1 FROM dbo.Medicos m
                                        INNER JOIN dbo.TurnosTrabajo h ON h.Id = m.TurnoTrabajoId
                                        INNER JOIN dbo.FranjasHorarias f ON f.TurnoTrabajoId = h.Id
                                        WHERE m.Id = @Medico AND h.Activo = 1 AND f.Activo = 1 AND f.Dia = @Dia
                                            AND f.HoraEntrada <= @Entrada AND f.HoraSalida >= @Salida
                                    ) THEN 3
                                    WHEN EXISTS (
                                        SELECT 1 FROM dbo.Turnos WITH (UPDLOCK)
                                        WHERE Estado <> @Cancelado AND Id <> @TurnoId AND FechaHora > @Desde AND FechaHora < @Hasta
                                            AND (MedicoId = @Medico OR PacienteId = @Paciente)
                                    ) THEN 4
                                    ELSE 0 END";
            using (SqlCommand comando = new SqlCommand(consultas, conexion, transaccion))
            {
                comando.Parameters.Add("@Paciente", SqlDbType.Int).Value = turno.Paciente.Id;
                comando.Parameters.Add("@Medico", SqlDbType.Int).Value = turno.Medico.Id;
                comando.Parameters.Add("@Especialidad", SqlDbType.Int).Value = turno.Especialidad.Id;
                comando.Parameters.Add("@TurnoId", SqlDbType.Int).Value = turnoId;
                comando.Parameters.Add("@Dia", SqlDbType.TinyInt).Value = (byte)turno.FechaHora.DayOfWeek;
                comando.Parameters.Add("@Entrada", SqlDbType.Time).Value = turno.FechaHora.TimeOfDay;
                comando.Parameters.Add("@Salida", SqlDbType.Time).Value = turno.FechaHora.TimeOfDay.Add(Turno.Duracion);
                comando.Parameters.Add("@Desde", SqlDbType.DateTime2).Value = turno.FechaHora.Subtract(Turno.Duracion);
                comando.Parameters.Add("@Hasta", SqlDbType.DateTime2).Value = turno.FechaHora.Add(Turno.Duracion);
                comando.Parameters.Add("@Cancelado", SqlDbType.TinyInt).Value = (byte)EstadoTurno.Cancelado;
                switch ((int)comando.ExecuteScalar())
                {
                    case 1: throw new ArgumentException("El paciente no esta disponible.");
                    case 2: throw new ArgumentException("El medico o la especialidad no estan disponibles.");
                    case 3: throw new ArgumentException("El turno de una hora debe quedar dentro del horario de trabajo del médico.");
                    case 4: throw new ArgumentException("El médico o el paciente ya tiene un turno que se superpone.");
                }
            }
        }
    }
}
