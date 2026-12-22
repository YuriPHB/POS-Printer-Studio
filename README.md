# YuriPHB POS Printer Studio — LAB 1.0.1

> Branch candidata de correção de identidade. **Os pacotes em `dist/` e links de distribuição abaixo continuam sendo da edição oficial 1.0.0**, não constituem build da LAB. Veja [evidência da candidata](Documentacao/HOMOLOGACAO-1.0.1-LAB.md).

Painel de configuração, impressão e diagnóstico para impressoras térmicas POS/ESC/POS, voltado a usuários, técnicos e manutenção de bancada. Windows 10/11 · 58/80 mm · Bluetooth SPP, RAW e TCP.

**Versão oficial 1.0.0 — marco inicial do projeto.** Motor consolidado da base 2.0.1. Compilação Windows concluída: **42 autotestes aprovados, zero falhas**; renderização PDF 384 × 213 pontos. [Resultado CI Windows](https://github.com/YuriPHB/POS-Printer-Studio/actions/runs/50702773247). Não confundir testes de software com homologação física.

## Distribuição
- [Instalador compilado 1.0.0](dist/YuriPHB-POS-Printer-Studio-1.0.0-Instalador.zip) — extraia e execute INSTALAR.bat.
- [Pacote-fonte 1.0.0](dist/YuriPHB-POS-Printer-Studio-1.0.0-Fonte.zip)
- [SHA-256](dist/SHA256SUMS.txt)
- [Código-fonte e instruções](Thermal-Print-Ultimate/)
- [Instaladores](Instaladores/)
- [Drivers e integração Windows](Drivers/)
- [SDK ESC/POS](SDK-ESC-POS/)
- [Diagnóstico](Diagnostico/)
- [Documentação](Documentacao/)

## Compatibilidade
| Situação | Equipamento / recurso |
|---|---|
| Teste físico 1.0.0 — evidência de impressão | Print58P/MobilePrinter 58 mm: recibo POS Printer Studio, ASCII, acentos PT-BR, raster de texto, emissão QR/Code39. Contraste baixo; leitura dos códigos não confirmada. |
| Testes físicos em builds anteriores | Perfil COM5/SPP, 9600 bps, 384 pontos: instalação, ícone e PDF, além das funções acima. |
| Previsto, não homologado | Outros modelos ESC/POS 58/80 mm via COM/SPP, TCP e RAW/USB com fila compatível |
| Pendente | Leitura dos códigos, PDF nesta edição, USB, 80 mm, TCP físico, sensores e integração de fila |

[Registro atualizado de homologação 1.0.0](Documentacao/HOMOLOGACAO-1.0.0.md).

Não é driver gráfico universal. A assinatura digital ainda está pendente; não desative proteções do Windows.

Outros projetos: [YuriPHB](https://github.com/YuriPHB).

**Créditos: Yuri Gomes Junior — YuriPHB LAB, com auxílio do ChatGPT.**

> “Deus é amor.” — 1 João 4:8
