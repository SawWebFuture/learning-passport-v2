using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Windows.Devices.Enumeration;
using Windows.Devices.WiFiDirect;
using Windows.Foundation;
using Windows.Networking.Sockets;
using Windows.UI.Core;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace Wifi
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private static readonly string ssidSetting = "ssid";
        private static readonly string passphraseSetting = "passphrase";
        private static Windows.Storage.ApplicationDataContainer localSettings = Windows.Storage.ApplicationData.Current.LocalSettings;
        

        private ObservableCollection<ConnectedDevice> ConnectedDevices = new ObservableCollection<ConnectedDevice>();
        WiFiDirectAdvertisementPublisher _publisher;
        WiFiDirectConnectionListener _listener;
        List<WiFiDirectInformationElement> _informationElements = new List<WiFiDirectInformationElement>();
        ConcurrentDictionary<StreamSocketListener, WiFiDirectDevice> _pendingConnections = new ConcurrentDictionary<StreamSocketListener, WiFiDirectDevice>();

        public LogViewModel ViewModel { get; set; }

        public MainPage()
        {
            this.InitializeComponent();
            this.ViewModel = new LogViewModel();
            this.DataContext = this.ViewModel;
            string _ssid = (string)localSettings.Values[ssidSetting];
            if(_ssid != null)
            {
                txtSsid.Text = _ssid;
            }
            string _passphrase = (string)localSettings.Values[passphraseSetting];
            if (_passphrase != null)
            {
                txtPassphrase.Text = _passphrase;
            }

            ApplicationView.PreferredLaunchViewSize = new Size(490, 670);
            ApplicationView.PreferredLaunchWindowingMode = ApplicationViewWindowingMode.PreferredLaunchViewSize;
        }

        private void Button_Start(object sender, RoutedEventArgs e)
        {
            _publisher = new WiFiDirectAdvertisementPublisher();
            _publisher.StatusChanged += OnStatusChanged;

            _listener = new WiFiDirectConnectionListener();

            try
            {
                _listener.ConnectionRequested += OnConnectionRequested;
            }
            catch (Exception ex)
            {
                log($"\nError preparing Advertisement: {ex}");
                return;
            }

            _publisher.Advertisement.ListenStateDiscoverability = WiFiDirectAdvertisementListenStateDiscoverability.Intensive;
            _publisher.Advertisement.IsAutonomousGroupOwnerEnabled = true;
            _publisher.Advertisement.LegacySettings.IsEnabled = true;
            if (!String.IsNullOrEmpty(txtPassphrase.Text))
            {
                localSettings.Values[passphraseSetting] = txtPassphrase.Text;
                var creds = new Windows.Security.Credentials.PasswordCredential();
                creds.Password = txtPassphrase.Text;
                _publisher.Advertisement.LegacySettings.Passphrase = creds;
            }

            if (!String.IsNullOrEmpty(txtSsid.Text))
            {
                localSettings.Values[ssidSetting] = txtSsid.Text;
                _publisher.Advertisement.LegacySettings.Ssid = txtSsid.Text;
            }

            foreach (WiFiDirectInformationElement informationElement in _informationElements)
            {
                _publisher.Advertisement.InformationElements.Add(informationElement);
            }

            _publisher.Start();

            if (_publisher.Status == WiFiDirectAdvertisementPublisherStatus.Started)
            {
                start.IsEnabled = false;
                stop.IsEnabled = true;
                log("Wifi hotspot started.");
            }
            else
            {
                log($"Advertisement failed to start. Status is {_publisher.Status}");
            }
        }


        public void log(string strMessage)
        {
            // If called from the UI thread, then update immediately.
            // Otherwise, schedule a task on the UI thread to perform the update.
            if (Dispatcher.HasThreadAccess)
            {
                showLog(strMessage);
            }
            else
            {
                var task = Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () => showLog(strMessage));
            }
        }

        public void showLog(string strMessage)
        {
            ViewModel.Log = strMessage;
        }

        private void Button_Stop(object sender, RoutedEventArgs e)
        {
            _publisher.Stop();
            log("Wifi hotspot stopped.\n");
            
            _publisher.StatusChanged -= OnStatusChanged;
            _listener.ConnectionRequested -= OnConnectionRequested;
            _informationElements.Clear();

            stop.IsEnabled = false;
            start.IsEnabled = true;
        }
        
        private async void OnStatusChanged(WiFiDirectAdvertisementPublisher sender, WiFiDirectAdvertisementPublisherStatusChangedEventArgs statusEventArgs)
        {
            if (statusEventArgs.Status == WiFiDirectAdvertisementPublisherStatus.Started)
            {
                await Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () =>
                {
                    if (sender.Advertisement.LegacySettings.IsEnabled)
                    {
                        // Show the autogenerated passphrase and SSID.
                        if (String.IsNullOrEmpty(txtPassphrase.Text))
                        {
                            txtPassphrase.Text = _publisher.Advertisement.LegacySettings.Passphrase.Password;
                        }

                        if (String.IsNullOrEmpty(txtSsid.Text))
                        {
                            txtSsid.Text = _publisher.Advertisement.LegacySettings.Ssid;
                        }
                    }
                });
            }

            log($"Advertisement: Status: {statusEventArgs.Status}, State: {statusEventArgs.Error}");
            return;
        }

        private async void OnConnectionRequested(WiFiDirectConnectionListener sender, WiFiDirectConnectionRequestedEventArgs connectionEventArgs)
        {
            WiFiDirectConnectionRequest connectionRequest = connectionEventArgs.GetConnectionRequest();
            bool success = await Dispatcher.RunTaskAsync(async () =>
            {
                return await HandleConnectionRequestAsync(connectionRequest);
            });

            if (!success)
            {
                // Decline the connection request
                log($"Connection request from {connectionRequest.DeviceInformation.Name} was declined");
                connectionRequest.Dispose();
            }
        }

        private async Task<bool> HandleConnectionRequestAsync(WiFiDirectConnectionRequest connectionRequest)
        {
            string deviceName = connectionRequest.DeviceInformation.Name;

            bool isPaired = (connectionRequest.DeviceInformation.Pairing?.IsPaired == true) ||
                            (await IsAepPairedAsync(connectionRequest.DeviceInformation.Id));

            //// Show the prompt only in case of WiFiDirect reconnection or Legacy client connection.
            if (isPaired)
            {
                log($"Connection request received from {deviceName}");
            }

            log($"Connecting to {deviceName}...");

            WiFiDirectDevice wfdDevice = null;
            try
            {
                // IMPORTANT: FromIdAsync needs to be called from the UI thread
                wfdDevice = await WiFiDirectDevice.FromIdAsync(connectionRequest.DeviceInformation.Id);
            }
            catch (Exception ex)
            {
                log($"\nException in FromIdAsync: {ex}");
                return false;
            }

            // Register for the ConnectionStatusChanged event handler
            wfdDevice.ConnectionStatusChanged += OnConnectionStatusChanged;

            var listenerSocket = new StreamSocketListener();

            // Save this (listenerSocket, wfdDevice) pair so we can hook it up when the socket connection is made.
            _pendingConnections[listenerSocket] = wfdDevice;

            var EndpointPairs = wfdDevice.GetConnectionEndpointPairs();

            listenerSocket.ConnectionReceived += OnSocketConnectionReceived;

            log($"listening on IP Address: {EndpointPairs[0].LocalHostName}");
            return true;
        }

        private async Task<bool> IsAepPairedAsync(string deviceId)
        {
            List<string> additionalProperties = new List<string>();
            additionalProperties.Add("System.Devices.Aep.DeviceAddress");
            String deviceSelector = $"System.Devices.Aep.AepId:=\"{deviceId}\"";
            DeviceInformation devInfo = null;

            try
            {
                devInfo = await DeviceInformation.CreateFromIdAsync(deviceId, additionalProperties);
            }
            catch (Exception ex)
            {
                log("\nDeviceInformation.CreateFromIdAsync threw an exception: " + ex.Message);
            }

            if (devInfo == null)
            {
                log("Device Information is null");
                return false;
            }

            deviceSelector = $"System.Devices.Aep.DeviceAddress:=\"{devInfo.Properties["System.Devices.Aep.DeviceAddress"]}\"";
            DeviceInformationCollection pairedDeviceCollection = await DeviceInformation.FindAllAsync(deviceSelector, null, DeviceInformationKind.Device);
            return pairedDeviceCollection.Count > 0;
        }

        private void OnConnectionStatusChanged(WiFiDirectDevice sender, object arg)
        {
            log($"Connection status changed: {sender.ConnectionStatus}");

            if (sender.ConnectionStatus == WiFiDirectConnectionStatus.Disconnected)
            {
                // TODO: Should we remove this connection from the list?
                // (Yes, probably.)
            }
        }

        private void OnSocketConnectionReceived(StreamSocketListener sender, StreamSocketListenerConnectionReceivedEventArgs args)
        {
            var task = Dispatcher.RunAsync(CoreDispatcherPriority.Normal, async () =>
            {
                log("Connecting to remote side on L4 layer...");
                StreamSocket serverSocket = args.Socket;

                SocketReaderWriter socketRW = new SocketReaderWriter(serverSocket);
                // The first message sent is the name of the connection.
                string message = await socketRW.ReadMessageAsync();

                // Find the pending connection and add it to the list of active connections.
                WiFiDirectDevice wfdDevice;
                if (_pendingConnections.TryRemove(sender, out wfdDevice))
                {
                    ConnectedDevices.Add(new ConnectedDevice(message, wfdDevice, socketRW));
                }

                while (message != null)
                {
                    message = await socketRW.ReadMessageAsync();
                }
            });
        }
    }
}
