# YuriPHB POS Printer Studio

Central de projetos de impressão térmica POS/ESC/POS do YuriPHB LAB.
Windows 10/11 · 58/80 mm · Bluetooth SPP, fila RAW e TCP.

## Aplicativos

| Projeto | Situação | Downloads |
|---|---|---|
| [Thermal Print Ultimate 2.0.1](Thermal-Print-Ultimate/) | Atualização do endereço e identidade do projeto | [Instalador 2.0.1](dist/YuriPHB-Thermal-Print-Ultimate-2.0.1-Instalador.zip) · [Fonte](dist/YuriPHB-Thermal-Print-Ultimate-2.0.1-Windows.zip) |
| Thermal Print Ultimate 2.0 Stable (RC3) | Build homologada em Print58P 58 mm | [Instalador compilado](dist/YuriPHB-Thermal-Print-Ultimate-2.0-Stable-Instalador.zip) |
| [Print58P Studio 1.0](Print58P-Studio/) | Projeto original PowerShell preservado | [Instalador 1.0](dist/YuriPHB-Print58P-Studio-Windows-1.0.zip) |

A 2.0.1 mantém o mesmo motor da RC3; os instaladores históricos continuam em
[dist](dist/). Se a versão atual funciona, não há obrigação de atualizar.
O botão GitHub agora aponta para esta central.

**CI Windows 2.0.1: [41 testes aprovados](https://github.com/YuriPHB/POS-Printer-Studio/actions/runs/50691971605).** PDF renderizado em 384x213. A nova build precisa de teste físico local.

SHA-256 do instalador 2.0.1: `f6fe202396fa5d50609a33e0e87626c034a1ffa6da822529944a0a0f14f031ea`.

## Recursos compartilhados

- [Drivers e integração Windows](Drivers/) — scripts de fila genérica e limites.
- [SDK ESC/POS](SDK-ESC-POS/) — motor e transportes C#.
- [Diagnóstico](Diagnostico/) — testes automatizados e testes de bancada.
- [Instaladores](Instaladores/) — catálogo de versões, sem duplicar binários.
- [Documentação](Documentacao/) — guias e registro de homologação.

## Compatibilidade

A RC3 foi validada por Yuri em uma MobilePrinter/Print58P 58 mm (COM5,
9600, 384 pontos): instalação, ícone, ASCII, acentos PT-BR, raster e saída
de QR/Code39; PDF impresso na RC2. Leitura dos códigos, 80 mm, USB, TCP
físico, sensores e integração de fila ainda aguardam homologação.
Não se trata de driver gráfico universal. A assinatura digital ainda
está pendente; não desative as proteções do Windows.

Histórico completo preservado nos ramos [legacy-print58p-1.0](https://github.com/YuriPHB/POS-Printer-Studio/tree/legacy-print58p-1.0)
e [ultimate-2.0](https://github.com/YuriPHB/POS-Printer-Studio/tree/ultimate-2.0).

**Créditos: Yuri Gomes Junior — YuriPHB LAB, com auxílio do ChatGPT.**

> “Deus é amor.” — 1 João 4:8
