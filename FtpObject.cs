using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTP_Client_V2
{
    public class FtpObject
    {

        private string FileType;

        private string FileName;

        private DateTime LastModified;

        private long FileSize;

        public FtpObject(FluentFTP.FtpObjectType type, string Name, DateTime modified, long Size)
        {
            FileName = Name;
            LastModified = modified;
            if (type == FluentFTP.FtpObjectType.File)
            {
                FileType = "File";
            }
            else
            {
                FileType = "Folder";    
            }
            
            FileSize = Size;
        }

        
        


    }
}
