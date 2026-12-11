using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio.Datos;

namespace ClinicaTurnos.Negocio
{
    public class UsuarioNegocio
    {
        public Usuario IniciarSesion(string identificador, string clave)
        {
            identificador = (identificador ?? "").Trim();
            if (identificador.Length == 0 || string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("Ingresá el usuario y la contraseña.");

            if (identificador.Length > 254 || clave.Length > 100)
                return null;
            return new UsuarioDatos().Autenticar(identificador, clave);
        }

        public void CambiarClave(Usuario usuario, string claveActual, string claveNueva)
        {
            if (usuario == null || usuario.Id <= 0 ||
                (usuario.Perfil != PerfilUsuario.Medico && usuario.Perfil != PerfilUsuario.Recepcionista &&
                 usuario.Perfil != PerfilUsuario.Administrador) ||
                (usuario.Perfil == PerfilUsuario.Medico && !usuario.MedicoId.HasValue))
                throw new ArgumentException("No se pudo identificar la cuenta.");
            if (string.IsNullOrWhiteSpace(claveActual) || claveActual.Length > 100)
                throw new ArgumentException("Ingresá la contraseña actual.");
            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 12 || claveNueva.Length > 100)
                throw new ArgumentException("La nueva contraseña debe tener entre 12 y 100 caracteres.");
            if (string.Equals(claveActual, claveNueva, StringComparison.Ordinal))
                throw new ArgumentException("La nueva contraseña debe ser distinta de la actual.");

            if (!new UsuarioDatos().CambiarClave(usuario.Id, usuario.Perfil, claveActual, claveNueva))
                throw new ArgumentException("La contraseña actual no es correcta.");
        }

        public void CrearRecepcionista(Usuario usuario, string clave)
        {
            ValidarRecepcionista(usuario);
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 12 || clave.Length > 100)
                throw new ArgumentException("La contraseña debe tener entre 12 y 100 caracteres.");

            try
            {
                new UsuarioDatos().CrearCuentaRecepcionista(usuario, clave);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new ArgumentException("Ya existe una cuenta con ese nombre de usuario.");
            }
        }

        public List<Usuario> ListarRecepcionistas()
        {
            return new UsuarioDatos().ListarRecepcionistas();
        }

        public Usuario ObtenerRecepcionista(int id)
        {
            ValidarId(id);
            return new UsuarioDatos().ObtenerRecepcionista(id);
        }

        public void ModificarRecepcionista(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentException("Ingresá los datos del recepcionista.");
            ValidarId(usuario.Id);
            ValidarRecepcionista(usuario);

            try
            {
                new UsuarioDatos().ModificarRecepcionista(usuario);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new ArgumentException("Ya existe una cuenta con ese nombre de usuario.");
            }
        }

        public void CambiarEstadoRecepcionista(int id, bool activo)
        {
            ValidarId(id);
            new UsuarioDatos().CambiarEstadoRecepcionista(id, activo);
        }

        public static bool PuedeRestablecerClave(Usuario usuario, PerfilUsuario perfil)
        {
            if (usuario == null || usuario.Id <= 0 || !usuario.Activo)
                return false;

            return perfil == PerfilUsuario.Medico &&
                       (usuario.Perfil == PerfilUsuario.Administrador || usuario.Perfil == PerfilUsuario.Recepcionista) ||
                   perfil == PerfilUsuario.Recepcionista && usuario.Perfil == PerfilUsuario.Administrador;
        }

        public Usuario ObtenerCuenta(Usuario solicitante, int id, PerfilUsuario perfil)
        {
            if (!PuedeRestablecerClave(solicitante, perfil))
                return null;

            ValidarId(id);
            return new UsuarioDatos().ObtenerCuenta(solicitante, id, perfil);
        }

        public void RestablecerClave(Usuario solicitante, int id, PerfilUsuario perfil, string claveNueva)
        {
            if (!PuedeRestablecerClave(solicitante, perfil))
                throw new ArgumentException("No tenes permiso para cambiar esa contraseña.");

            ValidarId(id);
            ValidarClaveNueva(claveNueva);
            if (!new UsuarioDatos().RestablecerClave(solicitante, id, perfil, claveNueva))
                throw new InvalidOperationException("No se pudo cambiar la contraseña de esa cuenta.");
        }

        public byte[] ObtenerSalAdministrador(Usuario administrador, string claveActual)
        {
            if (administrador == null || administrador.Id <= 0 || !administrador.Activo ||
                administrador.Perfil != PerfilUsuario.Administrador)
                throw new ArgumentException("Inicia sesion como administrador.");
            if (string.IsNullOrWhiteSpace(claveActual) || claveActual.Length > 100)
                throw new ArgumentException("Ingresa la contraseña actual.");

            byte[] sal = new UsuarioDatos().ObtenerSalAdministrador(administrador.Id, claveActual);
            if (sal == null)
                throw new ArgumentException("La contraseña actual no es correcta.");

            return sal;
        }

        public bool RecuperarClaveAdministrador(int id, byte[] salAnterior, string claveNueva)
        {
            if (id <= 0 || salAnterior == null || salAnterior.Length != 16)
                return false;

            ValidarClaveNueva(claveNueva);
            return new UsuarioDatos().RecuperarClaveAdministrador(id, salAnterior, claveNueva);
        }

        private void ValidarClaveNueva(string claveNueva)
        {
            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 12 || claveNueva.Length > 100)
                throw new ArgumentException("La contraseña debe tener entre 12 y 100 caracteres.");
        }
        private void ValidarRecepcionista(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentException("Ingresá los datos del recepcionista.");

            usuario.Nombre = (usuario.Nombre ?? "").Trim();
            usuario.Apellido = (usuario.Apellido ?? "").Trim();
            usuario.Email = (usuario.Email ?? "").Trim();
            usuario.NombreUsuario = (usuario.NombreUsuario ?? "").Trim();

            if (usuario.Nombre.Length == 0 || usuario.Nombre.Length > 80 ||
                usuario.Apellido.Length == 0 || usuario.Apellido.Length > 80)
                throw new ArgumentException("Ingresá nombre y apellido de hasta 80 caracteres cada uno.");
            if (usuario.Email.Length > 254 || !Regex.IsMatch(usuario.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Ingresá un correo electrónico válido.");
            if (!Regex.IsMatch(usuario.NombreUsuario, @"^[a-zA-Z0-9._-]{3,50}$"))
                throw new ArgumentException("Ingresá de 3 a 50 caracteres para el usuario. Usá letras, números, punto, guion o guion bajo.");
        }

        private void ValidarId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("La cuenta seleccionada no es válida.");
        }
    }
}
