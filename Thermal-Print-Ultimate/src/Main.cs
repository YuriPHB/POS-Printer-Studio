using System;
using System.IO;
using System.IO.Ports;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System.Collections.Generic;
[assembly: System.Reflection.AssemblyTitle("YuriPHB POS Printer Studio")]
[assembly: System.Reflection.AssemblyProduct("POS Printer Studio")]
[assembly: System.Reflection.AssemblyCompany("YuriPHB LAB")]
[assembly: System.Reflection.AssemblyCopyright("YuriPHB LAB")]
[assembly: System.Reflection.AssemblyVersion("1.0.1.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.1.0")]
namespace YuriPHB.Thermal {
    static class Program {
        [STAThread] static int Main(string[] args) {
            try {
                if(args.Length==2 && args[0]=="--self-test"){return Tests.Run(args[1]);}
                if(args.Length==3 && args[0]=="--worker"){
                    Result r;
                    try{r=Transports.Run(Data.Load<Job>(args[1]));}catch(Exception e){r=new Result{Ok=false,Message=e.Message+" | Pode haver impressão parcial. Confira antes de repetir."};}
                    Data.Save(args[2],r);return r.Ok?0:1;
                }
                Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Studio());return 0;
            }catch(Exception e){MessageBox.Show(e.Message,"POS Printer Studio",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
        }
    }
    public class Studio:Form {
        internal const string ReleaseVersion="1.0.1-LAB";
        internal const string ProjectUrl="https://github.com/YuriPHB/POS-Printer-Studio";
        const string Verse="“Deus é amor.” — 1 João 4:8";
        readonly Color dark=Color.FromArgb(15,43,60), teal=Color.FromArgb(13,110,112), bg=Color.FromArgb(239,244,248);
        readonly string dataDir;
        string ProfilePath{get{return Path.Combine(dataDir,"profile.xml");}}
        string LogPath{get{return Path.Combine(dataDir,"diagnostico.log");}}
        ComboBox mode,ports,queues,baud,width,encoding,align,type;TextBox ip,editor,log,status,source;
        NumericUpDown tcp,table,feed,threshold,qrSize,pdfPage;CheckBox bold,dither,advanced,cancelAsian;
        Label summary,state,deviceHint;PictureBox preview;TabControl tabs; Button confirmPrint,refreshBtn,saveBtn;
        bool busy,awaitingPhysical;string selectedFile="",lastTarget="";byte[] lastPayload;Profile saved=new Profile();
        public Studio():this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YuriPHB","ThermalUltimate2")){}
        internal Studio(string dataDirectory){
            dataDir=dataDirectory;
            Directory.CreateDirectory(dataDir);
            try{if(File.Exists(ProfilePath))saved=Data.Load<Profile>(ProfilePath);}catch{}
            Text="YuriPHB | POS Printer Studio "+ReleaseVersion; Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);Font=new Font("Segoe UI",10);
            StartPosition=FormStartPosition.CenterScreen;MinimumSize=new Size(900,690);Size=new Size(1040,780);BackColor=bg;AutoScaleMode=AutoScaleMode.Dpi;
            var header=new Panel{Dock=DockStyle.Top,Height=88,BackColor=dark,Padding=new Padding(20,12,20,8)};
            var title=new Label{Text="POS PRINTER STUDIO",ForeColor=Color.White,Font=new Font("Segoe UI Semibold",22),Dock=DockStyle.Top,Height=45};
            summary=new Label{Text="YuriPHB LAB  •  "+ReleaseVersion+"  |  58 / 80 mm",ForeColor=Color.Gainsboro,Dock=DockStyle.Fill};header.Controls.Add(summary);header.Controls.Add(title);
            var footer=new Label{Dock=DockStyle.Bottom,Height=32,Text="YuriPHB LAB  |  "+Verse,ForeColor=Color.White,BackColor=dark,TextAlign=ContentAlignment.MiddleCenter};
            tabs=new TabControl{Dock=DockStyle.Fill,Padding=new Point(16,8)};
            Controls.Add(tabs);Controls.Add(footer);Controls.Add(header);
            BuildConfig();BuildPrint();BuildDiag();BuildHistory();BuildHelp();
            FormClosing+=(s,e)=>{if(busy){e.Cancel=true;MessageBox.Show("Aguarde a operação atual.");}};
            Shown+=async(s,e)=>{await RefreshDetected();Restore();WriteLog("Pronto. Selecione a impressora e execute Teste ASCII.");};
        }
        static FlowLayoutPanel Row(){return new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,WrapContents=true,Margin=new Padding(0,3,0,3),Padding=new Padding(0,2,0,2)};}
        TabPage Page(string title){var p=new TabPage(title){BackColor=bg,Padding=new Padding(16),AutoScroll=true};tabs.TabPages.Add(p);return p;}
        FlowLayoutPanel Stack(TabPage p){var flow=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(3)};p.Controls.Add(flow);p.Resize+=(s,e)=>{foreach(Control c in flow.Controls)c.Width=Math.Max(760,flow.ClientSize.Width-24);};return flow;}
        Label LabelOf(string text,int w=180){return new Label{Text=text,AutoSize=false,Width=w,Height=30,TextAlign=ContentAlignment.MiddleLeft,ForeColor=dark};}
        Label Section(string text){return new Label{Text=text,AutoSize=false,Width=910,Height=33,Font=new Font("Segoe UI Semibold",13),ForeColor=dark,TextAlign=ContentAlignment.MiddleLeft};}
        Label Note(string text,int h=38){return new Label{Text=text,Width=910,Height=h,ForeColor=Color.FromArgb(57,76,90),TextAlign=ContentAlignment.MiddleLeft};}
        ComboBox Combo(int w,params string[] options){var c=new ComboBox{Width=w,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(3,3,12,3)};c.Items.AddRange(options);if(c.Items.Count>0)c.SelectedIndex=0;return c;}
        TextBox Field(int w){return new TextBox{Width=w,Margin=new Padding(3,3,12,3)};}
        NumericUpDown Num(int min,int max,int n,int w=90){return new NumericUpDown{Minimum=min,Maximum=max,Value=n,Width=w};}
        Button Btn(string name,Action click,int w=170,bool primary=false){var b=new Button{Text=name,Width=w,Height=37,FlatStyle=FlatStyle.Flat,BackColor=primary?teal:Color.White,ForeColor=primary?Color.White:dark,Margin=new Padding(3)};b.FlatAppearance.BorderColor=Color.FromArgb(194,209,215);b.Click+=(s,e)=>Guard(click);return b;}
        void Guard(Action a){try{a();}catch(Exception ex){Error(ex.Message);}}
        void Error(string message){WriteLog("ERRO: "+message);MessageBox.Show(message,"POS Printer Studio",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        void Add(FlowLayoutPanel parent,params Control[] controls){foreach(var c in controls){c.Width=Math.Max(380,parent.ClientSize.Width-24);parent.Controls.Add(c);}}
        FlowLayoutPanel Line(params Control[] controls){var r=Row();foreach(var c in controls)r.Controls.Add(c);return r;}
        string Pick(ComboBox c){return c.SelectedItem==null?"":c.SelectedItem.ToString();}
        void Select(ComboBox c,string s){if(c.Items.Contains(s))c.SelectedItem=s;else if(c.Items.Count==1)c.SelectedIndex=0;else c.SelectedIndex=-1;}
        void BuildConfig(){
            var f=Stack(Page("Configurar"));
            Add(f,Section("Localize e conecte a impressora"),Note("Primeiro pareie no Windows. O PIN não é armazenado pelo aplicativo. Para USB, escolha uma fila previamente instalada.",40));
            refreshBtn=Btn("Detectar dispositivos",async()=>await RefreshDetected(),180,true);
            Add(f,Line(refreshBtn,Btn("Bluetooth",()=>Open("ms-settings:bluetooth"),145),Btn("Impressoras Windows",()=>Open("ms-settings:printers"),195),
                Btn("Portas COM",()=>Start("control.exe","bthprops.cpl"),140)));
            mode=Combo(245,"COM","RAW","TCP");mode.SelectedIndexChanged+=(s,e)=>ModeChanged();
            ports=Combo(230);queues=Combo(420);ip=Field(230);tcp=Num(1,65535,9100);baud=Combo(140,"9600","19200","38400","57600","115200");
            Add(f,Line(LabelOf("Conexão"),mode,LabelOf("COM = Bluetooth/serial; RAW = fila Windows; TCP = IP",400)));
            Add(f,Line(LabelOf("Porta COM de saída"),ports,LabelOf("Velocidade",110),baud));
            deviceHint=Note("Selecione a porta COM de saída da impressora.",40);Add(f,deviceHint);
            ports.SelectedIndexChanged+=(s,e)=>{deviceHint.Text="Porta "+Pick(ports)+" selecionada. Confirme que é a porta Bluetooth de saída.";};
            Add(f,Line(LabelOf("Fila Windows"),queues,Btn("Atualizar",async()=>await RefreshDetected(),110)));
            Add(f,Line(LabelOf("IP da impressora"),ip,LabelOf("Porta TCP",100),tcp));
            Add(f,Section("Perfil de impressão"));
            width=Combo(170,"384","432","512","576","640","832");encoding=Combo(140,"ASCII","CP850","CP860","CP1252");table=Num(0,255,2);feed=Num(0,12,3);
            encoding.SelectedIndexChanged+=(s,e)=>{switch(Pick(encoding)){case "CP850":table.Value=2;break;case "CP860":table.Value=3;break;case "CP1252":table.Value=16;break;}};
            Add(f,Line(LabelOf("Largura útil (pontos)"),width,Btn("58 mm (384)",()=>Select(width,"384"),140),Btn("80 mm (576)",()=>Select(width,"576"),140)));
            Add(f,Line(Btn("Perfil Print58P (PT-BR)",Apply58Profile,205,true),Btn("Restaurar último salvo",RestoreLastProfile,205)));
            advanced=new CheckBox{Text="Mostrar ajuste de firmware / caracteres",AutoSize=true,Checked=false};Add(f,Line(advanced));
            var adv=Line(LabelOf("Codificação",110),encoding,LabelOf("Tabela ESC t",105),table,LabelOf("Avanço",70),feed);
            cancelAsian=new CheckBox{Text="Desativar modo asiático (FS .) em texto acentuado",AutoSize=true,Checked=true};var asianRow=Line(cancelAsian);
            Add(f,adv,asianRow);advanced.CheckedChanged+=(s,e)=>{adv.Visible=advanced.Checked;asianRow.Visible=advanced.Checked;};adv.Visible=false;asianRow.Visible=false;
            Add(f,Section("Integração com o Windows"),Line(Btn("Criar fila de texto",CreateQueue,185),Btn("Tornar padrão",DefaultPrinter,155),Btn("Preferências",()=>PrinterUI("/e"),145),Btn("Abrir fila/lista",()=>PrinterUI("/o"),150)));
            Add(f,Note("Criação disponível para COM selecionada ou porta USB existente (modo RAW). Usa driver genérico, se disponível; não remove impressoras nem altera proteções.",43));
            saveBtn=Btn("Salvar perfil",SaveProfile,155,true);
            Add(f,Line(Btn("Teste ASCII",()=>SendTest(),155,true),Btn("Diagnóstico",()=>{tabs.SelectedIndex=2;},145),saveBtn,Btn("Exportar perfil",ExportProfile,155),Btn("Importar perfil",ImportProfile,155)));
            ModeChanged();
        }
        void ModeChanged(){if(mode==null||ports==null)return;string m=Pick(mode);ports.Enabled=m=="COM";baud.Enabled=m=="COM";queues.Enabled=m=="RAW";ip.Enabled=m=="TCP";tcp.Enabled=m=="TCP";}
        async Task RefreshDetected(){
            if(busy)return;string oldPort=Pick(ports),oldQueue=Pick(queues);refreshBtn.Enabled=false;
            try{
                var detected=await Task.Run(()=>SerialPort.GetPortNames().OrderBy(s=>s).ToArray());
                ports.Items.Clear();ports.Items.AddRange(detected);Select(ports,oldPort==""?saved.Port:oldPort);
                try{var q=await Task.Run(()=>Data.Printers());queues.Items.Clear();queues.Items.AddRange(q);Select(queues,oldQueue==""?saved.Queue:oldQueue);
                    summary.Text="YuriPHB LAB  •  "+ReleaseVersion+"  |  "+detected.Length+" portas COM / "+q.Length+" filas Windows";
                }catch(Exception e){WriteLog("Não foi possível ler filas: "+e.Message);}
                WriteLog("Portas: "+string.Join(", ",detected));
            }catch(Exception e){Error(e.Message);}finally{refreshBtn.Enabled=true;}
        }
        void Restore(){Select(mode,saved.Mode);Select(ports,saved.Port);Select(queues,saved.Queue);Select(baud,saved.Baud.ToString());Select(width,saved.Width.ToString());Select(encoding,saved.Encoding);
            ip.Text=saved.Host;tcp.Value=Clamp(saved.TcpPort,tcp);table.Value=Clamp(saved.Table,table);feed.Value=Clamp(saved.Feed,feed);threshold.Value=Clamp(saved.Threshold,threshold);dither.Checked=saved.Dither;cancelAsian.Checked=saved.CancelAsian;ModeChanged();}
        decimal Clamp(int n,NumericUpDown c){return Math.Max(c.Minimum,Math.Min(c.Maximum,n));}
        Profile Current(){return new Profile{Mode=Pick(mode),Port=Pick(ports),Queue=Pick(queues),Host=ip.Text.Trim(),TcpPort=(int)tcp.Value,Baud=int.Parse(Pick(baud)),Width=int.Parse(Pick(width)),Encoding=Pick(encoding),Table=(int)table.Value,Feed=(int)feed.Value,Threshold=(int)threshold.Value,Dither=dither.Checked,CancelAsian=cancelAsian.Checked};}
        void Apply58Profile(){Select(mode,"COM");Select(baud,"9600");Select(width,"384");Select(encoding,"CP850");table.Value=2;feed.Value=3;cancelAsian.Checked=true;advanced.Checked=true;WriteLog("Perfil Print58P PT-BR aplicado. Escolha sua COM de saída, teste e salve.");}
        void RestoreLastProfile(){if(!File.Exists(ProfilePath))throw new Exception("Nenhum perfil salvo ainda. Configure e teste primeiro.");var p=Data.Load<Profile>(ProfilePath);p.Check();saved=p;Restore();WriteLog("Último perfil salvo restaurado.");}
        void SaveProfile(){var p=Current();p.Check();Data.Save(ProfilePath,p);saved=p;WriteLog("Perfil salvo.");}
        void ExportProfile(){var p=Current();p.Check();using(var d=new SaveFileDialog{Filter="Perfil XML|*.xml",FileName="thermal-profile.xml"})if(d.ShowDialog()==DialogResult.OK){Data.Save(d.FileName,p);WriteLog("Perfil exportado.");}}
        void ImportProfile(){using(var d=new OpenFileDialog{Filter="Perfil XML|*.xml"})if(d.ShowDialog()==DialogResult.OK){var p=Data.Load<Profile>(d.FileName);p.Check();saved=p;Restore();WriteLog("Perfil importado na tela. Confira a porta/fila e salve se desejar.");}}
        void PrinterUI(string flag){if(Pick(queues)=="")throw new Exception("Escolha a fila no modo RAW.");Start("rundll32.exe","printui.dll,PrintUIEntry "+flag+" /n "+Quote(Pick(queues)));}
        void DefaultPrinter(){string q=Pick(queues);if(q=="")throw new Exception("Selecione a fila Windows primeiro.");if(MessageBox.Show("Definir "+q+" como padrão deste usuário?","Confirmação",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;Data.SetDefault(q);WriteLog("Padrão Windows: "+Data.DefaultQueue()+" (se alternar, confira o gerenciamento automático nas configurações).");}
        void CreateQueue(){
            if(Pick(mode)=="TCP")throw new Exception("No modo TCP utilize o envio direto; adicione uma fila TCP pelo Windows se necessário.");
            string target=Pick(mode)=="COM"?Pick(ports):"";
            if(Pick(mode)=="COM"&&target=="")throw new Exception("Selecione a COM de saída antes de criar a fila.");
            if(target==""){
                using(var dlg=new Form{Text="Porta da fila",Size=new Size(410,170),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
                    var t=new TextBox{Left=18,Top=40,Width=350,Text="USB001"};dlg.Controls.Add(new Label{Left=18,Top=10,Width=355,Text="Porta USB existente, ex.: USB001"});dlg.Controls.Add(t);
                    var ok=new Button{Text="Continuar",Left=235,Top=75,Width=130,DialogResult=DialogResult.OK};dlg.Controls.Add(ok);dlg.AcceptButton=ok;if(dlg.ShowDialog()!=DialogResult.OK)return;target=t.Text.Trim().ToUpperInvariant();}
            }
            if(!System.Text.RegularExpressions.Regex.IsMatch(target,@"^(COM[1-9][0-9]{0,3}|USB[0-9]{3,4})$"))throw new Exception("Selecione uma porta COM ou USB válida.");
            string known="YuriPHB Thermal Ultimate ("+target+")";
            if(Data.Printers().Contains(known)){if(!queues.Items.Contains(known))queues.Items.Add(known);Select(mode,"RAW");Select(queues,known);MessageBox.Show("Já existe uma fila com esse nome. Confira driver e porta no Diagnóstico Windows antes de usar. Não foi solicitada nova autorização.","Fila existente");return;}
            if(MessageBox.Show("Criar fila de texto em "+target+"? Confirme a porta correta. O Windows solicitará permissão administrativa.","Criar fila",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            var pi=new ProcessStartInfo("powershell.exe","-NoProfile -ExecutionPolicy Bypass -File "+Quote(Script("Driver.ps1"))+" -Port "+target){UseShellExecute=true,Verb="runas"};
            Process.Start(pi);WriteLog("Assistente de fila iniciado. Após concluir, atualize os dispositivos e escolha RAW.");
        }
        void BuildPrint(){
            var p=Page("Imprimir");
            var split=new SplitContainer{Size=new Size(940,620),Dock=DockStyle.Fill,SplitterDistance=570,Panel1MinSize=400,Panel2MinSize=250};p.Controls.Add(split);
            var left=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(4)};
            var right=new Panel{Dock=DockStyle.Fill,Padding=new Padding(8)};split.Panel1.Controls.Add(left);split.Panel2.Controls.Add(right);
            split.Panel1.Resize+=(s,e)=>{foreach(Control c in left.Controls)c.Width=Math.Max(380,left.ClientSize.Width-20);};
            type=Combo(185,"Texto / recibo","Texto gráfico (acentos)","Imagem","PDF (uma página)","QR Code nativo","Código de barras 39");
            type.SelectedIndexChanged+=(s,e)=>{selectedFile="";source.Text="";ClearPreview();};
            Add(left,Line(LabelOf("Tipo de impressão",145),type));
            source=Field(245);source.ReadOnly=true;
            Add(left,Line(Btn("Escolher arquivo",ChooseFile,150),source));
            editor=new TextBox{Multiline=true,ScrollBars=ScrollBars.Both,WordWrap=false,Width=525,Height=240,Font=new Font("Consolas",11),Text="YuriPHB LAB\r\nPOS PRINTER STUDIO\r\n--------------------------------\r\nRecibo de teste\r\n\r\nDeus é amor. — 1 João 4:8"};
            Add(left,editor);
            align=Combo(125,"Esquerda","Centro","Direita");bold=new CheckBox{Text="Negrito",AutoSize=true};threshold=Num(1,254,140);dither=new CheckBox{Text="Meio-tom",Checked=true,AutoSize=true};qrSize=Num(2,8,4);pdfPage=Num(1,500,1);
            Add(left,Line(LabelOf("Texto",70),align,bold),Line(LabelOf("Contraste",95),threshold,dither),Line(LabelOf("QR módulo",95),qrSize,LabelOf("Página PDF",100),pdfPage));
            Add(left,Line(Btn("Visualizar",async()=>await PreviewAsync(),135),Btn("Imprimir",async()=>await PrintAsync(),135,true),Btn("Exportar ESC/POS",async()=>await ExportPayload(),165)));
            var caption=new Label{Text="PRÉVIA • aproximada",Dock=DockStyle.Top,Height=32,ForeColor=dark};
            preview=new PictureBox{Dock=DockStyle.Fill,BackColor=Color.White,SizeMode=PictureBoxSizeMode.Zoom,BorderStyle=BorderStyle.FixedSingle};right.Controls.Add(preview);right.Controls.Add(caption);
        }
        void ChooseFile(){
            string kind=Pick(type);if(kind!="Imagem"&&kind!="PDF (uma página)")throw new Exception("Selecione Imagem ou PDF no campo de tipo.");
            using(var d=new OpenFileDialog{Filter=kind=="Imagem"?"Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.gif":"PDF|*.pdf"})if(d.ShowDialog()==DialogResult.OK){if(new FileInfo(d.FileName).Length>30000000)throw new Exception("Arquivo maior que 30 MB.");selectedFile=d.FileName;source.Text=Path.GetFileName(d.FileName);ClearPreview();}
        }
        Bitmap OpenImage(string path){using(var im=Image.FromFile(path)){if((long)im.Width*im.Height>30000000)throw new Exception("Imagem muito grande.");return new Bitmap(im);}}
        async Task<Bitmap> ImageFor(string kind,int w,string file,int page){
            if(string.IsNullOrEmpty(file)||!File.Exists(file))throw new Exception("Escolha o arquivo primeiro.");
            if(kind=="Imagem")return await Task.Run(()=>{using(var b=OpenImage(file))return EscPos.Scale(b,w);});
            string temporary=Path.Combine(dataDir,"pdf-"+Guid.NewGuid().ToString("N")+".png");
            try{
                var psi=new ProcessStartInfo("powershell.exe","-NoProfile -ExecutionPolicy Bypass -File "+Quote(Script("RenderPdf.ps1"))+" -InputFile "+Quote(file)+" -OutputFile "+Quote(temporary)+" -Page "+page+" -Width "+w){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
                string failure=await Task.Run(()=>{using(var pr=Process.Start(psi)){var err=pr.StandardError.ReadToEndAsync();var o=pr.StandardOutput.ReadToEndAsync();if(!pr.WaitForExit(40000)){try{pr.Kill();}catch{}return "Tempo limite no renderizador PDF.";}return pr.ExitCode==0?"":err.Result+" "+o.Result;}});
                if(failure!="")throw new Exception("PDF: "+failure);
                using(var b=OpenImage(temporary))return EscPos.Scale(b,w);
            }finally{TryDelete(temporary);}
        }
        async Task<byte[]> MakePayload(){
            var p=Current();string kind=Pick(type),txt=editor.Text,file=selectedFile;int pg=(int)pdfPage.Value,size=(int)qrSize.Value;bool b=bold.Checked;int a=align.SelectedIndex;
            if(kind=="Texto / recibo")return EscPos.Text(txt,p.Encoding,p.Table,p.Feed,b,a,p.CancelAsian);
            if(kind=="Texto gráfico (acentos)")return await Task.Run(()=>EscPos.TextRaster(txt,p.Width,b,a,p.Feed));
            if(kind=="QR Code nativo")return EscPos.QR(txt.Trim(),size,p.Feed);
            if(kind=="Código de barras 39")return EscPos.Barcode(txt.Trim().ToUpperInvariant(),p.Width,p.Feed);
            using(Bitmap bitmap=await ImageFor(kind,p.Width,file,pg))return await Task.Run(()=>EscPos.Raster(bitmap,p.Width,p.Threshold,p.Dither,p.Feed));
        }
        async Task PreviewAsync(){
            if(busy)return;SetBusy(true);
            try{
                var p=Current();string kind=Pick(type);
                if(kind=="Imagem"||kind=="PDF (uma página)"){var b=await ImageFor(kind,p.Width,selectedFile,(int)pdfPage.Value);SetPreview(b);}
                else if(kind=="Texto gráfico (acentos)")SetPreview(EscPos.TextBitmap(editor.Text,p.Width,bold.Checked,align.SelectedIndex));
                else {
                    // Native QR/barcode is generated by the physical printer: show content, not a simulated scannable code.
                    string text=kind=="Texto / recibo"?editor.Text:kind+"\n\n"+editor.Text+"\n\nO símbolo real será gerado pelo firmware.";
                    var bitmap=new Bitmap(p.Width,Math.Max(200,Math.Min(2400,80+text.Length*2)));
                    using(var g=Graphics.FromImage(bitmap))using(var font=new Font("Consolas",14,FontStyle.Regular,GraphicsUnit.Pixel)){g.Clear(Color.White);g.DrawString(text,font,Brushes.Black,new RectangleF(8,10,p.Width-16,bitmap.Height-20));}
                    SetPreview(bitmap);
                }
            }catch(Exception e){Error(e.Message);}finally{SetBusy(false);}
        }
        void ClearPreview(){if(preview!=null&&preview.Image!=null){var old=preview.Image;preview.Image=null;old.Dispose();}}
        void SetPreview(Bitmap b){ClearPreview();preview.Image=b;}
        async Task PrintAsync(){if(busy)return;SetBusy(true);try{var p=Current();p.Check();var payload=await MakePayload();await Dispatch(p,payload,false);}catch(Exception e){Error(e.Message);}finally{SetBusy(false);}}
        async Task ExportPayload(){if(busy)return;SetBusy(true);try{var payload=await MakePayload();using(var d=new SaveFileDialog{Filter="Dados ESC/POS|*.bin",FileName="impressao.bin"})if(d.ShowDialog()==DialogResult.OK){File.WriteAllBytes(d.FileName,payload);WriteLog("Exportados "+payload.Length+" bytes; nada enviado.");}}catch(Exception e){Error(e.Message);}finally{SetBusy(false);}}
        void BuildDiag(){
            var f=Stack(Page("Diagnóstico"));
            state=Section("Aguardando configuração");Add(f,state,Note("O teste de comunicação não comprova a impressão física. Teste sensores apenas em firmware compatível ESC/POS.",45));
            Add(f,Line(Btn("Teste completo em uma folha",()=>FullTest(),275,true)));
            Add(f,Line(Btn("Teste ASCII",SendTest,145,true),Btn("Teste de acentos",()=>SendBytes(EscPos.Text("TESTE DE ACENTOS\nJoão - Parnaíba\nSegurança, ação, coração",Pick(encoding),(int)table.Value,(int)feed.Value,false,0,cancelAsian.Checked)),165),Btn("Consultar status",()=>Diagnose(),160),Btn("Diagnóstico Windows",async()=>await WinDiag(),190)));
            Add(f,Line(Btn("Teste gráfico PT-BR",()=>SendBytes(EscPos.TextRaster("TESTE GRÁFICO PT-BR\nJoão - Parnaíba\nSegurança, ação, coração\nDeus é amor. - 1 João 4:8",Current().Width,false,0,3)),185,true),Btn("Teste de imagem",()=>TestImage(),155),Btn("Teste de QR",()=>SendBytes(EscPos.QR("YuriPHB POS Printer Studio",3,3)),140),Btn("Teste código de barras",()=>SendBytes(EscPos.Barcode("12345678",Current().Width,3)),195),Btn("Teste de avanço",()=>SendBytes(EscPos.Join(EscPos.Init(),EscPos.Feed(3))),160)));
            confirmPrint=Btn("Confirmar impressão física",()=>{if(!awaitingPhysical)return;awaitingPhysical=false;state.Text="Impressão física confirmada pelo usuário";confirmPrint.Enabled=false;WriteLog("Confirmação física: "+lastTarget);},245,true);confirmPrint.Enabled=false;
            Add(f,Line(confirmPrint,Btn("Relatar que não imprimiu",()=>{awaitingPhysical=false;confirmPrint.Enabled=false;state.Text="Falha física relatada - revise porta, papel, fila";WriteLog("Usuário relatou: não imprimiu.");},240)));
            status=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Height=240,Font=new Font("Consolas",10)};Add(f,status);
            Add(f,Line(Btn("Salvar relatório",ExportReport,175),Btn("Abrir Bluetooth",()=>Open("ms-settings:bluetooth"),175),Btn("Abrir impressoras",()=>Open("ms-settings:printers"),175)));
            Add(f,Note("Se houver trabalho pendente, revise a fila antes de repetir. Não há reenvio automático para evitar duplicidade.",45));
        }
        void SendTest(){SendBytes(EscPos.TestReceipt(Current().Width));}
        void FullTest(){var p=Current();p.Check();if(MessageBox.Show("Imprimir um teste com ASCII, português, texto gráfico, QR e código de barras? Confira os resultados no papel.","Teste completo",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;SendBytes(EscPos.FullTest(p.Width,p.Encoding,p.Table,p.CancelAsian));}
        async void SendBytes(byte[] data){if(busy)return;SetBusy(true);try{var p=Current();p.Check();await Dispatch(p,data,false);}catch(Exception e){Error(e.Message);}finally{SetBusy(false);}}
        async void Diagnose(){if(busy)return;SetBusy(true);try{var p=Current();p.Check();if(p.Mode!="RAW"&&MessageBox.Show("Consultar status ESC/POS na impressora selecionada? Alguns modelos não respondem.","Diagnóstico",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;await Dispatch(p,null,true);}catch(Exception e){Error(e.Message);}finally{SetBusy(false);}}
        async Task WinDiag(){if(busy)return;SetBusy(true);try{var p=Current();var desc=await Task.Run(()=>{var lines=new List<string>();lines.Add("Padrão: "+Data.DefaultQueue());using(var scope=new System.Management.ManagementObjectSearcher("SELECT State FROM Win32_Service WHERE Name='Spooler'"))using(var services=scope.Get())foreach(System.Management.ManagementObject service in services)lines.Add("Spooler: "+service["State"]);if(p.Port!="")lines.Add("Porta: "+p.Port+" "+Data.DeviceInfo(p.Port));if(p.Queue!="")lines.Add(Data.QueueStatus(p.Queue));return string.Join("\r\n",lines.ToArray());});WriteLog(desc);}catch(Exception e){Error(e.Message);}finally{SetBusy(false);}}
        void TestImage(){using(var b=new Bitmap(384,110))using(var g=Graphics.FromImage(b)){g.Clear(Color.White);for(int i=0;i<8;i++)g.FillRectangle(Brushes.Black,i*48,12,24,45);g.DrawString("YuriPHB | Raster 58/80 mm",Font,Brushes.Black,5,70);SendBytes(EscPos.Raster(b,Current().Width,(int)threshold.Value,dither.Checked,3));}}
        async Task Dispatch(Profile p,byte[] payload,bool onlyStatus){
            if(p.Mode=="RAW"&&!p.Queue.StartsWith("YuriPHB ",StringComparison.OrdinalIgnoreCase)&&MessageBox.Show("Use este modo somente em impressora térmica ESC/POS. Confirmar "+p.Queue+"?","Destino RAW",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            string id=Path.Combine(dataDir,"job-"+Guid.NewGuid().ToString("N"));string job=id+".xml",res=id+".result";
            if(!onlyStatus){awaitingPhysical=false;confirmPrint.Enabled=false;}
            try{
                Data.Save(job,new Job{Profile=p,Payload=payload,StatusOnly=onlyStatus});
                WriteLog((onlyStatus?"Consultando ":"Enviando para ")+p.Target);state.Text=onlyStatus?"Consultando comunicação…":"Enviando dados…";
                var psi=new ProcessStartInfo(Application.ExecutablePath,"--worker "+Quote(job)+" "+Quote(res)){UseShellExecute=false,CreateNoWindow=true};
                bool completed=await Task.Run(()=>{using(var pr=Process.Start(psi)){if(pr.WaitForExit(90000))return true;try{pr.Kill();pr.WaitForExit(2000);}catch{}return false;}});
                if(!completed||!File.Exists(res)){state.Text="Resultado desconhecido";throw new TimeoutException("Sem resultado do transporte. Pode haver trabalho parcial/pendente; não repita sem conferir.");}
                Result r=Data.Load<Result>(res);WriteLog(r.Message);
                if(onlyStatus)state.Text=r.Ok?"Consulta concluída — veja os detalhes":"Falha de comunicação";
                else{state.Text=r.Ok?"Enviado — confirme a impressão no papel":"Erro no envio";awaitingPhysical=r.Ok;lastTarget=p.Target;lastPayload=r.Ok?payload:null;confirmPrint.Enabled=awaitingPhysical;}
                if(!r.Ok)MessageBox.Show(r.Message,"Falha",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }finally{TryDelete(job);TryDelete(res);}
        }
        void BuildHistory(){
            var p=Page("Histórico");var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=48};
            top.Controls.Add(Btn("Exportar relatório",ExportReport,177));top.Controls.Add(Btn("Atualizar log",ReadLog,145));top.Controls.Add(Btn("Limpar histórico",()=>{if(MessageBox.Show("Apagar o log local?","Confirmar",MessageBoxButtons.YesNo)==DialogResult.Yes){TryDelete(LogPath);log.Clear();if(status!=null)status.Clear();}},170));
            top.Controls.Add(Btn("Reimprimir último envio",()=>{if(lastPayload==null)throw new Exception("Nenhum envio bem-sucedido nesta sessão.");if(MessageBox.Show("Reenviar o último conteúdo à impressora atualmente selecionada? Pode duplicar a impressão.","Reimprimir",MessageBoxButtons.YesNo)==DialogResult.Yes)SendBytes(lastPayload);},215));
            log=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Font=new Font("Consolas",10)};p.Controls.Add(log);p.Controls.Add(top);ReadLog();
        }
        void ReadLog(){if(log!=null)log.Text=File.Exists(LogPath)?File.ReadAllText(LogPath):"";}
        void WriteLog(string text){string line=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+" | "+text+"\r\n";if(status!=null)status.AppendText(line);if(log!=null)log.AppendText(line);try{if(File.Exists(LogPath)&&new FileInfo(LogPath).Length>1000000)File.Delete(LogPath);File.AppendAllText(LogPath,line);}catch{}}
        void ExportReport(){using(var d=new SaveFileDialog{Filter="Relatório TXT|*.txt",FileName="thermal-diagnostico.txt"})if(d.ShowDialog()==DialogResult.OK){string content=File.Exists(LogPath)?File.ReadAllText(LogPath):"";File.WriteAllText(d.FileName,"YuriPHB POS Printer Studio "+ReleaseVersion+"\r\n"+content+"\r\n"+Verse,Encoding.UTF8);}}
        void BuildHelp(){var f=Stack(Page("Ajuda / Sobre"));Add(f,Section("YuriPHB POS Printer Studio "+ReleaseVersion),Note("Yuri Gomes Junior — YuriPHB LAB. "+Verse,45),
            Section("Fluxo para iniciantes"),Note("1. Pareie a impressora no Windows (ou instale o driver USB oficial).\n2. Detecte e selecione a porta/fila correta, e escolha 58 ou 80 mm.\n3. Execute Teste ASCII e confirme que o papel saiu.\n4. Salve o perfil e acesse Imprimir.",105),
            Section("Autorização do Windows"),Note("O aplicativo abre como usuário comum; somente criar fila/driver pode solicitar UAC. A distribuição ainda não possui assinatura digital de publicador confiável; o SmartScreen pode mostrar um aviso. Não desative as proteções do Windows.",75),
            Section("Autotestes de software"),Note("A instalação executa testes automáticos sem impressora e salva o relatório local. A aprovação não comprova impressão física.",55),
            Line(Btn("Ver relatório de autotestes",()=>{string report=Script("autoteste.txt");if(!File.Exists(report))throw new Exception("Execute TESTAR-SEM-IMPRESSORA.bat primeiro.");Open(report);},250)),
            Section("Homologação de bancada — motor anterior"),Note("Print58P / MobilePrinter 58 mm, Bluetooth SPP (COM5), 9600 bps, 384 pontos: instalação, ASCII, acentos PT-BR, raster, PDF e emissão de QR/Code39 registrados em builds anteriores. Leitura de códigos e esta nova edição precisam de verificação física.",90),
            Section("Compatibilidade prevista — ainda não homologada"),Note("Outras impressoras ESC/POS de 58 e 80 mm via COM/SPP, TCP 9100 ou fila RAW Windows. USB exige fila compatível. Sensores e comandos variam por firmware. Não há garantia por marca ou modelo.",70),
            Section("Compatibilidade e segurança"),Note("ESC/POS via COM, TCP e fila RAW. Não usa driver gráfico próprio, não faz varredura, não muda política global nem desativa proteção. QR, sensores e códigos de barras dependem do firmware. Se os acentos falharem no modo texto, use Texto gráfico (acentos). PDF é renderizado por página no Windows.",75),
            Line(Btn("Abrir manual",()=>Open(Script("LEIA-ME.txt")),180),Btn("Projeto GitHub",()=>Open(ProjectUrl),155),Btn("Outros projetos",()=>Open("https://github.com/YuriPHB"),155),Btn("Abrir configurações",()=>Open("ms-settings:printers"),180)));
        }
        void SetBusy(bool on){busy=on;tabs.Enabled=!on;UseWaitCursor=on;if(!on && confirmPrint!=null)confirmPrint.Enabled=awaitingPhysical;}
        static string Script(string f){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,f);}
        static string Quote(string text){if(text.IndexOf('"')>=0)throw new ArgumentException("Caminho ou nome contém aspas.");return "\""+text+"\"";}
        static void Start(string exe,string args){Process.Start(new ProcessStartInfo(exe,args){UseShellExecute=true});}
        static void Open(string target){Start(target,"");}
        static void TryDelete(string path){try{if(File.Exists(path))File.Delete(path);}catch{}}
        protected override void Dispose(bool disposing){if(disposing)ClearPreview();base.Dispose(disposing);}
    }
}
