using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace PLCService
{
    public partial class PLCService : ServiceBase
    {
        private CancellationTokenSource cts = new CancellationTokenSource();
        private Task serverTask;

        public PLCService()
        {
            InitializeComponent();
            this.ServiceName = "PLCService";
        }

        protected override void OnStart(string[] args)
        {
            serverTask = Task.Run(() => StartNamedPipeServer(cts.Token));
        }

        protected override void OnStop()
        {
            cts.Cancel();
            serverTask?.Wait();
        }

        private void StartNamedPipeServer(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    using (var pipeServer = new NamedPipeServerStream("PLCServicePipe", PipeDirection.InOut, 1))
                    {
                        pipeServer.WaitForConnection();

                        using (var reader = new StreamReader(pipeServer))
                        using (var writer = new StreamWriter(pipeServer) { AutoFlush = true })
                        {
                            while (pipeServer.IsConnected && !token.IsCancellationRequested)
                            {
                                string requestJson = reader.ReadLine();
                                if (string.IsNullOrEmpty(requestJson))
                                    break;

                                try
                                {
                                    var request = JsonConvert.DeserializeObject<PLCRequest>(requestJson);
                                    var plc = new Puhasti.PLC_FINS(); // Loo PLC_FINS instants
                                    var response = ProcessRequest(plc, request);
                                    writer.WriteLine(JsonConvert.SerializeObject(response));
                                }
                                catch (Exception ex)
                                {
                                    writer.WriteLine(JsonConvert.SerializeObject(new PLCResponse { Error = ex.Message }));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Logi viga (nt sündmuste logisse)
                EventLog.WriteEntry("PLCService", $"Viga nimega toru serveris: {ex.Message}", EventLogEntryType.Error);
            }
        }

        private PLCResponse ProcessRequest(Puhasti.PLC plc, PLCRequest request)
        {
            try
            {
                switch (request.Method)
                {
                    case "LoeInt":
                        return new PLCResponse { Result = plc.LoeInt(request.Address) };
                    case "LoeBit":
                        return new PLCResponse { Result = plc.LoeBit(request.Address) };
                    case "LoeFloat":
                        return new PLCResponse { Result = plc.LoeFloat(request.Address) };
                    case "LoeDInt":
                        return new PLCResponse { Result = plc.LoeDInt(request.Address) };
                    case "LoeString":
                        return new PLCResponse { Result = plc.LoeString(request.Address, request.Length) };
                    case "KirjutaInt":
                        return new PLCResponse { Result = plc.KirjutaInt(request.Address, request.Value) };
                    case "KirjutaBit":
                        return new PLCResponse { Result = plc.KirjutaBit(request.Address, bool.Parse(request.Value)) };
                    case "KirjutaFloat":
                        return new PLCResponse { Result = plc.KirjutaFloat(request.Address, request.Value) };
                    case "KirjutaDInt":
                        return new PLCResponse { Result = plc.KirjutaDInt(request.Address, request.Value) };
                    case "KirjutaString":
                        return new PLCResponse { Result = plc.KirjutaString(request.Address, request.Length, request.Value) };
                    default:
                        return new PLCResponse { Error = "Tundmatu meetod" };
                }
            }
            catch (Exception ex)
            {
                return new PLCResponse { Error = ex.Message };
            }
        }
    }

    public class PLCRequest
    {
        public string Method { get; set; }
        public string Address { get; set; }
        public string Value { get; set; }
        public int Length { get; set; }
    }

    public class PLCResponse
    {
        public object Result { get; set; }
        public string Error { get; set; }
    }
}