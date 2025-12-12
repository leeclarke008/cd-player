using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using NAudio.Wave;

namespace cdplayer.ViewModels
{
    public class MainViewModel
    {
        public ControlsViewModel ControlsViewModel { get; set; }
        public CDRackViewModel CDRackViewModel { get; set; }
        public SpeakerViewModel SpeakerViewModel { get; set; }
        public TrayViewModel TrayViewModel { get; set; }

        WaveOutEvent Track = new WaveOutEvent();


        public MainViewModel()
        {
            ControlsViewModel = new ControlsViewModel();
            CDRackViewModel = new CDRackViewModel();
            SpeakerViewModel = new SpeakerViewModel();
            TrayViewModel = new TrayViewModel();

            ControlsViewModel.Played += OnPlay;
            ControlsViewModel.Stopped += OnStop;
            ControlsViewModel.Paused += OnPause;
            ControlsViewModel.Restarted += OnPlaybackStoppedOrRestarted;
            CDRackViewModel.Selected += OnCDSelected;

            Track.PlaybackStopped += OnPlaybackStoppedOrRestarted;
        }

        private void OnPlay(object sender, EventArgs e)
        {
            if (CDRackViewModel.SelectedCD != null)
            {
                Track.Play();
            }
        }

        private void OnStop(object sender, EventArgs e)
        {
            Track.Stop();
        }

        private void OnPause(object sender, EventArgs e)
        {
            Track.Pause();
        }

        private void OnCDSelected(object sender, EventArgs e)
        {
            Track.Init(CDRackViewModel.SelectedCD.Audio);
        }

        private void OnPlaybackStoppedOrRestarted(object sender, EventArgs e)
        {
            if (ControlsViewModel.IsPaused)
            {
                CDRackViewModel.SelectedCD.Audio.Position = 0;
                Track.Play();
                ControlsViewModel.IsPlaying = true;
                ControlsViewModel.IsPaused = false;
            }
            else
            {
                CDRackViewModel.SelectedCD.Audio.Position = 0;
            }
        }
    }
}
