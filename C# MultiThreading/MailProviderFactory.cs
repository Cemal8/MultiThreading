using C__MultiThreading.MailProviders;
using C__MultiThreading.MailProviders.Base;
using C__MultiThreading.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__MultiThreading
{
    public class MailProviderFactory
    {
        public static BaseProvider CreateProvider(MailProviderType mailProviderType)
        {
            return mailProviderType switch
            {
                MailProviderType.Smtp => new SmtpProvider(),
                MailProviderType.GoogleMail => new GoogleMailProvider(),
                _ => throw new NotImplementedException(),
            };
        }

    }
}
