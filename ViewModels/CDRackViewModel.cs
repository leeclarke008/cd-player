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
            string dir = Directory.GetCurrentDirectory();
            string audio = $"{dir}\\Assets\\Audio";
            string images = $"{dir}\\Assets\\Images";

            CDs = new List<CD>()
            {
                new CD("Coin Keeps Falling",
                        "Operation 51",
                        "05:23",
                        $"{audio}\\Coin Keeps Falling.mp3",
                        $"{images}\\vinyl-blue.png"),
                new CD("One I Love",
                        "Clavery",
                        "03:16",
                        $"{audio}\\One I Love.mp3",
                        $"{images}\\vinyl-grey.png"),
                new CD("Royalty-Free Jazz",
                        "The Internet",
                        "02:07",
                        $"{audio}\\Jazz.mp3",
                        $"{images}\\vinyl-groovy.png"),
                new CD("Amygdala",
                        "Lee Clarke",
                        "06:15",
                        $"{audio}\\Amygdala.mp3",
                        $"{images}\\vinyl-orange.png"),
                new CD("Burn Another Day",
                        "Post-Operation 51",
                        "03:50",
                        $"{audio}\\Burn Another Day.mp3",
                        $"{images}\\vinyl-red.png"),
                new CD("Severed",
                        "Post-Operation 51",
                        "05:47",
                        $"{audio}\\Severed.mp3",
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
            Debug.WriteLine(SelectedCD.SongName);
            Debug.WriteLine(Directory.GetCurrentDirectory());
            Selected?.Invoke(this, EventArgs.Empty);
        }
    }
}
