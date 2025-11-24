using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class PLC_FINS : PLC
    {
        // NEED TULEB MÕLEMAD ÄRA MUUTA
        static string ip = "192.168.41.65";
        static byte node = 65;

        System.Net.Sockets.UdpClient udp;
        System.Net.IPEndPoint endpoint = new System.Net.IPEndPoint(System.Net.IPAddress.Parse(ip), 9604);
        byte[] baidid = new byte[100];

        bool sending = false;
        bool waiting = false;

        public PLC_FINS()
        {
            // PLCga suhtlemise paketi ettevalmistamine

            Random rnd = new Random();

            baidid[0] = 128; // Information control field.
            baidid[1] = 0; // Reserved
            baidid[2] = 2; // Gateway count. set to 02
            baidid[3] = 0; // Destination network address. 00 - local network
            baidid[4] = node; // Destination node number.
            baidid[5] = 0; // Destination unit address.
            baidid[6] = 0; // Source network address.
            baidid[7] = (byte)rnd.Next(1, 60); // Source node number.
            baidid[8] = 0; // Source unit address.
            baidid[9] = 1; // Service ID. (counter id)
            baidid[10] = 1; // io käsk A
            baidid[11] = 0; // io käsk B -> 1=lugemine, 2=kirjutamine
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
            udp = new System.Net.Sockets.UdpClient(ip, 9600);
        }

        private void Järgmine()
        {
            baidid[9]++;
            if (baidid[9] > 250) baidid[9] = 0;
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

            byte[] tulemus = Send(18);

            /*while (tulemus[9] != baidid[9])
            {
                Console.WriteLine("Tuli vastuseks vale package");
                tulemus = Receive();
            }*/

            //if (tulemus.Length < 18) throw new InvalidDataException();

            return tulemus[14] * 256 + tulemus[15];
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

            byte[] tulemus = Send(18);

            /*while (tulemus[9] != baidid[9])
            {
                Console.WriteLine("Tuli vastuseks vale package");
                tulemus = Receive();
            }*/
            
            if (tulemus.Length < 15) throw new InvalidDataException();

            return (tulemus[14] == 1);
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

            byte[] tulemus = Send(18);

            /*while (tulemus[9] != baidid[9])
            {
                Console.WriteLine("Tuli vastuseks vale package");
                tulemus = Receive();
            }*/
            
            if (tulemus.Length < 18) throw new InvalidDataException();

            return BitConverter.ToSingle(new byte[] { tulemus[15], tulemus[14], tulemus[17], tulemus[16] }, 0);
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

            byte[] tulemus = Send(18);

            /*while (tulemus[9] != baidid[9])
            {
                Console.WriteLine("Tuli vastuseks vale package");
                tulemus = Receive();
            }*/

            if (tulemus.Length < 18) throw new InvalidDataException();

            return tulemus[16] * 256 * 256 * 256 + tulemus[17] * 256 * 256 + tulemus[14] * 256 + tulemus[15];
        }

        public override string LoeString(string Aadress, int Pikkus)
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
            baidid[17] = (byte)Pikkus; // kogus madalam

            byte[] tulemus = Send(18);

            /*while (tulemus[9] != baidid[9])
            {
                Console.WriteLine("Tuli vastuseks vale package");
                tulemus = Receive();
            }*/
            
            if (tulemus.Length < 14 + Pikkus * 2) throw new InvalidDataException();

            return System.Text.Encoding.ASCII.GetString(tulemus, 14, Pikkus * 2).Trim();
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

            byte[] tulemus = Send(20);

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

            byte[] tulemus = Send(19);

            return true;
        }

        public override bool KirjutaFloat(string Aadress, string Väärtus)
        {
            int adr = 0;
            string val_s = Väärtus;
            val_s = Väärtus.Replace(',', '.');
            float val = float.Parse(val_s);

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

            byte[] tulemus = Send(22);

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

            byte[] tulemus = Send(22);

            return true;
        }

        public override bool KirjutaString(string Aadress, int Pikkus, string Väärtus)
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

            baidid[11] = 2; // io käsk B -> 1=lugemine, 2=kirjutamine
            baidid[15] = 0;
            baidid[13] = Convert.ToByte(adr / 256);  // mäluaadress kõrgem
            baidid[14] = Convert.ToByte(adr - Convert.ToByte(adr / 256) * 256); // mäluaadress madalam
            baidid[17] = (byte)Pikkus; // kogus madalam

            byte[] baix = ASCIIEncoding.ASCII.GetBytes(Väärtus);
            for (int i = 0; i < Pikkus * 2; i++ )
            {
                if (i >= baix.Length) baidid[i + 18] = 0;
                else baidid[i + 18] = baix[i];
            }

            byte[] tulemus = Send(18 + Pikkus * 2);

            return true;
        }

        // proovisin seda lähenemist kasutada selleks, et vabaneda kirjutamisel lugemisele vahele segamise probleemist
        // ei töötanud, liiga primitiivne
        private byte[] SendEiTööta(int baite)
        {
            byte[] tulemus = new byte[] { };

            while (sending && waiting) { }

            if (sending && !waiting)
            {
                waiting = true;
                while (sending) { }
            }

            try
            {
                sending = true;
                waiting = false;
                
                Järgmine();
                udp.Send(baidid, baite);
                tulemus = Receive();

                sending = false;
            }
            catch (Exception e) 
            {
                sending = false;
                throw e;
            }

            return tulemus;
        }

        private byte[] Send(int baite)
        {
            byte[] tulemus = new byte[] { };

            Järgmine();
            udp.Send(baidid, baite);
            tulemus = Receive();

            return tulemus;
        }

        private byte[] Receive()
        {
            
            var timeToWait = TimeSpan.FromMilliseconds(200);

            try
            {

                //return udp.Receive(ref endpoint);
                
                
                var asyncResult = udp.BeginReceive(null, null);
                asyncResult.AsyncWaitHandle.WaitOne(timeToWait);
                if (asyncResult.IsCompleted)
                {
                    try
                    {
                        
                        IPEndPoint remoteEP = null;
                        remoteEP = new System.Net.IPEndPoint(System.Net.IPAddress.Parse(ip), 9604);
                        byte[] data = udp.EndReceive(asyncResult, ref remoteEP);
                        // EndReceive worked and we have received data and remote endpoint
                        //Console.WriteLine("Data received");

                        
                        //udp = new System.Net.Sockets.UdpClient(ip, 9600);

                        return data;
                        
                    }
                    catch (Exception ex)
                    {
                        // EndReceive failed and we ended up here
                        Console.WriteLine("EndReceive failed");

                        udp.Close();
                        udp = new System.Net.Sockets.UdpClient(ip, 9600);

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
                //return new byte[] { 0 };
            }

        }

    }
}
