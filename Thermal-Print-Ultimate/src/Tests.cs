using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
namespace YuriPHB.Thermal {
    static class Tests {
        static List<string> Report=new List<string>();static int fails,passes;
        static void Test(string name,Action a){try{a();passes++;Report.Add("OK   "+name);}catch(Exception e){fails++;Report.Add("FAIL "+name+": "+e.Message);}}
        static void Check(bool b){if(!b)throw new Exception("Assertion failed");}
        static void Reject(Action a){bool rejected=false;try{a();}catch(ArgumentException){rejected=true;}Check(rejected);}
        static bool Contains(byte[] data,params byte[] seq){for(int i=0;i<=data.Length-seq.Length;i++){bool eq=true;for(int j=0;j<seq.Length;j++)if(data[i+j]!=seq[j]){eq=false;break;}if(eq)return true;}return false;}
        public static int Run(string output){
            Test("ASCII 58mm init, alinhamento e avanço",()=>{var b=EscPos.Text("ABC","ASCII",2,2,false,0);Check(Contains(b,27,64));Check(Contains(b,65,66,67,27,69,0,10,10,10));});
            Test("CP850 e cedilha",()=>Check(Contains(EscPos.Text("ç","CP850",2,0,false,0),27,116,2,27,97,0,27,69,0,135)));
            Test("CP850 com cancelamento do modo asiático antes da página de código",()=>Check(Contains(EscPos.Text("João","CP850",2,0,false,0,true),27,64,28,46,27,116,2)));
            Test("ASCII não envia comando de modo asiático",()=>Check(!Contains(EscPos.Text("ABC","ASCII",0,0,false,0,true),28,46)));
            Test("Modo asiático opcional desativável",()=>Check(!Contains(EscPos.Text("João","CP850",2,0,false,0,false),28,46)));
            Test("Raster Unicode 58mm",()=>{var b=EscPos.TextRaster("João, Parnaíba, ação e coração",384,false,0,0);Check(Contains(b,29,118,48,0,48,0));Check(b.Skip(10).Any(x=>x!=0));});
            Test("Raster Unicode 80mm",()=>{var b=EscPos.TextRaster("Deus é amor",576,true,1,0);Check(Contains(b,29,118,48,0,72,0));});
            Test("CP860",()=>Check(Contains(EscPos.Text("ç","CP860",3,0,false,0),27,116,3)));
            Test("CP1252",()=>Check(Contains(EscPos.Text("ç","CP1252",16,0,false,0),231)));
            Test("Remove caracteres de controle",()=>Check(!Contains(EscPos.Text("A\u001bB","ASCII",0,0,false,0),65,27,66)));
            Test("CRLF e texto Unicode",()=>Check(Contains(EscPos.Text("A\r\nB","ASCII",0,0,false,0),65,10,66)));
            Test("Limite do texto",()=>Reject(()=>EscPos.Text(new string('x',16001),"ASCII",0,0,false,0)));
            Test("Rejeita tabela desconhecida",()=>Reject(()=>EscPos.Text("x","ASCII",256,0,false,0)));
            Test("Rejeita codificação desconhecida",()=>Reject(()=>EscPos.Text("x","potato",0,0,false,0)));
            Test("Rejeita largura inválida",()=>Reject(()=>EscPos.RequireWidth(999)));
            Test("Avanço limitado",()=>Reject(()=>EscPos.Feed(13)));
            Test("Teste 58 mm",()=>Check(Contains(EscPos.TestReceipt(384),Encoding.ASCII.GetBytes(new string('1',32)))));
            Test("Teste 80 mm",()=>Check(Contains(EscPos.TestReceipt(576),Encoding.ASCII.GetBytes(new string('1',48)))));
            Test("QR armazenamento",()=>Check(Contains(EscPos.QR("ABC",3,0),29,40,107,6,0,49,80,48,65,66,67)));
            Test("QR tamanho inválido",()=>Reject(()=>EscPos.QR("ABC",9,0)));
            Test("QR impressão nativa",()=>Check(Contains(EscPos.QR("ABC",3,0),29,40,107,3,0,49,81,48)));
            Test("Code39 HRI e largura",()=>Check(Contains(EscPos.Barcode("1234",384,0),29,107,69,4,49,50,51,52)));
            Test("Code39 rejeita controle",()=>Reject(()=>EscPos.Barcode("AB\n",384,0)));
            Test("Code39 rejeita comprimento excesso",()=>Reject(()=>EscPos.Barcode(new string('1',40),384,0)));
            Test("Raster preto 384px",()=>{using(var b=new Bitmap(384,1)){using(var g=Graphics.FromImage(b))g.Clear(Color.Black);var data=EscPos.Raster(b,384,128,false,0);Check(data.Length==2+8+48);Check(Contains(data,29,118,48,0,48,0,1,0));Check(data.Skip(10).All(x=>x==255));}});
            Test("Raster branco 576px",()=>{using(var b=new Bitmap(576,1)){using(var g=Graphics.FromImage(b))g.Clear(Color.White);var data=EscPos.Raster(b,576,128,false,0);Check(data.Length==2+8+72);Check(data.Skip(10).All(x=>x==0));}});
            Test("Raster divisão de bandas",()=>{using(var b=new Bitmap(384,129)){var data=EscPos.Raster(b,384,128,false,0);Check(Contains(data,29,118,48,0,48,0,128,0));Check(Contains(data,29,118,48,0,48,0,1,0));}});
            Test("Status sem falsa confirmação",()=>{Check(EscPos.DecodeStatus(1,0)=="Resposta não reconhecida");Check(EscPos.DecodeStatus(1,0x12).Contains("Online"));Check(EscPos.DecodeStatus(4,0x72).Contains("Fim de papel"));});
            Test("COM inválida",()=>Reject(()=>new Profile{Port="LPT1"}.Check()));
            Test("COM válida",()=>new Profile{Port="COM5"}.Check());
            Test("Fila vazia",()=>Reject(()=>new Profile{Mode="RAW"}.Check()));
            Test("TCP local",()=>new Profile{Mode="TCP",Host="192.168.0.10"}.Check());
            Test("TCP inválido",()=>Reject(()=>new Profile{Mode="TCP",Host="nome inválido"}.Check()));
            Test("TCP loopback simula transporte de bytes",()=>{
                var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
                try{
                    int port=((IPEndPoint)listener.LocalEndpoint).Port;byte[] expect={27,64,65,10};
                    var recv=Task.Run(()=>{using(var c=listener.AcceptTcpClient())using(var s=c.GetStream()){s.ReadTimeout=4000;var buf=new byte[expect.Length];int pos=0;while(pos<buf.Length){int n=s.Read(buf,pos,buf.Length-pos);if(n<=0)break;pos+=n;}return buf;}});
                    var r=Transports.Run(new Job{Profile=new Profile{Mode="TCP",Host="127.0.0.1",TcpPort=port},Payload=expect});
                    Check(recv.Wait(5000)&&r.Ok&&recv.Result.SequenceEqual(expect));
                }finally{listener.Stop();}
            });
            Test("TCP loopback simula retorno de sensores",()=>{
                var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
                try{
                    int port=((IPEndPoint)listener.LocalEndpoint).Port;
                    var recv=Task.Run(()=>{using(var c=listener.AcceptTcpClient())using(var s=c.GetStream()){
                        s.ReadTimeout=4000;for(int i=1;i<=4;i++){Check(s.ReadByte()==16&&s.ReadByte()==4&&s.ReadByte()==i);s.WriteByte(0x12);s.Flush();}
                    }});
                    var r=Transports.Run(new Job{Profile=new Profile{Mode="TCP",Host="127.0.0.1",TcpPort=port},StatusOnly=true});
                    Check(recv.Wait(5000)&&r.Ok&&r.Message.Contains("Papel disponível"));
                }finally{listener.Stop();}
            });
            Test("Perfil XML",()=>{string p=Path.GetTempFileName();try{Data.Save(p,new Profile{Port="COM8",Width=576});var x=Data.Load<Profile>(p);Check(x.Port=="COM8"&&x.Width==576);}finally{File.Delete(p);}});
            Test("Job XML",()=>{string p=Path.GetTempFileName();try{Data.Save(p,new Job{Profile=new Profile{Port="COM8"},Payload=new byte[]{1,2,3}});Check(Data.Load<Job>(p).Payload.SequenceEqual(new byte[]{1,2,3}));}finally{File.Delete(p);}});
            Test("Interface WinForms: janela com ícone e perfil isolado",()=>{string dir=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output)),"studio-test-"+Guid.NewGuid().ToString("N"));try{using(var window=new Studio(dir)){Check(window.Text=="YuriPHB | POS Printer Studio "+Studio.ReleaseVersion&&window.Icon!=null);}}finally{if(Directory.Exists(dir))Directory.Delete(dir,false);}});
            Test("Teste completo 58 mm",()=>{var b=EscPos.FullTest(384,"CP850",2,true);Check(Contains(b,28,46,27,116,2)&&Contains(b,29,118,48,0,48,0)&&Contains(b,29,107,69,8));});
            Test("Teste completo 80 mm",()=>{var b=EscPos.FullTest(576,"CP850",2,true);Check(Contains(b,29,118,48,0,72,0)&&Contains(b,29,107,69,8));});
            Test("Identidade da edição 1.0.1-LAB",()=>{Check(Studio.ReleaseVersion=="1.0.1-LAB");Check(typeof(Studio).Assembly.GetName().Version.ToString()=="1.0.1.0");});
            Test("Cabeçalho POS consistente em 58 e 80 mm",()=>{foreach(int width in new[]{384,576}){var receipt=EscPos.TestReceipt(width);Check(Contains(receipt,Encoding.ASCII.GetBytes("YURIPHB POS PRINTER STUDIO")));Check(!Contains(receipt,Encoding.ASCII.GetBytes("THERMAL ULTIMATE")));}});
            Test("QR de diagnóstico usa a identidade POS",()=>{foreach(int width in new[]{384,576}){var b=EscPos.FullTest(width,"CP850",2,true);Check(Contains(b,Encoding.ASCII.GetBytes("YuriPHB POS Printer Studio")));Check(!Contains(b,Encoding.ASCII.GetBytes("YuriPHB Thermal Print Ultimate")));}});
            Test("Endereço da central POS",()=>Check(Studio.ProjectUrl=="https://github.com/YuriPHB/POS-Printer-Studio"));
            Report.Add("");Report.Add("Total: "+passes+" aprovados, "+fails+" falhas. Sem uso de impressora.");
            File.WriteAllLines(output,Report,Encoding.UTF8);return fails==0?0:1;
        }
    }
}
