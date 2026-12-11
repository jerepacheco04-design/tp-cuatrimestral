using System;
using System.Security.Cryptography;
using System.Web;
using System.Web.Security;

namespace ClinicaTurnos.Web
{
    internal static class CodigoRecuperacion
    {
        private const string Proposito = "ClinicaTurnos.RecuperacionAdministrador";
        private const int LongitudSal = 16;

        public static string Crear(int id, byte[] sal)
        {
            byte[] datos = new byte[sizeof(int) + LongitudSal];
            Buffer.BlockCopy(BitConverter.GetBytes(id), 0, datos, 0, sizeof(int));
            Buffer.BlockCopy(sal, 0, datos, sizeof(int), LongitudSal);
            return HttpServerUtility.UrlTokenEncode(MachineKey.Protect(datos, Proposito));
        }

        public static bool Leer(string codigo, out int id, out byte[] sal)
        {
            id = 0;
            sal = null;
            if (string.IsNullOrWhiteSpace(codigo) || codigo.Length > 512)
                return false;

            try
            {
                byte[] protegido = HttpServerUtility.UrlTokenDecode(codigo.Trim());
                if (protegido == null || protegido.Length == 0)
                    return false;

                byte[] datos = MachineKey.Unprotect(protegido, Proposito);
                if (datos == null || datos.Length != sizeof(int) + LongitudSal)
                    return false;

                id = BitConverter.ToInt32(datos, 0);
                sal = new byte[LongitudSal];
                Buffer.BlockCopy(datos, sizeof(int), sal, 0, LongitudSal);
                return id > 0;
            }
            catch (CryptographicException)
            {
                return false;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
