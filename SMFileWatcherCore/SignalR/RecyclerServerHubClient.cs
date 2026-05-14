using Microsoft.AspNet.SignalR.Client;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace SMFileWatcherCore.SignalR
{
    public class RecyclerServerHubClient : IDisposable
    {
        private HubConnection _hubConnection;
        private string _signalRUrl;
        private Timer _reconnectTimer;

        public IHubProxy HubProxy { get; set; }
        public event Action<string> OnMessage;

        public RecyclerServerHubClient(string url)
        {
            _signalRUrl = url;
            _reconnectTimer = new Timer(5000);
            _reconnectTimer.Elapsed += _reconnectTimer_Elapsed;
        }

        private async void _reconnectTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                _reconnectTimer.Stop();
                await _hubConnection.Start();
            }
            catch
            {
                // the hub connection state changed event will restart the timer
            }
        }

        public async Task StartConnection()
        {
            _hubConnection = new HubConnection(_signalRUrl, true);
            _hubConnection.Headers.Add("File-Watcher", "filewatcher");
            _hubConnection.StateChanged += _hubConnection_StateChanged;
            HubProxy = _hubConnection.CreateHubProxy("RecyclerServerHub");
            try
            {
                await _hubConnection.Start();
            }
            catch
            {

            }
        }

        private void _hubConnection_StateChanged(StateChange obj)
        {
            switch (obj.NewState)
            {
                case ConnectionState.Connecting:
                    OnMessage?.Invoke("SignalR Connecting!");
                    break;
                case ConnectionState.Connected:
                    OnMessage?.Invoke("SignalR Connected!");
                    if (_reconnectTimer.Enabled)
                        _reconnectTimer.Stop();
                    break;
                case ConnectionState.Reconnecting:
                    OnMessage?.Invoke("SignalR Reconnecting!");
                    if (_reconnectTimer.Enabled)
                        _reconnectTimer.Stop();
                    break;
                case ConnectionState.Disconnected:
                    OnMessage?.Invoke("SignalR Disconnected!");
                    if (!_reconnectTimer.Enabled)
                        _reconnectTimer.Start();
                    break;
            }
        }

        public void StopConnection()
        {
            _hubConnection.Stop();
        }

        public async Task ReportTouchActivity(string touchActivityJSON)
        {
            await HubProxy.Invoke("ReportTouchActivity", touchActivityJSON);
        }

        public void Dispose()
        {
            _hubConnection.Stop();
        }
    }
}
