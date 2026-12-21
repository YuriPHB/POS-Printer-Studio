# YuriPHB POS Printer Studio 1.0.0

Painel de configuração, impressão e diagnóstico para impressoras térmicas POS/ESC/POS, voltado a usuários, técnicos e manutenção de bancada. Windows 10/11 · 58/80 mm · Bluetooth SPP, RAW e TCP.

**Versão oficial 1.0.0 — marco inicial do projeto.** Motor consolidado da base 2.0.1. A compilação e os testes da nova edição são acompanhados em [GitHub Actions](https://github.com/YuriPHB/POS-Printer-Studio/actions). Não confundir testes de software com homologação física.

## Distribuição
- [Código-fonte e instruções](Thermal-Print-Ultimate/)
- [Instaladores](Instaladores/)
- [Drivers e integração Windows](Drivers/)
- [SDK ESC/POS](SDK-ESC-POS/)
- [Diagnóstico](Diagnostico/)
- [Documentação](Documentacao/)

## Compatibilidade
| Situação | Equipamento / recurso |
|---|---|
| Teste físico em builds anteriores | MobilePrinter / Print58P 58 mm, COM5, 9600 bps, 384 pontos: instalação, ASCII, acentos, raster, PDF e emissão QR/Code39 |
| Previsto, não homologado | Outros modelos ESC/POS 58/80 mm via COM/SPP, TCP e RAW/USB com fila compatível |
| Pendente | Teste físico 1.0.0, leitura dos códigos, USB, 80 mm, TCP físico, sensores e integração de fila |

Não é driver gráfico universal. A assinatura digital ainda está pendente; não desative proteções do Windows.

Outros projetos: [YuriPHB](https://github.com/YuriPHB).

**Créditos: Yuri Gomes Junior — YuriPHB LAB, com auxílio do ChatGPT.**

> “Deus é amor.” — 1 João 4:8
