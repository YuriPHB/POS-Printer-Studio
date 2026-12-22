using System;
using System.IO;
using System.IO.Ports;
using System.Net.Sockets;
using System.Net;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Threading;
using System.Text;
using System.Xml.Serialization;
using System.Management;
using System.Linq;
using System.Collections.Generic;
namespace YuriPHB.Thermal {
    public class Profile {
        public string Mode="COM", Port="", Queue="", Host="", Encoding="CP850";
        public int TcpPort=9100,Baud=9600, Width=384, Table=2, Feed=3, Threshold=140;
        public bool Dither=true, CancelAsian=true;
        public void Check() {
            EscPos.RequireWidth(Width);
            if(Mode=="COM"){if(!System.Text.RegularExpressions.Regex.IsMatch(Port??"",@"\ACOM[1-9][0-9]{0,3}\z")||Array.IndexOf(EscPos.BaudRates,Baud)<0)throw new ArgumentException("Escolha a porta COM de saída e a velocidade.");}
            else if(Mode=="RAW"){if(string.IsNullOrWhiteSpace(Queue))throw new ArgumentException("Escolha a fila de impressão compatível com ESC/POS.");}
            else if(Mode=="TCP"){IPAddress ip;if(!IPAddress.TryParse(Host,out ip)||ip.IsIPv6Multicast||ip.Equals(IPAddress.Any)||ip.Equals(IPAddress.IPv6Any)||ip.Equals(IPAddress.Broadcast)||(ip.AddressFamily==AddressFamily.InterNetwork && ip.GetAddressBytes()[0]>=224)||TcpPort<1||TcpPort>65535)throw new ArgumentException("Informe o IP unicast e porta da impressora. Não usamos varredura de rede.");}
            else throw new ArgumentException("Transporte inválido.");
        }
        public string Target { get {return Mode=="COM"?Port:Mode=="RAW"?Queue:Host+":"+TcpPort;} }
    }
    public class Job { public Profile Profile; public byte[] Payload; public bool StatusOnly; }
    public class Result { public bool Ok; public string Message; }
    public static class Data {
        public static T Load<T>(string path){using(var f=File.OpenRead(path)){if(f.Length>18000000)throw new ArgumentException("Arquivo XML muito grande.");var opts=new System.Xml.XmlReaderSettings{DtdProcessing=System.Xml.DtdProcessing.Prohibit,XmlResolver=null};using(var reader=System.Xml.XmlReader.Create(f,opts))return (T)new XmlSerializer(typeof(T)).Deserialize(reader);}}
        public static void Save<T>(string path,T obj){using(var f=File.Create(path))new XmlSerializer(typeof(T)).Serialize(f,obj);}
        public static string[] Printers(){using(var s=new ManagementObjectSearcher("SELECT Name FROM Win32_Printer"))using(var r=s.Get())return r.Cast<ManagementObject>().Select(x=>Convert.ToString(x["Name"])).OrderBy(x=>x).ToArray();}
        public static string DeviceInfo(string port){
            using(var s=new ManagementObjectSearcher("SELECT Name FROM Win32_PnPEntity WHERE PNPClass='Ports'"))using(var r=s.Get()) {
                var names=r.Cast<ManagementObject>().Select(x=>Convert.ToString(x["Name"])).Where(n=>n.EndsWith("("+port+")",StringComparison.OrdinalIgnoreCase)); return string.Join("; ",names);
            }
        }
        public static string DefaultQueue(){using(var s=new ManagementObjectSearcher("SELECT Name FROM Win32_Printer WHERE Default=True"))using(var r=s.Get()){foreach(ManagementObject x in r)return Convert.ToString(x["Name"]);return "(não definida)";}}
        public static string QueueStatus(string name){using(var s=new ManagementObjectSearcher("SELECT Name,PortName,DriverName,PrinterStatus,WorkOffline FROM Win32_Printer"))using(var r=s.Get())foreach(ManagementObject x in r)if(Convert.ToString(x["Name"])==name)return "Driver: "+x["DriverName"]+" | Porta: "+x["PortName"]+" | Status WMI: "+x["PrinterStatus"]+" | Offline: "+x["WorkOffline"];return "Fila não localizada.";}
        public static void SetDefault(string name){
            using(var s=new ManagementObjectSearcher("SELECT * FROM Win32_Printer"))using(var r=s.Get())foreach(ManagementObject x in r)if(Convert.ToString(x["Name"])==name){object v=x.InvokeMethod("SetDefaultPrinter",null);if(Convert.ToUInt32(v)!=0)throw new Exception("Windows não aceitou a alteração.");return;}
            throw new Exception("Fila não localizada.");
        }
    }
    public static class Transports {
        static NetworkStream Tcp(Profile p, out TcpClient c) {
            c=new TcpClient(IPAddress.Parse(p.Host).AddressFamily);
            try { var ar=c.BeginConnect(IPAddress.Parse(p.Host),p.TcpPort,null,null); if(!ar.AsyncWaitHandle.WaitOne(5000)){c.Close();throw new TimeoutException("Tempo limite na conexão TCP.");}c.EndConnect(ar);
                var s=c.GetStream();s.WriteTimeout=5000;s.ReadTimeout=1500;return s; }catch{c.Close();throw;}
        }
        static SerialPort Serial(Profile p){var s=new SerialPort(p.Port,p.Baud,Parity.None,8,StopBits.One);s.Handshake=Handshake.None;s.WriteTimeout=6000;s.ReadTimeout=1500;try{s.Open();return s;}catch{s.Dispose();throw;}}
        static string Query(Func<byte[],int> ask){
            var r=new List<string>();
            for(int n=1;n<=4;n++){try{int value=ask(new byte[]{16,4,(byte)n});r.Add(EscPos.DecodeStatus(n,value));}catch(TimeoutException){r.Add("Sem resposta de status; o firmware pode não oferecer suporte.");break;}catch(IOException){r.Add("Sem resposta de status; verifique o transporte.");break;}}
            return string.Join(" | ",r.ToArray());
        }
        public static Result Run(Job j){
            j.Profile.Check();var p=j.Profile;
            if(!j.StatusOnly&&(j.Payload==null||j.Payload.Length==0||j.Payload.Length>12000000))throw new ArgumentException("Trabalho vazio ou superior a 12 MB.");
            if(p.Mode=="RAW"){
                if(j.StatusOnly)return new Result{Ok=true,Message=Data.QueueStatus(p.Queue)+" (não confirma estado físico)"};
                uint id=Raw.Send(p.Queue,j.Payload);return new Result{Ok=true,Message="Fila Windows aceitou o trabalho "+id+". Confirme a saída física."};
            }
            if(p.Mode=="COM")using(var s=Serial(p)){
                if(j.StatusOnly)return new Result{Ok=true,Message="Porta abriu. "+Query(b=>{s.Write(b,0,b.Length);return s.ReadByte();})};
                for(int i=0;i<j.Payload.Length;i+=512){int n=Math.Min(512,j.Payload.Length-i);s.Write(j.Payload,i,n);Thread.Sleep(25);}
                var end=DateTime.UtcNow.AddSeconds(8);while(s.BytesToWrite>0&&DateTime.UtcNow<end)Thread.Sleep(100);
                if(s.BytesToWrite>0)throw new IOException("Buffer serial ainda não esvaziou; impressão pode estar parcial.");
                Thread.Sleep(500);
            }else{
                TcpClient c;using(var s=Tcp(p,out c))using(c){
                    if(j.StatusOnly)return new Result{Ok=true,Message="Conexão TCP abriu. "+Query(b=>{s.Write(b,0,b.Length);return s.ReadByte();})};
                    for(int i=0;i<j.Payload.Length;i+=4096){int n=Math.Min(4096,j.Payload.Length-i);s.Write(j.Payload,i,n);}
                    s.Flush();
                }
            }
            return new Result{Ok=true,Message="Dados enviados: "+j.Payload.Length+" bytes. Confirme a saída física."};
        }
    }
    public static class Raw {
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] public class Doc {public string pDocName,pOutputFile,pDatatype;}
        [DllImport("winspool.drv",EntryPoint="OpenPrinterW",SetLastError=true,CharSet=CharSet.Unicode)]static extern bool OpenPrinter(string name,out IntPtr h,IntPtr defaults);
        [DllImport("winspool.drv",EntryPoint="StartDocPrinterW",SetLastError=true,CharSet=CharSet.Unicode)]static extern uint StartDocPrinter(IntPtr h,uint level,[In]Doc doc);
        [DllImport("winspool.drv",SetLastError=true)]static extern bool StartPagePrinter(IntPtr h);
        [DllImport("winspool.drv",SetLastError=true)]static extern bool WritePrinter(IntPtr h,byte[] data,uint count,out uint written);
        [DllImport("winspool.drv",SetLastError=true)]static extern bool EndPagePrinter(IntPtr h);
        [DllImport("winspool.drv",SetLastError=true)]static extern bool EndDocPrinter(IntPtr h);
        [DllImport("winspool.drv",SetLastError=true)]static extern bool AbortPrinter(IntPtr h);
        [DllImport("winspool.drv",SetLastError=true)]static extern bool ClosePrinter(IntPtr h);
        static void Check(bool ok){if(!ok)throw new Win32Exception(Marshal.GetLastWin32Error());}
        public static uint Send(string name, byte[] data){
            IntPtr h;Check(OpenPrinter(name,out h,IntPtr.Zero));bool started=false;
            try{uint id=StartDocPrinter(h,1,new Doc{pDocName="YuriPHB POS Printer Studio",pDatatype="RAW"});Check(id!=0);started=true;
                Check(StartPagePrinter(h));uint n;Check(WritePrinter(h,data,(uint)data.Length,out n));if(n!=data.Length)throw new IOException("Envio parcial ao spooler.");
                Check(EndPagePrinter(h));Check(EndDocPrinter(h));started=false;return id;
            }finally{if(started)AbortPrinter(h);ClosePrinter(h);}
        }
    }
}
