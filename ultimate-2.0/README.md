# YuriPHB Thermal Print Ultimate 2.0 RC1
Aplicativo C#/.NET Framework para Windows 10/11, com instalação local e
modo portátil, perfis de 58 mm e 80 mm, transporte COM/SPP, TCP e RAW
por fila compatível ESC/POS. A edição Print58P Studio 1.0 permanece separada.

## Instalar
Extraia o pacote inteiro e execute `INSTALAR.bat`. O instalador gera o
executável localmente com o compilador C# que acompanha .NET Framework e
executa os autotestes antes de instalar. Use `ABRIR-PORTATIL.bat` para
testar sem instalar. Veja [LEIA-ME.txt](LEIA-ME.txt).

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
RC1 ainda precisa de homologação física, inclusive na 58P já testada
com a versão anterior. Não é um driver gráfico universal. Não há suporte
BLE sem COM, impressora virtual, serviço REST, descoberta de IP automática,
sensor infalível ou garantia de todos os firmwares. O usuário confirma
a impressão física; envio e aceitação da fila não bastam.
Os textos de diagnóstico não incluem recibos; o trabalho usa arquivo
temporário local removido na conclusão normal.

**Créditos: YuriPHB LAB.**

> "Deus é amor." — 1 João 4:8
