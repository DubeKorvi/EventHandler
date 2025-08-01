using System;
using System.Diagnostics.Contracts;

namespace Eventos 
{
    //Definicion del publicador

    public class Notificador
    { 
    
         public event EventHandler EventooNotifficacion;

        public void LanzarEvento() 
        {
            Console.WriteLine("Notificador: Se lanza el evento");
            EventooNotifficacion?.Invoke(this, EventArgs.Empty);
        }
    }

    //Clase suscriptora

    public class UsuarioCorreo 
    {
        public void EnviarCorreo(object sender, EventArgs e)
        {
            Console.WriteLine("UsuarioCorreo:Enviado un Email.");
        }


    }

    public class UsuarioSMS
    {
        public void EnviarSMS(object sender, EventArgs e)
        {
            Console.WriteLine("UsuarioCorreo:Enviado un SMS.");
        }


    }

    class Program
    {

        static void Main()
        {
            var notificatidor = new Notificador();
            var usuarioCorreo = new UsuarioCorreo();
            var usuarioSMS = new UsuarioSMS();

            //Suscribimos los manejadores al evento


            notificatidor.EventooNotifficacion += usuarioCorreo.EnviarCorreo;
            notificatidor.EventooNotifficacion += usuarioSMS.EnviarSMS;

            notificatidor.LanzarEvento();

            Console.ReadLine();
        }
    }



}
