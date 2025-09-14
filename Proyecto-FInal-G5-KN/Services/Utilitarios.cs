using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;


namespace Proyecto_FInal_G5_KN.Services
{
    public class Utilitarios
    {
        public bool EnviarCorreo(string destinatario, string mensaje, string asunto)
        {
            try
            {
                var remitente = ConfigurationManager.AppSettings["CorreoRemitente"];
                var contrasenna = ConfigurationManager.AppSettings["CorreoPassword"];
                // Crear el objeto MailMessage
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress(remitente);
                correo.To.Add(destinatario);
                correo.Subject = asunto;
                correo.Body = mensaje;
                correo.IsBodyHtml = true; // true si estás enviando HTML

                // Configurar el cliente SMTP
                SmtpClient smtp = new SmtpClient
                {
                    //Para Gmail:
                    Host = "smtp.gmail.com",
                    Port = 587,


                    // Para Office 365:
                    //Host = "smtp.office365.com",
                    //Port = 587,

                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(remitente, contrasenna)
                };

                smtp.Send(correo);
                return true;
            }
            catch (Exception ex)
            {
                // Aquí puedes loguear o mostrar el error si lo deseas
                Console.WriteLine("Error al enviar el correo: " + ex.Message);
                return false;
            }

        }

    }
}