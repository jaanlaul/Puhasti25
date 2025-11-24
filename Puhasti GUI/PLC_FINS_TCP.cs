using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace FINS_Test
{
    public class PLC_FINS_TCP : PLC
    {
        static string ip = "192.168.0.10";
        static int serverPort = 9600;

        private TcpClient serverTcpClient = null;
        private NetworkStream serverStream = null;

        byte[] baidid = new byte[22];

        public PLC_FINS_TCP()
        {
            // PLCga suhtlemise paketi ettevalmistamine

            baidid[0] = 128; // icf
            baidid[1] = 0; // rsv
            baidid[2] = 2; // gct
            baidid[3] = 1; // dna
            baidid[4] = 10; // srv_node_no - da1 - ethernet unit fins node number
            baidid[5] = 0; // da2
            baidid[6] = 1; // sna
            baidid[7] = 0; // cli_node_no - sa1 - ws fins node number obtained
            baidid[8] = 0; // sa2
            baidid[9] = 1; // sid - counter/id
            baidid[10] = 1; // mrc - io käsk A
            baidid[11] = 0; // src - io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[12] = 0; // mälupiirkonna tüüp 48=CIO, 130=D
            baidid[13] = 0; // mäluaadress kõrgem
            baidid[14] = 0; // mäluaadress madalam
            baidid[15] = 0; // 0
            baidid[16] = 0; // kogus kõrvem
            baidid[17] = 0; // kogus madalam
            baidid[18] = 0;
            baidid[19] = 0;
            baidid[20] = 0;
            baidid[21] = 0;

            // ühenduse loomine
            //Connect();
        }

        public void Connect()
        {
            //IPEndPoint serverEndPoint = new IPEndPoint(serverIp, serverPort);

            try
            {
                //serverTcpClient = new TcpClient(serverEndPoint);

                if (serverTcpClient != null) serverTcpClient.Close();

                serverTcpClient = new TcpClient(ip, serverPort);
                serverStream = serverTcpClient.GetStream();
            }
            catch (SocketException e)
            {
                Console.WriteLine("Connect - " + e.ToString());
                //throw new Exception();
            }
        }

        public override int LoeInt(string Aadress)
        {
            int adr = 0;
            if (Aadress.Contains("D"))
            {
                baidid[12] = 130; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 178; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("H", ""));
            }
            else
            {
                baidid[12] = 176; // mälupiirkonna tüüp
                adr = int.Parse(Aadress);
            }

            baidid[11] = 1; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = 0;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 1; // kogus madalam

            Send(baidid, 18);
            byte[] tulemus = Receive();

            //if (tulemus.Length < 18) throw new InvalidDataException();

            return tulemus[0] * 256 + tulemus[1];
        }

        public override bool LoeBit(string Aadress)
        {
            int adr = 0;
            string[] osad = Aadress.Split(new char[] { '.' });
            byte bit = byte.Parse(osad[1]);

            if (Aadress.Contains("D"))
            {
                baidid[12] = 2;// mälupiirkonna tüüp
                adr = int.Parse(osad[0].Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 50; // mälupiirkonna tüüp
                adr = int.Parse(osad[0].Replace("H", ""));
            }
            else
            {
                baidid[12] = 48; // mälupiirkonna tüüp
                adr = int.Parse(osad[0]);
            }

            baidid[11] = 1; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = bit; // mäluaadress - bit
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 1; // kogus madalam

            Send(baidid, 18);
            byte[] tulemus = Receive();

            //if (tulemus.Length < 18) throw new InvalidDataException();

            return (tulemus[0] == 1);
        }

        public override float LoeFloat(string Aadress)
        {
            int adr = 0;
            if (Aadress.Contains("D"))
            {
                baidid[12] = 130; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 178; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("H", ""));
            }
            else
            {
                baidid[12] = 176; // mälupiirkonna tüüp
                adr = int.Parse(Aadress);
            }

            baidid[11] = 1; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = 0;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 2; // kogus madalam

            Send(baidid, 18);
            byte[] tulemus = Receive();

            //if (tulemus.Length < 18) throw new InvalidDataException();

            return BitConverter.ToSingle(new byte[] { tulemus[1], tulemus[0], tulemus[3], tulemus[2] }, 0);
        }

        public override int LoeDInt(string Aadress)
        {
            int adr = 0;
            if (Aadress.Contains("D"))
            {
                baidid[12] = 130; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 178; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("H", ""));
            }
            else
            {
                baidid[12] = 176; // mälupiirkonna tüüp
                adr = int.Parse(Aadress);
            }

            baidid[11] = 1; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = 0;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 2; // kogus madalam

            Send(baidid, 18);
            byte[] tulemus = Receive();

            //if (tulemus.Length < 18) throw new InvalidDataException();

            return tulemus[2] * 256 * 256 * 256 + tulemus[3] * 256 * 256 + tulemus[0] * 256 + tulemus[1];
        }

        public override bool KirjutaInt(string Aadress, string Väärtus)
        {
            int adr = 0;
            int val = int.Parse(Väärtus);

            if (Aadress.Contains("D"))
            {
                baidid[12] = 130; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 178; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("H", ""));
            }
            else
            {
                baidid[12] = 176; // mälupiirkonna tüüp
                adr = int.Parse(Aadress);
            }

            baidid[11] = 2; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = 0;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 1; // kogus madalam
            baidid[18] = Convert.ToByte(val / 256);  // väärtus kõrgem
            baidid[19] = Convert.ToByte(val - Convert.ToByte(val / 256) * 256); // väärtus madalam

            Send(baidid, 20);
            byte[] tulemus = Receive();

            return true;

        }

        public override bool KirjutaBit(string Aadress, bool Väärtus)
        {
            int adr = 0;
            byte val = (Väärtus ? (byte)1 : (byte)0);
            string[] osad = Aadress.Split(new char[] { '.' });
            byte bit = byte.Parse(osad[1]);

            if (Aadress.Contains("D"))
            {
                baidid[12] = 2;// mälupiirkonna tüüp
                adr = int.Parse(osad[0].Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 50; // mälupiirkonna tüüp
                adr = int.Parse(osad[0].Replace("H", ""));
            }
            else
            {
                baidid[12] = 48; // mälupiirkonna tüüp
                adr = int.Parse(osad[0]);
            }

            baidid[11] = 2; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = bit;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 1; // kogus madalam
            baidid[18] = val;  // väärtus kõrgem

            Send(baidid, 19);
            byte[] tulemus = Receive();

            return true;
        }

        public override bool KirjutaFloat(string Aadress, string Väärtus)
        {
            int adr = 0;
            float val = float.Parse(Väärtus.Replace('.', ','));

            if (Aadress.Contains("D"))
            {
                baidid[12] = 130; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 178; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("H", ""));
            }
            else
            {
                baidid[12] = 176; // mälupiirkonna tüüp
                adr = int.Parse(Aadress);
            }

            baidid[11] = 2; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = 0;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 2; // kogus madalam

            byte[] baix = BitConverter.GetBytes(val);
            baidid[18] = baix[1];  // väärtus kõrgem
            baidid[19] = baix[0]; // väärtus madalam
            baidid[20] = baix[3];  // väärtus kõrgem
            baidid[21] = baix[2]; // väärtus madalam

            Send(baidid, 22);
            byte[] tulemus = Receive();

            return true;
        }

        public override bool KirjutaDInt(string Aadress, string Väärtus)
        {
            int adr = 0;
            int val = int.Parse(Väärtus);

            if (Aadress.Contains("D"))
            {
                baidid[12] = 130; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("D", ""));
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 178; // mälupiirkonna tüüp
                adr = int.Parse(Aadress.Replace("H", ""));
            }
            else
            {
                baidid[12] = 176; // mälupiirkonna tüüp
                adr = int.Parse(Aadress);
            }

            baidid[11] = 2; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = 0;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = 2; // kogus madalam

            byte[] baix = BitConverter.GetBytes(val);
            baidid[18] = baix[1];  // väärtus kõrgem
            baidid[19] = baix[0]; // väärtus madalam
            baidid[20] = baix[3];  // väärtus kõrgem
            baidid[21] = baix[2]; // väärtus madalam

            Send(baidid, 22);
            byte[] tulemus = Receive();

            return true;
        }

        private void Send(byte[] data, int bytes)
        {
            Connect();
            //
            try
            {

                /*byte[] baidid = new byte[24];

                baidid[0] = 70;
                baidid[1] = 73;
                baidid[2] = 78;
                baidid[3] = 83;
                baidid[4] = 0;
                baidid[5] = 0;
                baidid[6] = 0;
                baidid[7] = 16;
                baidid[8] = 0;
                baidid[9] = 0;
                baidid[10] = 0;
                baidid[11] = 1;
                baidid[12] = 0;
                baidid[13] = 0;
                baidid[14] = 0;
                baidid[15] = 34;
                baidid[16] = 0;
                baidid[17] = 1;
                baidid[18] = 4;
                baidid[19] = 0;
                baidid[20] = 0;
                baidid[21] = 0;
                baidid[22] = 0;
                baidid[23] = 10;

                serverStream.Write(baidid, 0, 24);
                serverStream.Flush();
                
                byte[] welcome = Receive();*/

                serverStream.Write(data, 0, bytes);
                serverStream.Flush();



                byte[] welcome = Receive();
                
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Disconnected vms");
            }
        }

        private byte[] Receive()
        {


            try
            {


                int BUFFER_SIZE = 100;

                byte[] buffer = new byte[BUFFER_SIZE];
                int bytesRead = 0;

                serverStream.ReadTimeout = 500;
                int bait = serverStream.ReadByte();
                while (bait != -1)
                {
                    buffer[bytesRead] = (byte)bait;
                    bytesRead++;
                    bait = serverStream.ReadByte();
                }

                if (bytesRead > 0)
                {
                    Console.WriteLine("Data " + bytesRead.ToString());
                    return buffer;
                } 
                else 
                {
                    //return buffer;
                    Console.WriteLine("No data");
                    return buffer;
                    throw new InvalidDataException();
                }

                //return udp.Receive(ref endpoint);


                /**var asyncResult = udp.BeginReceive(null, null);
                asyncResult.AsyncWaitHandle.WaitOne(timeToWait);
                if (asyncResult.IsCompleted)
                {
                    try
                    {
                        // EndReceive worked and we have received data and remote endpoint
                        //Console.WriteLine("Data received");

                        IPEndPoint remoteEP = null;
                        byte[] data = udp.EndReceive(asyncResult, ref remoteEP);
                        return data;

                    }
                    catch (Exception ex)
                    {
                        // EndReceive failed and we ended up here
                        Console.WriteLine("EndReceive failed");

                        throw new InvalidDataException();

                        //return new byte[] {0};
                    }
                }
                else
                {
                    // The operation wasn't completed before the timeout and we're off the hook
                    Console.WriteLine("Receive not completed");

                    // uue ühenduse loomine on vajalik selleks, et kaabli katkemise korral taastuda
                    udp.Close();
                    endpoint = new System.Net.IPEndPoint(System.Net.IPAddress.Parse(ip), 9604);
                    udp = new System.Net.Sockets.UdpClient(ip, 9600);

                    throw new InvalidDataException();

                    //return new byte[] { 0 };
                }

                /*Socket mListener = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                IPEndPoint end = new IPEndPoint(IPAddress.Any, 9604);

                mListener.Bind(end);

                mListener.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, 15000);*/

            }
            catch (Exception ex)
            {
                throw new InvalidDataException();
                return new byte[] { 0 };
            }

        }

    }
}
