using cdplayer.Boilerplate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace cdplayer.ViewModels
{
    public class SpeakerViewModel : ViewModel
    {
        public SpeakerViewModel()
        {
        }

        private bool _on = false;
        public bool On
        {
            get => _on;
            set
            {
                _on = value;
                CommandManager.InvalidateRequerySuggested();
                RaisePropertyChanged();
            }
        }
    }
}
