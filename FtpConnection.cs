using FluentFTP;
using FluentFTP.Exceptions;

namespace FTP_Client_V2
{
    
    //Is supposed to handle the connection
    public class FtpConnection
    {

        public FtpClient Client { get; private set; }
        

        public FtpConnection()
        {
            
        }

        public FtpListItem[] GetDirectory(string directory = "")
        {
            FtpListItem[] objects;
            if (directory == "" || directory == "/")
            {
                Console.WriteLine("DEF");
                objects = Client.GetListing();
            }
            else
            {
                Console.WriteLine($"Ord: {directory}");
                objects = Client.GetListing(directory);
            }
            
            return objects;
        }


        
        public bool ConnectToServer(string serverAddress, string userName, string password, int port = 21, FtpEncryptionMode mode = FtpEncryptionMode.Auto)
        {
            //recursive? 
            //while?
            
            bool success = false;
            bool sslValidation = true;

            FtpClient connectClient = new FtpClient(serverAddress, userName, password);
            try
            {
                connectClient.Config.EncryptionMode = mode;
                connectClient.Config.ValidateAnyCertificate = sslValidation;
                connectClient.Port = port;
                connectClient.Connect();
                if (connectClient.IsConnected == true)
                {
                    this.Client = connectClient;
                    Console.WriteLine("Connected to server");
                    success = true;
                }
                else
                {
                    throw new Exception("Is not connected");
                }


            }
            catch (FtpAuthenticationException ftpEx)
            {
                Console.Write(ftpEx.Message);

            }
            catch (FtpInvalidCertificateException ftpEx)
            {
                Console.Write(ftpEx.Message);

            }
            
            catch(FtpMissingSocketException ftpEx)
            {
                Console.Write(ftpEx.Message);
            }
            catch (FtpProtocolUnsupportedException ftpEx)
            {
                Console.Write(ftpEx.Message);

            }
            catch(Exception ex)
            {
                Console.Write(ex.Message);
            }

            return success;
        }
        
        
    }
}
