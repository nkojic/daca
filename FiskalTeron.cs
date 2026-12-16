using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfAmsterdam
{
    public static class FiskalTeron
    {
        public static async Task<string> SendInvoiceAsync(Invoice invoice)
        {
            string apiKey = ConfigurationManager.AppSettings["apiKey"]; ;
            string serialNumber = ConfigurationManager.AppSettings["serialNumber"]; ;
            string requestId = "12345";
            string responseBody = string.Empty;

            string json = """
            {
                "invoiceRequest": {
                    "invoiceType": "Normal",
                    "transactionType": "Sale",
                    "payment": [
                        {
                            "amount": 100.00,
                            "paymentType": "Cash"
                        }
                    ],
                    "items": [
                        {
                            "name": "Artikl 1",
                            "labels": [
                                "Ж"
                            ],
                            "totalAmount": 100.00,
                            "unitPrice": 50.00,
                            "quantity": 2.000
                        }
                    ],
                    "cashier": "Teron"
                }
            }
            """;

            try
            {
                //Debug.WriteLine("========================================");
                //Debug.WriteLine("START");
                json = JsonConvert.SerializeObject(invoice);
                var handler = new SocketsHttpHandler
                {
                    ConnectTimeout = TimeSpan.FromSeconds(10),

                    ConnectCallback = async (context, cancellationToken) =>
                    {
                        string host = context.DnsEndPoint.Host;
                        int port = context.DnsEndPoint.Port;

                        //Debug.WriteLine($"A. Resolving host: {host}");

                        // Koristimo sinhroni DNS jer je asinhroni DNS kod vas pravio problem.
                        IPAddress[] addresses = Dns.GetHostAddresses(host);

                        //Debug.WriteLine("B. DNS RESOLVED");

                        //foreach (IPAddress address in addresses)
                        //{
                        //    Debug.WriteLine(
                        //        $"   IP: {address} - {address.AddressFamily}");
                        //}

                        // Preferiramo IPv4 adresu.
                        IPAddress? ip = addresses.FirstOrDefault(
                            x => x.AddressFamily == AddressFamily.InterNetwork);

                        // Ako nema IPv4, uzmi prvu raspoloživu adresu.
                        ip ??= addresses.FirstOrDefault();

                        if (ip == null)
                        {
                            throw new Exception(
                                $"DNS resolution failed for {host}");
                        }

                        //Debug.WriteLine(
                        //    $"C. Connecting to {ip}:{port}");

                        var socket = new Socket(
                            ip.AddressFamily,
                            SocketType.Stream,
                            ProtocolType.Tcp);

                        try
                        {
                            await socket.ConnectAsync(
                                new IPEndPoint(ip, port),
                                cancellationToken);

                            //Debug.WriteLine("D. TCP CONNECTED");

                            return new NetworkStream(
                                socket,
                                ownsSocket: true);
                        }
                        catch (Exception ex)
                        {
                            //Debug.WriteLine(
                            //    $"TCP ERROR: {ex}");

                            socket.Dispose();
                            throw;
                        }
                    }
                };

                using var client = new HttpClient(handler)
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };

                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://pos.teron.rs/api/invoices");

                // Forsiramo HTTP/1.1
                request.Version = HttpVersion.Version11;
                request.VersionPolicy =
                    HttpVersionPolicy.RequestVersionExact;

                // Isključujemo Expect: 100-continue
                request.Headers.ExpectContinue = false;

                // Authorization
                request.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        apiKey);

                // Teron Serial Number
                request.Headers.TryAddWithoutValidation(
                    "X-Teron-SerialNumber",
                    serialNumber);

                // RequestId
                request.Headers.TryAddWithoutValidation(
                    "RequestId",
                    requestId);

                // JSON body
                request.Content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                //Debug.WriteLine("1. BEFORE SendAsync");

                using HttpResponseMessage response =
                    await client.SendAsync(
                        request,
                        HttpCompletionOption.ResponseHeadersRead);

                //Debug.WriteLine("2. RESPONSE RECEIVED");

                //Debug.WriteLine(
                //    $"HTTP STATUS: {(int)response.StatusCode} " +
                //    $"{response.StatusCode}");

                responseBody = await response.Content.ReadAsStringAsync();

                //Debug.WriteLine("3. BODY RECEIVED");

                //Debug.WriteLine("RESPONSE BODY:");
                //Debug.WriteLine(responseBody);

                //MessageBox.Show(
                //    $"HTTP {(int)response.StatusCode}\n\n{responseBody}",
                //    "Teron API",
                //    MessageBoxButton.OK,
                //    MessageBoxImage.Information);
            }
            catch (OperationCanceledException ex)
            {
                Debug.WriteLine("TIMEOUT / CANCELLED");
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    $"Timeout:\n{ex.Message}",
                    "Teron API",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine("HTTP ERROR");
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    $"HTTP error:\n{ex.Message}",
                    "Teron API",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GENERAL ERROR");
                Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    ex.ToString(),
                    "Teron API",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            //Debug.WriteLine("END");
            //Debug.WriteLine("========================================");
            return responseBody;
        }
    }
}
