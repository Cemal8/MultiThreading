using C__MultiThreading.MailProviders.Base;
using C__MultiThreading.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__MultiThreading.MailProviders
{
    public class SmtpProvider : BaseProvider
    {
        public override async Task Send(MailObject mailObject)
        {
            // Send email

            await Task.Delay(10);
            LogManager.Default.Log($"SmtpMail has sent to {mailObject.To}");
        }
    }
}
