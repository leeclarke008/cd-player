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

namespace cdplayer.ViewModels
{
    public class CDRackViewModel : ViewModel
    {
        public List<CDViewModel> CDs { get; set; }

        public ICommand SelectCommand { get; }
        public event EventHandler Selected;

        private CDViewModel _selectedCD;
        public CDViewModel SelectedCD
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
            CDs = new List<CDViewModel>()
            {
                new CDViewModel("Coin Keeps Falling", "Operation 51", "05:23", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Audio\\Coin Keeps Falling.mp3", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Images\\vinyl-blue.png"),
                new CDViewModel("One I Love", "Clavery", "03:16", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Audio\\One I Love.mp3", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Images\\vinyl-grey.png"),
                new CDViewModel("Royalty-Free Jazz", "The Internet", "02:07", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Audio\\Jazz.mp3", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Images\\vinyl-groovy.png"),
                new CDViewModel("Amygdala", "Lee Clarke", "06:15", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Audio\\Amygdala.mp3", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Images\\vinyl-orange.png"),
                new CDViewModel("Burn Another Day", "Post-Operation 51", "03:50", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Audio\\Burn Another Day.mp3", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Images\\vinyl-red.png"),
                new CDViewModel("Severed", "Post-Operation 51", "05:47", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Audio\\Severed.mp3", "D:\\Projects\\lclarke\\fun-projects\\C#\\cdplayer\\Assets\\Images\\vinyl-yellow.png")
            };

            SelectedCD = null;

            SelectCommand = new RelayCommand<CDViewModel>(SelectCD);
        }

        private void SelectCD(CDViewModel selectedCD)
        {
            SelectedCD = selectedCD;
            IsCDSelected = true;
            Debug.WriteLine(SelectedCD.SongName);
            Selected?.Invoke(this, EventArgs.Empty);
        }
    }
}
