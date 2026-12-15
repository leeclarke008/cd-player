using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio.Wave;

namespace cdplayer.Models
{
    public class CD
    {
        public CD(string label, string filePath, string cdImage)
        {
            this.Label = label;
            this.Audio = new AudioFileReader(filePath);
            this.CDImage = cdImage;
        }
        
        public string Label { get; private set; }

        public AudioFileReader Audio { get; private set; }

        public string CDImage { get; private set; }
    }
}
