using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace YuriPHB.Thermal {
    // SDK: geração de fluxos ESC/POS, independente do transporte.
    public static class EscPos {
        public static readonly int[] Widths = { 384, 432, 512, 576, 640, 832 };
        public static readonly int[] BaudRates = { 9600, 19200, 38400, 57600, 115200 };
        public static void RequireWidth(int width) { if (Array.IndexOf(Widths,width)<0) throw new ArgumentException("Largura em pontos não suportada."); }
        public static byte[] Init() { return new byte[] {27,64}; }
        public static byte[] Feed(int lines) {
            if (lines<0 || lines>12) throw new ArgumentException("Avanço deve ser 0–12.");
            return new byte[lines].SelectByte(10);
        }
        private static byte[] SelectByte(this byte[] data, byte value) { for(int i=0;i<data.Length;i++) data[i]=value; return data; }
        public static byte[] Join(params byte[][] parts) {
            using(var m=new MemoryStream()) { foreach(var p in parts) { if(p==null)continue; m.Write(p,0,p.Length); if(m.Length>12000000)throw new ArgumentException("Trabalho muito grande (máx. 12 MB)."); } return m.ToArray(); }
        }
        public static byte[] Text(string input, string encoding, int table, int lines, bool bold, int align) { return Text(input,encoding,table,lines,bold,align,false); }
        public static byte[] Text(string input, string encoding, int table, int lines, bool bold, int align, bool cancelAsian) {
            if(string.IsNullOrWhiteSpace(input)||input.Length>16000)throw new ArgumentException("Digite de 1 a 16.000 caracteres.");
            if(table<0||table>255||align<0||align>2)throw new ArgumentException("Opção inválida.");
            Encoding enc;
            switch(encoding){case "ASCII":enc=Encoding.ASCII;break;case "CP850":enc=Encoding.GetEncoding(850);break;case "CP860":enc=Encoding.GetEncoding(860);break;case "CP1252":enc=Encoding.GetEncoding(1252);break;default:throw new ArgumentException("Codificação inválida.");}
            string cleaned=Regex.Replace(input.Replace("\r\n","\n").Replace("\r","\n"),@"[\x00-\x08\x0B-\x1F\x7F]","");
            return Join(Init(),cancelAsian&&encoding!="ASCII"?new byte[]{28,46}:null,encoding=="ASCII"?null:new byte[]{27,116,(byte)table},new byte[]{27,97,(byte)align,27,69,(byte)(bold?1:0)},enc.GetBytes(cleaned),new byte[]{27,69,0,10},Feed(lines));
        }
        // Unicode raster fallback: Windows draws glyphs rather than relying on firmware code pages.
        public static Bitmap TextBitmap(string input,int width,bool bold,int align) {
            RequireWidth(width);
            if(string.IsNullOrWhiteSpace(input)||input.Length>16000||align<0||align>2)throw new ArgumentException("Texto ou alinhamento inválido.");
            string cleaned=Regex.Replace(input.Replace("\r\n","\n").Replace("\r","\n").Replace("\t","    "),@"[\x00-\x08\x0B-\x1F\x7F]","");
            using(var font=new Font("Consolas",18,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
            using(var measure=new Bitmap(1,1))
            using(var gm=Graphics.FromImage(measure))
            using(var fmt=(StringFormat)StringFormat.GenericTypographic.Clone()) {
                fmt.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                int rowHeight=(int)Math.Ceiling(font.GetHeight(gm))+4;
                int cellWidth=Math.Max(1,(int)Math.Ceiling(gm.MeasureString("W",font,PointF.Empty,fmt).Width));
                int capacity=Math.Max(1,(width-12)/cellWidth);
                var rows=new List<string>();
                foreach(string line in cleaned.Split('\n')){
                    if(line.Length==0){rows.Add("");continue;}
                    for(int offset=0;offset<line.Length;offset+=capacity)rows.Add(line.Substring(offset,Math.Min(capacity,line.Length-offset)));
                }
                int height=12+rowHeight*rows.Count;
                if(height>12000)throw new ArgumentException("Texto gráfico muito longo; divida em partes.");
                var bmp=new Bitmap(width,Math.Max(24,height),PixelFormat.Format24bppRgb);
                using(var g=Graphics.FromImage(bmp)){
                    g.Clear(Color.White);g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
                    for(int i=0;i<rows.Count;i++){
                        var row=rows[i];float actual=g.MeasureString(row,font,PointF.Empty,fmt).Width;
                        float x=align==1?(width-actual)/2f:align==2?width-6-actual:6;
                        g.DrawString(row,font,Brushes.Black,new PointF(Math.Max(6,x),6+i*rowHeight),fmt);
                    }
                }
                return bmp;
            }
        }
        public static byte[] TextRaster(string input,int width,bool bold,int align,int feed) {
            using(var b=TextBitmap(input,width,bold,align))return Raster(b,width,170,false,feed);
        }
        // Native QR model 2: ESC/POS compatible firmware only.
        static byte[] QrCmd(byte[] payload) {
            int len=payload.Length; if(len>65535)throw new ArgumentException("QR inválido.");
            return Join(new byte[]{29,40,107,(byte)(len&255),(byte)(len>>8)},payload);
        }
        public static byte[] QR(string input,int size,int lines) {
            if(string.IsNullOrWhiteSpace(input)||input.Length>512||size<2||size>8)throw new ArgumentException("QR: 1–512 caracteres; módulo 2–8.");
            byte[] data=Encoding.UTF8.GetBytes(input);
            if(data.Length>1024)throw new ArgumentException("QR excede 1.024 bytes.");
            return Join(Init(),new byte[]{27,97,1},QrCmd(new byte[]{49,65,50,0}),QrCmd(new byte[]{49,67,(byte)size}),QrCmd(new byte[]{49,69,49}),
                QrCmd(Join(new byte[]{49,80,48},data)),QrCmd(new byte[]{49,81,48}),new byte[]{10},Feed(lines));
        }
        // Code 39 HRI; use only documented alphanumeric symbols, no start/stop stars supplied.
        public static byte[] Barcode(string code,int width,int lines) {
            RequireWidth(width); if(string.IsNullOrWhiteSpace(code)||!Regex.IsMatch(code,@"\A[0-9A-Z .$/+%\-]+\z"))throw new ArgumentException("Code 39: números, maiúsculas e símbolos permitidos.");
            if(code.Length>Math.Min(30,(width-40)/32-2))throw new ArgumentException("Código muito comprido para a largura; reduza caracteres ou use QR.");
            byte[] data=Encoding.ASCII.GetBytes(code);
            return Join(Init(),new byte[]{27,97,1,29,72,2,29,104,64,29,119,2,29,107,69,(byte)data.Length},data,new byte[]{10},Feed(lines));
        }
        public static Bitmap Scale(Image im,int width) {
            RequireWidth(width); if(im.Width<=0||im.Height<=0 || (long)im.Width*im.Height>30000000)throw new ArgumentException("Imagem grande demais.");
            int height=Math.Max(1,(int)Math.Round((double)im.Height*width/im.Width)); if(height>12000)throw new ArgumentException("Imagem muito longa (máx. 12.000 pontos).");
            var bmp=new Bitmap(width,height,PixelFormat.Format24bppRgb);
            using(var g=Graphics.FromImage(bmp)){g.Clear(Color.White);g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(im,0,0,width,height);}
            return bmp;
        }
        // GS v 0; rows split to avoid oversized firmware buffers.
        public static byte[] Raster(Bitmap img,int width,int threshold,bool dither,int feed) {
            if(threshold<1||threshold>254)throw new ArgumentException("Contraste inválido.");
            using(Bitmap b=Scale(img,width)) using(var m=new MemoryStream()) {
                byte[] init=Init();m.Write(init,0,init.Length);
                int columns=width/8;
                int[,] matrix={{0,8,2,10},{12,4,14,6},{3,11,1,9},{15,7,13,5}};
                for(int y0=0;y0<b.Height;y0+=128) {
                    int rows=Math.Min(128,b.Height-y0);
                    byte[] header={29,118,48,0,(byte)(columns&255),(byte)(columns>>8),(byte)(rows&255),(byte)(rows>>8)};
                    m.Write(header,0,header.Length);
                    byte[] bits=new byte[columns*rows];
                    for(int y=0;y<rows;y++)for(int x=0;x<width;x++) {
                        Color c=b.GetPixel(x,y+y0);int lum=(c.R*299+c.G*587+c.B*114)/1000;
                        int t=threshold+(dither?(matrix[(y+y0)%4,x%4]-8)*11:0);
                        if(lum<Math.Max(0,Math.Min(255,t)))bits[y*columns+x/8]|=(byte)(128>>(x%8));
                    }
                    m.Write(bits,0,bits.Length);
                }
                var tail=Feed(feed);m.Write(tail,0,tail.Length);return m.ToArray();
            }
        }
        public static byte[] FullTest(int width,string encoding,int table,bool cancelAsian) {
            return Join(TestReceipt(width),Text("TESTE PT-BR\nJoão - Parnaíba\nSegurança, ação, coração",encoding,table,1,false,0,cancelAsian),
                TextRaster("GRÁFICO PT-BR\nJoão - Parnaíba\nSegurança, ação, coração",width,false,0,1),
                QR("YuriPHB Thermal Print Ultimate",3,1),Barcode("12345678",width,1),
                Text("YuriPHB LAB\nDeus é amor. - 1 João 4:8",encoding,table,3,false,0,cancelAsian));
        }
        public static byte[] TestReceipt(int width) {
            RequireWidth(width);
            int n=width/12; string line=new string('-',n);
            return Text("YuriPHB THERMAL ULTIMATE\nTESTE ASCII\n"+line+"\n"+new string('1',n)+"\n"+line+"\nDeus e amor - 1 Joao 4:8","ASCII",0,3,false,0);
        }
        public static string DecodeStatus(int n,int value) {
            // Many clones do not support Epson's real-time status. Validate fixed bits (0,1,4,7).
            if(value<0||value>255||(value&0x93)!=0x12)return "Resposta não reconhecida";
            if(n==1)return (value&8)!=0?"Offline informado":"Online informado";
            if(n==2)return (value&4)!=0?"Tampa aberta":((value&32)!=0?"Erro indicado":"Sem alerta de tampa/erro informado");
            if(n==3)return (value&0x6C)!=0?"Erro informado":"Sem erro informado";
            if(n==4)return (value&0x60)!=0?"Fim de papel informado":((value&0x0C)!=0?"Papel próximo do fim":"Papel disponível informado");
            return "Estado não interpretado";
        }
    }
}
