# YuriPHB POS Printer Studio 1.0.0
Aplicativo C#/.NET Framework para Windows 10/11. Painel integrado para usuários, técnicos e profissionais de bancada: configuração, impressão ESC/POS, diagnóstico, histórico e ajuda.

## Instalação
Extraia todo o ZIP e execute `INSTALAR.bat`. O pacote-fonte compila com .NET Framework; o pacote compilado instala após autotestes. O aplicativo preserva perfis e filas Windows. Veja [LEIA-ME.txt](LEIA-ME.txt).

## Compatibilidade
- Validado em builds anteriores: Print58P/MobilePrinter 58 mm, COM5/SPP, 9600 bps, 384 pontos, impressão ASCII, PT-BR, raster, PDF, QR/Code39 (somente emissão), instalação e ícone.
- Previsto, não homologado: demais modelos ESC/POS 58/80 mm via COM, TCP ou fila RAW; USB com fila compatível. Leitura dos códigos, sensores, fila Windows e impressão física da edição 1.0.0 ainda pendentes.
- Sem driver gráfico universal, BLE sem COM ou assinatura digital de publicador confiável. Não desative as proteções do Windows.

## Recursos
- Perfis, portas COM/filas Windows, TCP, texto, imagem, PDF por página, QR, Code39, teste completo em uma folha e exportação ESC/POS.
- Diagnóstico Windows, testes de comunicação, confirmação física manual, histórico e relatórios.
- Motor e transportes mantidos da base 2.0.1; nova identidade pública 1.0.0.

**Yuri Gomes Junior — YuriPHB LAB, com auxílio do ChatGPT.**
> “Deus é amor.” — 1 João 4:8
