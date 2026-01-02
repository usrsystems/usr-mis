using Android.Content;
using Android.Net.Wifi;
using MessagePack;
using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;
using System.Text;
using QA.Mobile.Database;
using QA.Mobile.Helpers;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Platforms.Android
{
    public class PeerToPeerSenderService
    {

        private TcpListener? _listener;

        private CancellationTokenSource _cts = new();
        public HouseholdProcessingService _householdservice;
        public PeerToPeerSenderService()
        {
            _householdservice = new HouseholdProcessingService(ApiService.Instance);
        }


        public async Task StartPeerToPeerConnectionAsync(int port = 5555)
        {
            var wifiIp = GetHotspotIpAddress(); // Get the IP address of the hotspot
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();

            var listening = $"Listening on {wifiIp}:{port}...";

            while (!_cts.IsCancellationRequested)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync(_cts.Token);
                    Console.WriteLine("Incoming connection accepted.");
                    _ = Task.Run(() => HandleClientAsync(client, _cts.Token));

                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Listener error: {ex.Message}");
                }
            }
        }

        public string? GetHotspotIpAddress()
        {
            try
            {
                var context = Platform.CurrentActivity ?? Platform.AppContext;

                var wifiManager = (WifiManager)context.GetSystemService(Context.WifiService);

                var dhcpInfo = wifiManager?.DhcpInfo;

                if (dhcpInfo != null)
                {
                    int ip = dhcpInfo.Gateway;

                    byte[] ipBytes = BitConverter.GetBytes(ip);

                    return new IPAddress(ipBytes).ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting hotspot IP address: {ex.Message}");

            }

            return null;
        }


        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            DataExchangeResponse response = new();
            using var stream = client.GetStream();
            try
            {
                client.ReceiveTimeout = 10000;
                // 1. Read header
                byte[] lengthBytes = new byte[4];
                int headerRead = await stream.ReadAsync(lengthBytes.AsMemory(0, 4), token);
                if (headerRead < 4)
                {
                    response.Error = "Partial Data Received";
                    response.ErrorDescription = "Received Partial Data. Ensure you are sharing data to the assigned Supervisor and try again.";
                    // Send error response
                    string errorJson = JsonConvert.SerializeObject(response);
                    var errorResponse = Encoding.UTF8.GetBytes(errorJson);
                    await stream.WriteAsync(errorResponse.AsMemory(), token);
                    return;
                }

                int length = BitConverter.ToInt32(lengthBytes, 0);

                // 2. Read payload
                byte[] buffer = new byte[length];
                int totalRead = 0;
                while (totalRead < length)
                {
                    int bytesRead = await stream.ReadAsync(buffer.AsMemory(totalRead, length - totalRead), token);
                    if (bytesRead == 0)
                    {
                        response.Error = "Connection Lost";
                        response.ErrorDescription = "Connection was lost while receiving data. Please try again.";

                        //Serialize + compress
                        var raw = MessagePackSerializer.Serialize(response, MessagePack.Resolvers.ContractlessStandardResolver.Options);
                        var compressed = CompressionUtils.Compress(raw);
                        byte[] feedbacklengthBytes = BitConverter.GetBytes(compressed.Length);
                        //Send header
                        await stream.WriteAsync(feedbacklengthBytes, 0, 4);
                        //Send payload
                        await stream.WriteAsync(compressed, 0, compressed.Length);
                        return;
                    }

                    totalRead += bytesRead;
                }

                // 3. Decompress and Deserialize
                byte[] decompressed = CompressionUtils.Decompress(buffer);
                var data = MessagePackSerializer.Deserialize<DataExchangeResponse>(decompressed, MessagePack.Resolvers.ContractlessStandardResolver.Options);

                //check the Enumerator Details & the Devices used to share data
                if (data?.SecurityDetails == null)
                {
                    response.Error= "Security Error";
                    response.ErrorDescription = "Security details are not valid.The data shared is not valid as it is missing data sharing security details. Please check the device and try again.";
                    //Serialize + compress
                    var raw = MessagePackSerializer.Serialize(response, MessagePack.Resolvers.ContractlessStandardResolver.Options);
                    var compressed = CompressionUtils.Compress(raw);
                    byte[] feedbacklengthBytes = BitConverter.GetBytes(compressed.Length);
                    //Send header
                    await stream.WriteAsync(feedbacklengthBytes, 0, 4);
                    //Send payload
                    await stream.WriteAsync(compressed, 0, compressed.Length);
                    return;
                }

                //get the device details and enumerator etails
                var enumerator =App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", data?.SecurityDetails.UserName);
                if (enumerator == null)
                {
                    response.Error= "Security Error";
                    response.ErrorDescription= "Enumerator details are not valid.You are not allowed to share data with any other supervisor other than your assigned supervisor.Ensure you are sharing data to the assigned Supervisor and please try again.";
                 
                    //Serialize + compress
                    var raw = MessagePackSerializer.Serialize(response, MessagePack.Resolvers.ContractlessStandardResolver.Options);
                    var compressed = CompressionUtils.Compress(raw);
                    byte[] feedbacklengthBytes = BitConverter.GetBytes(compressed.Length);
                    //Send header
                    await stream.WriteAsync(feedbacklengthBytes, 0, 4);
                    //Send payload
                    await stream.WriteAsync(compressed, 0, compressed.Length);
                    return;
                }

                
                // 3. Process the household or declined household
                if (data?.Household != null)
                {
                    response = await _householdservice.ProccesesSharedHousehold(data.Household);
                }
                else if (data?.DeclinedHousehold != null)
                {
                    response = await _householdservice.ProcesessDeclinedHousehold(data.DeclinedHousehold);
                }
                else if (data?.RejectedHouseholds != null)
                {
                    // Delete rejected households from local database
                    foreach (var household in data.RejectedHouseholds)
                    {
                        var existingHousehold =  await App.Database.GetTableRowAsync<Registration>("Registration", "UniqueId",household.UniqueId);
                        await _householdservice.DeleteHouseholdRecord(existingHousehold);
                    }
                }


                //get rejected household data
                if (data?.EnumeratorUserName != null)
                {
                    response.RejectedHouseholds = await _householdservice.GetEnumeratorRejectedHouseholds(data.EnumeratorUserName);
                }
                // 4. Serialize, Compress, and Send ACK response using MessagePack
                var responseRaw = MessagePackSerializer.Serialize(response, MessagePack.Resolvers.ContractlessStandardResolver.Options);
                var responseCompressed = CompressionUtils.Compress(responseRaw);
                byte[] responselengthBytes = BitConverter.GetBytes(responseCompressed.Length);

                // Send 4-byte length header
                await stream.WriteAsync(responselengthBytes, 0, 4, token);
                // Send compressed response payload
                await stream.WriteAsync(responseCompressed, 0, responseCompressed.Length, token);
            }
            catch (Exception ex)
            {
                response.Error = "Handle Client Error";
                response.ErrorDescription = $"Connection was lost while sending data. Reason: {ex.Message}";
                //Serialize + compress
                var raw = MessagePackSerializer.Serialize(response, MessagePack.Resolvers.ContractlessStandardResolver.Options);
                var compressed = CompressionUtils.Compress(raw);
                byte[] feedbacklengthBytes = BitConverter.GetBytes(compressed.Length);
                //Send header
                await stream.WriteAsync(feedbacklengthBytes, 0, 4);
                //Send payload
                await stream.WriteAsync(compressed, 0, compressed.Length);
                return;
            }
            finally
            {
                client.Close();
            }
        }
        public void Stop() => _listener?.Stop();
    }
}
