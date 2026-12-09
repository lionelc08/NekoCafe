using System;
using System.Collections.Generic;
using System.Text;

namespace NekoCafe
{
    public static class Sesion
    {
        public static string Token { get; set; }
        public static int IdUsuario { get; set; }
        public static string NombreUsuario { get; set; }
        public static string NombreCompleto { get; set; }
        public static string Rol { get; set; }
        public static bool EsAdmin => Rol == "Admin";

        public static void Cerrar()
        {
            Token = null;
            IdUsuario = 0;
            NombreUsuario = null;
            NombreCompleto = null;
            Rol = null;
        }
    }
}
