using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using cdplayer.Boilerplate;
using cdplayer.Models;

namespace cdplayer.ViewModels
{
    public class ControlsViewModel : ViewModel
    {
        public List<ControlButton> Controls { get; private set; }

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
            Controls = new List<ControlButton>()
            {
                new ControlButton("Skip back"),
                new ControlButton("Restart"),
                new ControlButton("Stop"),
                new ControlButton("Play"),
                new ControlButton("Pause"),
                new ControlButton("Eject"),
                new ControlButton("Skip forward")
            };

            SkipBackCommand = new RelayCommand<ControlButton>(SkipBack, CanSkipBack);
            RestartCommand = new RelayCommand<ControlButton>(Restart, CanRestart);
            StopCommand = new RelayCommand<ControlButton>(Stop, CanStop);
            PlayCommand = new RelayCommand<ControlButton>(Play, CanPlay);
            PauseCommand = new RelayCommand<ControlButton>(Pause, CanPause);
            EjectCommand = new RelayCommand<ControlButton>(Eject, CanEject);
            SkipForwardCommand = new RelayCommand<ControlButton>(SkipForward, CanSkipForward);
        }

        private void SkipBack(ControlButton button)
        {

        }

        private bool CanSkipBack(ControlButton button)
        {
            return Controls is List<ControlButton>; // PLACEHOLDER - REPLACE AT SOME POINT
        }

        private void Restart(ControlButton button)
        {
            Restarted?.Invoke(this, EventArgs.Empty);
        }

        private bool CanRestart(ControlButton button)
        {
            return IsPlaying || IsPaused;
        }

        private void Stop(ControlButton button)
        {
            Stopped?.Invoke(this, EventArgs.Empty);
            IsPlaying = false;
            IsPaused = false;
        }

        private bool CanStop(ControlButton button)
        {
            return IsPlaying || IsPaused;
        }

        private void Play(ControlButton button)
        {
            IsPlaying = true;
            IsPaused = false;
            Played?.Invoke(this, EventArgs.Empty);
        }

        private bool CanPlay(ControlButton button)
        {
            return !IsPlaying;
        }

        private void Pause(ControlButton button)
        {
            IsPlaying = false;
            IsPaused = true;
            Paused?.Invoke(this, EventArgs.Empty);
        }

        private bool CanPause(ControlButton button)
        {
            return IsPlaying;
        }

        private void Eject(ControlButton button)
        {
        }

        private bool CanEject(ControlButton button)
        {
            return Controls is List<ControlButton>; // PLACEHOLDER - REPLACE AT SOME POINT
        }

        private void SkipForward(ControlButton button)
        {

        }

        private bool CanSkipForward(ControlButton button)
        {
            return Controls is List<ControlButton>; // PLACEHOLDER - REPLACE AT SOME POINT
        }
    }
}
