using FluentFTP;

using System.Diagnostics;



namespace FTP_Client_V2
{
    //I personally never used the MVC-Pattern before.
    //This is an attempt to use it
    
    //Maybe changing a few functions to a Task?
    //i.e. FtpListItem[] GetDirectoryListing ==> Task<FtpListItem[]> GetDirectoryListing?
    public class Controller
    {
        //View
        private LoginWindow _loginWindow; 
        private MainWindow _mainWindow;
        
        //Model
        private FtpConnection? _ftpClient; 
        
        public Controller()
        {
            Trace.WriteLine("Entering Main");
            _loginWindow = new LoginWindow(this);
            _mainWindow = new MainWindow(this);
            ShowLogin();

        }
        //More interaction between layers needed
        //And maybe a few more try-catch-blocks
        
        public FtpListItem[] GetDirectoryListing(string path)
        {
             FtpListItem[] returnList = _ftpClient.GetDirectory(path);
             return returnList;
        }
        
        public FtpListItem[] GetDirectoryListing()
        {
            FtpListItem[] returnList = _ftpClient.GetDirectory();
            return returnList;
        }
        
        public void SetClient(FtpConnection client)
        {
            
            Trace.WriteLine("Set Client");
            if (client.Client.IsConnected == true)
            {
                _ftpClient = client;
                _loginWindow.Hide();
                _mainWindow.Start(GetDirectoryListing());
            }
        }


        public void ShowLogin()
        {
            _loginWindow.showUi();
        }

    }
}
