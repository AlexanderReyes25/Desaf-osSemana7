using System;
using System.Collections.Generic;

namespace Desafio2
{
    public interface INotificable
    {
        void Notifica(string mensaje);
    }

    public class NotificacionEmail : INotificable
    {
        public string DireccionCorreo { get; set; }

        public NotificacionEmail(string direccionCorreo)
        {
            DireccionCorreo = direccionCorreo;
        }

        public void Notifica(string mensaje)
        {
            Console.WriteLine($"[EMAIL] Enviado a {DireccionCorreo}: {mensaje}");
        }
    }

    public class NotificacionesSMS : INotificable
    {
        public string NumeroTelefono { get; set; }

        public NotificacionesSMS(string numeroTelefono)
        {
            NumeroTelefono = numeroTelefono;
        }

        public void Notifica(string mensaje)
        {
            Console.WriteLine($"[SMS] Enviado a {NumeroTelefono}: {mensaje}");
        }
    }

    class Program
    {
        static void Main()
        {
            var email = new NotificacionEmail("juan@gmail.com");
            var sms = new NotificacionesSMS("+502 4444-5678");

            List<INotificable> notificaciones = new List<INotificable>
            {
                email,
                sms
            };

            foreach (var n in notificaciones)
                n.Notifica("Tu pedido está listo");
        }
    }
}