using System;
using Microsoft.Data.SqlClient;

namespace FarmaciaCarol
{
    public static class LoginService
    {
        public static bool IniciarSesion(out string rolUsuario)
        {
            rolUsuario = null;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========= LOGIN SISTEMA FARMACIA =========");
            Console.ResetColor();

            Console.Write("Usuario: ");
            string user = Console.ReadLine();

            Console.Write("Clave: ");
            string pass = LeerClave();

            var ur = new UsuarioRepository();
            var datos = ur.GetUsuario(user);

            if (datos.ClaveHash == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nUsuario no existe.");
                Console.ResetColor();
                return false;
            }

            // EN: Por simplicidad el campo ClaveHash en la BD contiene la clave en texto.
            // Si quieres, puedo cambiar a hash (bcrypt) — dímelo y lo integro.
            if (datos.ClaveHash != pass)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nClave incorrecta.");
                Console.ResetColor();
                return false;
            }

            rolUsuario = datos.Rol;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAcceso concedido.");
            Console.ResetColor();
            return true;
        }

        private static string LeerClave()
        {
            string clave = "";
            ConsoleKeyInfo tecla;

            do
            {
                tecla = Console.ReadKey(true);
                if (tecla.Key != ConsoleKey.Backspace && tecla.Key != ConsoleKey.Enter)
                {
                    clave += tecla.KeyChar;
                    Console.Write("*");
                }
                else if (tecla.Key == ConsoleKey.Backspace && clave.Length > 0)
                {
                    clave = clave.Substring(0, clave.Length - 1);
                    Console.Write("\b \b");
                }
            }
            while (tecla.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return clave;
        }
    }
}
