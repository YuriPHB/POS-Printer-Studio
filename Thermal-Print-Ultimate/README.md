# YuriPHB Thermal Print Ultimate 2.0.1
Aplicativo C#/.NET Framework para Windows 10/11, com instalação local e
modo portátil, perfis de 58 mm e 80 mm, transporte COM/SPP, TCP e RAW
por fila compatível ESC/POS. A edição Print58P Studio 1.0 permanece separada.

## Instalar
Extraia o pacote inteiro e execute `INSTALAR.bat`. O instalador gera o
executável localmente com o compilador C# que acompanha .NET Framework e
executa os autotestes antes de instalar. Use `ABRIR-PORTATIL.bat` para
testar sem instalar. Veja [LEIA-ME.txt](LEIA-ME.txt).

## Correção da RC2
Na Print 58P em teste físico, ASCII, QR e código de barras saíram em papel;
CP850 produziu ideogramas. O modo texto pode agora enviar FS . antes de ESC t;
se o firmware não oferecer suporte, use Texto gráfico (acentos), que gera
bitmap Unicode no Windows. O usuário validou a correção de acentos na RC2 em impressora física de 58 mm.

## Novidades da 2.0.1
- Novo endereço da central: https://github.com/YuriPHB/POS-Printer-Studio.
- Mesmo motor ESC/POS da RC3 homologada; nova build exige teste local.

## Novidades da RC3
- Ícone próprio no executável, janela e atalhos. Metadados YuriPHB LAB; isso não é assinatura digital.
- Manifesto de usuário comum; só criação de fila/driver solicita elevação.
- Perfil Print58P PT-BR e restauração do último perfil salvo.
- Teste completo de ASCII, acentos, raster, QR e Code39.
- Evita solicitar elevação novamente ao encontrar uma fila de mesmo nome; confira o driver/porta.

## O que está incluído
- Assistente de configuração, detecção COM/filas Windows, teste físico guiado.
- Perfis 384/432/512/576/640/832 pontos; codificação e avanço ajustáveis.
- Motor de texto, raster, QR nativo e Code39.
- PDF de uma página por vez via renderizador do Windows.
- Consulta de status ESC/POS quando o firmware responde; histórico local.
- Fila genérica de texto opcional, preferências, padrão Windows, diagnóstico
  do spooler, exportação de relatório, importação/exportação de perfis.
- Exportação binária ESC/POS e classes públicas de motor/transporte.
- Autotestes Windows, incluindo TCP loopback sem impressora.

## Limites
RC2 homologada pelo usuário na 58P para impressão ASCII, acentos, raster, PDF e saída de QR/Code39 (leitura não verificada). A RC3 teve instalação, ícone e teste combinado confirmados fisicamente. 80 mm, USB, TCP físico, sensores e fila Windows ainda aguardam teste. O SmartScreen pode alertar sobre o executável não assinado; não desative a proteção. Não é um driver gráfico universal. Não há suporte
BLE sem COM, impressora virtual, serviço REST, descoberta de IP automática,
sensor infalível ou garantia de todos os firmwares. O usuário confirma
a impressão física; envio e aceitação da fila não bastam.
Os textos de diagnóstico não incluem recibos; o trabalho usa arquivo
temporário local removido na conclusão normal.

**Créditos: YuriPHB LAB.**

> "Deus é amor." — 1 João 4:8
