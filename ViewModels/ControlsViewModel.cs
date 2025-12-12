using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using cdplayer.Boilerplate;

namespace cdplayer.ViewModels
{
    public class ControlsViewModel : ViewModel
    {
        public List<ButtonViewModel> Controls { get; private set; }

        public ICommand SkipBackCommand { get; }
        public ICommand RestartCommand { get; }
        public ICommand StopCommand { get; }
        public ICommand PlayCommand { get; }
        public ICommand PauseCommand { get; }
        public ICommand EjectCommand { get; }
        public ICommand SkipForwardCommand { get; }

        public event EventHandler Played;
        public event EventHandler Paused;
        public event EventHandler Stopped;
        public event EventHandler Restarted;

        // MOVE TO CDVIEWMODEL WHEN IT IS MADE
        private bool _isPlaying = false;
        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                _isPlaying = value;
                CommandManager.InvalidateRequerySuggested();
                RaisePropertyChanged();
            }
        }

        // MOVE TO CDVIEWMODEL WHEN IT IS MADE
        private bool _isStopped = false;
        public bool IsStopped
        {
            get => _isStopped;
            set
            {
                _isStopped = value;
                CommandManager.InvalidateRequerySuggested();
                RaisePropertyChanged();
            }
        }

        // MOVE TO CDVIEWMODEL WHEN IT IS MADE
        private bool _isPaused = false;
        public bool IsPaused
        {
            get => _isPaused;
            set
            {
                _isPaused = value;
                CommandManager.InvalidateRequerySuggested();
                RaisePropertyChanged();
            }
        }


        public ControlsViewModel()
        {
            Controls = new List<ButtonViewModel>()
            {
                new ButtonViewModel("Skip back"),
                new ButtonViewModel("Restart"),
                new ButtonViewModel("Stop"),
                new ButtonViewModel("Play"),
                new ButtonViewModel("Pause"),
                new ButtonViewModel("Eject"),
                new ButtonViewModel("Skip forward")
            };

            SkipBackCommand = new RelayCommand<ButtonViewModel>(SkipBack, CanSkipBack);
            RestartCommand = new RelayCommand<ButtonViewModel>(Restart, CanRestart);
            StopCommand = new RelayCommand<ButtonViewModel>(Stop, CanStop);
            PlayCommand = new RelayCommand<ButtonViewModel>(Play, CanPlay);
            PauseCommand = new RelayCommand<ButtonViewModel>(Pause, CanPause);
            EjectCommand = new RelayCommand<ButtonViewModel>(Eject, CanEject);
            SkipForwardCommand = new RelayCommand<ButtonViewModel>(SkipForward, CanSkipForward);
        }

        private void SkipBack(ButtonViewModel button)
        {

        }

        private bool CanSkipBack(ButtonViewModel button)
        {
            return Controls is List<ButtonViewModel>; // PLACEHOLDER - REPLACE AT SOME POINT
        }

        private void Restart(ButtonViewModel button)
        {
            Restarted?.Invoke(this, EventArgs.Empty);
        }

        private bool CanRestart(ButtonViewModel button)
        {
            return IsPlaying || IsPaused;
        }

        private void Stop(ButtonViewModel button)
        {
            Stopped?.Invoke(this, EventArgs.Empty);
            IsPlaying = false;
            IsPaused = false;
        }

        private bool CanStop(ButtonViewModel button)
        {
            return IsPlaying || IsPaused;
        }

        private void Play(ButtonViewModel button)
        {
            IsPlaying = true;
            IsPaused = false;
            Played?.Invoke(this, EventArgs.Empty);
        }

        private bool CanPlay(ButtonViewModel button)
        {
            return !IsPlaying;
        }

        private void Pause(ButtonViewModel button)
        {
            IsPlaying = false;
            IsPaused = true;
            Paused?.Invoke(this, EventArgs.Empty);
        }

        private bool CanPause(ButtonViewModel button)
        {
            return IsPlaying;
        }

        private void Eject(ButtonViewModel button)
        {
        }

        private bool CanEject(ButtonViewModel button)
        {
            return Controls is List<ButtonViewModel>; // PLACEHOLDER - REPLACE AT SOME POINT
        }

        private void SkipForward(ButtonViewModel button)
        {

        }

        private bool CanSkipForward(ButtonViewModel button)
        {
            return Controls is List<ButtonViewModel>; // PLACEHOLDER - REPLACE AT SOME POINT
        }
    }
}
