using System;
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
            if (usuario == null || usuario.Id <= 0 || usuario.Perfil != PerfilUsuario.Medico || !usuario.MedicoId.HasValue)
                throw new ArgumentException("No se pudo identificar la cuenta del médico.");
            if (string.IsNullOrWhiteSpace(claveActual) || claveActual.Length > 100)
                throw new ArgumentException("Ingresá la contraseña actual.");
            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 12 || claveNueva.Length > 100)
                throw new ArgumentException("La nueva contraseña debe tener entre 12 y 100 caracteres.");
            if (string.Equals(claveActual, claveNueva, StringComparison.Ordinal))
                throw new ArgumentException("La nueva contraseña debe ser distinta de la actual.");

            if (!new UsuarioDatos().CambiarClave(usuario.Id, claveActual, claveNueva))
                throw new ArgumentException("La contraseña actual no es correcta.");
        }
    }
}
