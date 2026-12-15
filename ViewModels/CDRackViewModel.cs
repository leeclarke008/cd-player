using cdplayer.Boilerplate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using NAudio.Wave;
using System.Windows.Input;
using System.Diagnostics;
using System.Security.Policy;
using System.IO;
using cdplayer.Models;

namespace cdplayer.ViewModels
{
    public class CDRackViewModel : ViewModel
    {
        public List<CD> CDs { get; set; }

        public ICommand SelectCommand { get; }
        public event EventHandler Selected;

        private CD _selectedCD;
        public CD SelectedCD
        {
            get => _selectedCD;
            set
            {
                if (_selectedCD != value)
                {
                    _selectedCD = value;
                    RaisePropertyChanged();
                }
            }
        }

        private bool _isCDSelected = false;
        public bool IsCDSelected
        {
            get => _isCDSelected;
            set
            {
                _isCDSelected= value;
                CommandManager.InvalidateRequerySuggested();
                RaisePropertyChanged();
            }
        }

        public CDRackViewModel()
        {
            string dir = AppContext.BaseDirectory;
            string audio = $"{dir}\\Assets\\Audio";
            string images = $"{dir}\\Assets\\Images";

            CDs = new List<CD>()
            {
                new CD("Disco",
                        $"{audio}\\disco.mp3",
                        $"{images}\\vinyl-blue.png"),
                new CD("Techno",
                        $"{audio}\\techno.mp3",
                        $"{images}\\vinyl-grey.png"),
                new CD("Jazz",
                        $"{audio}\\Jazz.mp3",
                        $"{images}\\vinyl-groovy.png"),
                new CD("Blues",
                        $"{audio}\\blues.mp3",
                        $"{images}\\vinyl-orange.png"),
                new CD("Lift music",
                        $"{audio}\\lift-music.mp3",
                        $"{images}\\vinyl-red.png"),
                new CD("Soft piano",
                        $"{audio}\\soft-piano.mp3",
                        $"{images}\\vinyl-yellow.png")
            };

            SelectedCD = null;

            SelectCommand = new RelayCommand<CD>(SelectCD);
        }

        private void SelectCD(CD selectedCD)
        {
            SelectedCD = null;
            SelectedCD = selectedCD;
            IsCDSelected = true;
            Debug.WriteLine(SelectedCD.Label);
            Debug.WriteLine(Directory.GetCurrentDirectory());
            Selected?.Invoke(this, EventArgs.Empty);
        }
    }
}
