using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio.Wave;

namespace cdplayer.ViewModels
{
    // THIS SHOULD BE A MODEL
    
    public class CDViewModel
    {
        public CDViewModel(string songName, string artist, string length, string filePath, string cdImage)
        {
            this.SongName = songName;
            this.Artist = artist;
            this.Length = length;
            this.Audio = new AudioFileReader(filePath);
            this.CDImage = cdImage;
        }
        
        public string SongName { get; private set; }

        public string Artist { get; private set; }

        public string Length { get; private set; }

        public AudioFileReader Audio { get; private set; }

        public string CDImage { get; private set; }
    }
}
