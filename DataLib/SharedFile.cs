using System;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class SharedFile
    {
        [DataMember]
        public string FileName { get; set; }

        [DataMember]
        public byte[] FileData { get; set; }

        [DataMember]
        public Player Sender { get; set; }

        [DataMember]
        public Player Recipient { get; set; }

        public SharedFile(string fileName, byte[] fileData, Player sender, Player recipient)
        {
            FileName = fileName;
            FileData = fileData;
            Sender = sender;
            Recipient = recipient;
        }
    }
}