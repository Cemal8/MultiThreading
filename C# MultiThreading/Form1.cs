using C__MultiThreading.Models;
using System.Drawing.Text;

namespace C__MultiThreading
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            LogManager.Default.OnLogAdded += (s, e) => { AddLog(e); };

        }

        private void AddLog(string logMessage)
        {
            if (lbLogs.InvokeRequired)
            {
                lbLogs.Invoke(new Action(() => AddLog(logMessage)));
                return;
            }

            logMessage = $"[{DateTime.Now:dd.MM.yyy HH:mm:ss:fff}] - {logMessage}";
            lbLogs.Items.Add(logMessage);
            lbLogs.SelectedIndex = lbLogs.Items.Count - 1;
        }

        private void btnListMailTaks_Click(object sender, EventArgs e)
        {
            var smtpMailTask = new MailTaks(MailProviderType.Smtp)
            {
                Second = 10
            };

            var googleMailTask = new MailTaks(MailProviderType.GoogleMail)
            {
                Second = 60
            };

            mailTaksBindingSource.Clear();
            mailTaksBindingSource.Add(smtpMailTask);
            mailTaksBindingSource.Add(googleMailTask);
        }

        private void mailTaksBindingSource_CurrentItemChanged(object sender, EventArgs e)
        {
            var mailTask = mailTaksBindingSource.Current as MailTaks;

            if (mailTask == null) return;

            btnStartTask.Enabled = !mailTask.IsStarted;
            btnStopTask.Enabled = mailTask.IsStarted;
            btnRunTask.Enabled = mailTask.IsStarted && !mailTask.IsRunning;
        }

        private void btnStartTask_Click(object sender, EventArgs e)
        {
            var mailTask = mailTaksBindingSource.Current as MailTaks;

            mailTask.Start();
        }

        private void btnStopTask_Click(object sender, EventArgs e)
        {
            var mailTask = mailTaksBindingSource.Current as MailTaks;

            mailTask.Stop();
        }

        private async void btnRunTask_Click(object sender, EventArgs e)
        {
            var mailTask = mailTaksBindingSource.Current as MailTaks;


         
            await mailTask.Run(50);
        }
    }
}
