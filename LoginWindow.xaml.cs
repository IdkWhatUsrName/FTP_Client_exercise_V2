using System.Diagnostics;
using System.Windows;

namespace FTP_Client_V2
{
    /// <summary>
    ///
    /// An object of this class shows up when starting the application
    /// 
    /// 
    /// </summary>
    public partial class LoginWindow : Window
    {
        public FtpConnection? LoginClient;
        public Controller MyController { get; init; }

        public LoginWindow(Controller parentController)
        {
            MyController = parentController;
            InitializeComponent();
        }

        private void connection_button_Click(object sender, RoutedEventArgs e)
        {
            ConnectFtp();
        }

        public void ConnectFtp()
        {
            string ipString = this.target_input.Text;
            string userName = this.username_input.Text.Trim();
            string password = this.pw_input.Text.Trim();

            Trace.WriteLine("Attempting to connect to: " + ipString + "  with UN: " + userName + " and PW: " +
                            password);
            //string protocol = this.ftp_protocol.Text;
            LoginClient = new FtpConnection();
            bool status = false;
            if (ipString.Contains(":"))
            {
                string port = ipString.Split(':')[1];
                status = LoginClient.ConnectToServer(ipString.Split(':')[0], userName, password, int.Parse(port));
            }
            else
            {
                status = LoginClient.ConnectToServer(ipString, userName, password);
            }


            Console.WriteLine(status);

            if (status == true)
            {
                MyController.SetClient(LoginClient);
            }
        }

        public void showUi()
        {
            this.Show();
        }
    }
}