using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class SharedFile
    {
        [DataMember]
        private String fileName;

        [DataMember]
        private byte[] fileContent;

        [DataMember]
        private Player sender;

        [DataMember]
        private Player recipient;
        public SharedFile(String fileName, byte[] fileContent, Player sender, Player recipient = null)
        {
            this.fileName = fileName;
            this.fileContent = fileContent;
            this.sender = sender;
            this.recipient = recipient;
        }

        public String FileName
        {
            get { return fileName; }
        }

        public byte[] FileContent 
        {
            get { return fileContent; }
        }
    }
}
