# Homologação POS Printer Studio 1.0.0

Compilação em Windows Server 2022 (GitHub Actions): 42 autotestes aprovados, zero falhas, incluindo construção da janela WinForms e ícone, transporte TCP simulado, codificações, raster, QR e Code39. PDF renderizado 384 × 213. [Log da execução](https://github.com/YuriPHB/POS-Printer-Studio/actions/runs/50702773247).

Teste físico anterior: Print58P/MobilePrinter 58 mm, Bluetooth COM5, 9600 bps, 384 pontos, CP850/tabela 2; ASCII, acentos, raster, PDF, emissão QR/Code39, instalação e ícone. 

## Teste físico da edição 1.0.0 — 20/12/2026
Evidência fotográfica enviada pelo usuário na sequência da publicação: a tira impressa mostra recibo com a identidade POS Printer Studio, teste ASCII, caracteres PT-BR (João, Parnaíba, Segurança, ação, coração), raster de texto, QR Code e Code39 impressos. O cabeçalho de diagnóstico legado ainda exibe Thermal Ultimate.

- **Aprovado quanto à saída física:** recibo, ASCII, PT-BR, raster de texto e emissão dos dois códigos.
- **Observação:** impressão muito clara (contraste baixo); não é possível certificar legibilidade por leitor nem integridade dos códigos pela foto.
- Perfil COM5/9600/384 pontos provém da homologação anterior; os parâmetros exatos da nova sessão não são visíveis na foto.
- **Pendentes:** leitura QR/Code39, PDF físico na 1.0.0, USB, 80 mm, TCP físico, sensores e fila Windows. Não se declarou compatibilidade universal.

A imagem pessoal não foi publicada no repositório. Os binários testados não foram alterados.

Assinatura digital de publicador confiável pendente; não desative proteções do Windows. A validação não é uma certificação de segurança.
