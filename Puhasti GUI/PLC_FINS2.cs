using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Puhasti
{
    public class PLC_FINS2 : PLC
    {
        // NEED TULEB MÕLEMAD ÄRA MUUTA
        static string ip = "192.168.41.65";
        static byte node = 65;

        System.Net.Sockets.UdpClient udp;
        System.Net.IPEndPoint endpoint = new System.Net.IPEndPoint(System.Net.IPAddress.Parse(ip), 9604);
        byte[] baidid = new byte[100];

        Semaphore semaphore = new Semaphore(1, 1);

        byte[,] mälu = new byte[3, 32000];
        DateTime[,] uuendatud = new DateTime[3, 640];
        int sõnuKorraga = 50; // miinimum 50
        double lugemisIntervallMillisekundites = 500.0;

        public PLC_FINS2()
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
            baidid[7] = 77; // (byte)rnd.Next(1, 60); // Source node number. // 2019 muutsin ära, äkki lahendab probleemi, mis aegajalt käivitamisel suhtlemise võimatuks teeb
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


        private byte[] Loe(string Aadress, int Pikkus)
        {
            // debug
            //Console.WriteLine($"Vaja lugeda {Pikkus} sõna aadressilt {Aadress}.");

            // aadressi ettevalmistamine
            int adr = int.Parse(Aadress.Replace("D", "").Replace("H", ""));

            // aadressile vastava sloti leidmine (algus ja lõpp)
            int slot1 = adr / sõnuKorraga;
            int slot2 = (adr + Pikkus) / sõnuKorraga;

            // aadressitüübi leidmine
            int type = 0;
            if (Aadress.Contains("D"))
            {
                baidid[12] = 130; // mälupiirkonna tüüp
                type = 1;
            }
            else if (Aadress.Contains("H"))
            {
                baidid[12] = 178; // mälupiirkonna tüüp
                type = 2;
            }
            else
            {
                baidid[12] = 176; // mälupiirkonna tüüp
                type = 0;
            }

            // slottide läbikäimine, et kontrollida, kas neid oleks vaja üle lugeda
            for (int i = slot1; i <= slot2; i++)
            {
                if (uuendatud[type, i] == null || (DateTime.Now - uuendatud[type, i]).TotalMilliseconds > lugemisIntervallMillisekundites)
                {
                    // debug
                    //Console.WriteLine($"Vaja uuendada {sõnuKorraga} sõna aadressilt {i * sõnuKorraga}, tüüp {type}.");

                    bool onLuba = semaphore.WaitOne(1000);

                    if (onLuba)
                    {
                        try
                        {
                            // valmista ette
                            baidid[11] = 1; // io käsk B -> 1=lugemine, 2=kirjutamine
                            baidid[14] = Convert.ToByte(i * sõnuKorraga - Convert.ToByte(i * sõnuKorraga / 256) * 256); // mäluaadress madalam
                            baidid[13] = Convert.ToByte(i * sõnuKorraga / 256);  // mäluaadress kõrgem
                            baidid[15] = 0;
                            baidid[16] = Convert.ToByte(sõnuKorraga / 256);  // kogus kõrgem
                            baidid[17] = Convert.ToByte(sõnuKorraga - Convert.ToByte(sõnuKorraga / 256) * 256); // kogus madalam

                            // loe
                            byte[] tulemus = Send(18);

                            // kontrolli, kas tulemus on piisavalt pikk
                            if (tulemus.Length < 14 + sõnuKorraga * 2) throw new InvalidDataException();

                            // kontrolli, kas pakett on ikka õige pakett
                            if (baidid[9] != tulemus[9]) throw new InvalidDataException();

                            // kopeeri loetud baidid õigesse slotti
                            for (int a = 0; a < sõnuKorraga * 2; a++)
                            {
                                mälu[type, i * sõnuKorraga * 2 + a] = tulemus[14 + a];
                            }

                            // märgi üles uuendamise aeg
                            uuendatud[type, i] = DateTime.Now;

                            // debug
                            Console.WriteLine($"Uuendatud {sõnuKorraga} sõna aadressilt {i * sõnuKorraga}, tüüp {type}.");

                            semaphore.Release();

                        }
                        catch (Exception ex)
                        {
                            semaphore.Release();
                            throw ex;
                        }

                    } else
                    {
                        Console.WriteLine($"Ei õnnestunud uuendada {sõnuKorraga} sõna aadressilt {i * sõnuKorraga}, tüüp {type} - PUNANE TULI.");
                    }
                }
            }

            // debug
            //Console.WriteLine($"Loetud {Pikkus} sõna aadressilt {Aadress}.");

            // mälust õigete baitide edastamine
            byte[] valmis = new byte[Pikkus * 2];
            for (int a = 0; a < Pikkus * 2; a++)
            {
                valmis[a] = mälu[type, adr * 2 + a];
            }
            return valmis;

        }

        private void Järgmine()
        {
            baidid[9]++;
            if (baidid[9] > 250) baidid[9] = 0;
        }

        public override int LoeInt(string Aadress)
        {
            byte[] tulemus = Loe(Aadress, 1);

            return tulemus[0] * 256 + tulemus[1];
        }

        bool IsBitSet(byte b, int pos)
        {
            return (b & (1 << pos)) != 0;
        }

        public override bool LoeBit(string Aadress)
        {
            if (Aadress.IndexOf(".") < 0) return false;

            int adr = 0;
            string[] osad = Aadress.Split(new char[] { '.' });
            byte bit = byte.Parse(osad[1]);

            byte[] tulemus = Loe(osad[0], 2);

            if (bit > 7)
            {
                return IsBitSet(tulemus[0], bit - 8);
            }
            else
            {
                return IsBitSet(tulemus[1], bit);
            }
        }

        public override float LoeFloat(string Aadress)
        {
            byte[] tulemus = Loe(Aadress, 2);

            return BitConverter.ToSingle(new byte[] { tulemus[1], tulemus[0], tulemus[3], tulemus[2] }, 0);
        }

        public override int LoeDInt(string Aadress)
        {
            byte[] tulemus = Loe(Aadress, 2);

            return tulemus[2] * 256 * 256 * 256 + tulemus[3] * 256 * 256 + tulemus[0] * 256 + tulemus[1];
        }

        public override string LoeString(string Aadress, int Pikkus)
        {
            byte[] tulemus = Loe(Aadress, Pikkus);

            return System.Text.Encoding.ASCII.GetString(tulemus, 0, Pikkus * 2).Trim();
        }

        public override bool KirjutaInt(string Aadress, string Väärtus)
        {
            int adr = 0;
            int val = int.Parse(Väärtus);

            bool onLuba = semaphore.WaitOne(TimeSpan.FromSeconds(1));

            if (onLuba)
            {
                try
                {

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

                    semaphore.Release();

                }
                catch (Exception ex)
                {
                    semaphore.Release();
                    Console.WriteLine("Pessa {0} int väärtuse {1} kirjutamine ebaõnnestus. {2}", Aadress, Väärtus, ex.Message);
                    throw ex;
                }

            } else
            {
                Console.WriteLine("Pessa {0} int väärtuse {1} kirjutamine ebaõnnestus - PUNANE TULI.", Aadress, Väärtus);
            }

            return true;

        }

        public override bool KirjutaBit(string Aadress, bool Väärtus)
        {
            int adr = 0;
            byte val = (Väärtus ? (byte)1 : (byte)0);
            string[] osad = Aadress.Split(new char[] { '.' });
            byte bit = byte.Parse(osad[1]);

            bool onLuba = semaphore.WaitOne(TimeSpan.FromSeconds(1));

            if (onLuba)
            {
                try
                {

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

                    Console.WriteLine("Pessa {0} string väärtuse {1} KIRJUTAMINE ÕNNESTUS.", Aadress, Väärtus);

                    semaphore.Release();

                }
                catch (Exception ex)
                {
                    semaphore.Release();
                    Console.WriteLine("Pessa {0} bit väärtuse {1} kirjutamine ebaõnnestus. {2}", Aadress, Väärtus, ex.Message);
                    throw ex;
                }

            }
            else
            {
                Console.WriteLine("Pessa {0} bit väärtuse {1} kirjutamine ebaõnnestus - PUNANE TULI.", Aadress, Väärtus);
            }

            return true;
        }

        public override bool KirjutaFloat(string Aadress, string Väärtus)
        {
            int adr = 0;
            string val_s = Väärtus;
            val_s = Väärtus.Replace(',', '.');
            float val = float.Parse(val_s);

            bool onLuba = semaphore.WaitOne(TimeSpan.FromSeconds(1));

            if (onLuba)
            {
                try
                {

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

                    semaphore.Release();

                }
                catch (Exception ex)
                {
                    semaphore.Release();
                    Console.WriteLine("Pessa {0} float väärtuse {1} kirjutamine ebaõnnestus. {2}", Aadress, Väärtus, ex.Message);
                    throw ex;
                }

            }
            else
            {
                Console.WriteLine("Pessa {0} float väärtuse {1} kirjutamine ebaõnnestus - PUNANE TULI.", Aadress, Väärtus);
            }

            return true;
        }

        public override bool KirjutaDInt(string Aadress, string Väärtus)
        {
            int adr = 0;
            int val = int.Parse(Väärtus);

            bool onLuba = semaphore.WaitOne(TimeSpan.FromSeconds(1));

            if (onLuba)
            {
                try
                {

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

                    semaphore.Release();

                }
                catch (Exception ex)
                {
                    semaphore.Release();
                    Console.WriteLine("Pessa {0} dint väärtuse {1} kirjutamine ebaõnnestus. {2}", Aadress, Väärtus, ex.Message);
                    throw ex;
                }

            }
            else
            {
                Console.WriteLine("Pessa {0} dint väärtuse {1} kirjutamine ebaõnnestus - PUNANE TULI.", Aadress, Väärtus);
            }

            return true;
        }

        public override bool KirjutaString(string Aadress, int Pikkus, string Väärtus)
        {
            int adr = 0;

            bool onLuba = semaphore.WaitOne(TimeSpan.FromSeconds(1));

            if (onLuba)
            {
                try
                {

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

                    semaphore.Release();

                }
                catch (Exception ex)
                {
                    semaphore.Release();
                    Console.WriteLine("Pessa {0} string väärtuse {1} kirjutamine ebaõnnestus. {2}", Aadress, Väärtus, ex.Message);
                    throw ex;
                }

            }
            else
            {
                Console.WriteLine("Pessa {0} string väärtuse {1} kirjutamine ebaõnnestus - PUNANE TULI.", Aadress, Väärtus);
            }

            return true;
        }

        private byte[] Send(int baite)
        {
            byte[] tulemus = new byte[] { };
            Järgmine();
            udp.Send(baidid, baite);
            tulemus = Receive();
            //Thread.Sleep(50);
            //tulemus = new byte[500];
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
