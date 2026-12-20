# YuriPHB Thermal Print Ultimate 2.0 — Stable (build RC3)

**Edição consolidada para a Print58P de 58 mm**, homologada fisicamente pelo desenvolvedor em Bluetooth SPP. Usa exatamente o executável RC3 aprovado pelo usuário, sem recompilar.

- [Instalador Windows 2.0](dist/YuriPHB-Thermal-Print-Ultimate-2.0-Stable-Instalador.zip)
- [Relatório de homologação e orientações](dist/YuriPHB-Thermal-Print-Ultimate-2.0-Homologacao.txt)
- [Código-fonte C# e documentação](ultimate-2.0/)
- [Compilação e testes Windows: 40/40](https://github.com/YuriPHB/Print58P-Studio/actions/runs/50690926600)

Extraia todo o ZIP e execute `INSTALAR.bat`. Se já usa a RC3, não precisa reinstalar: é o mesmo aplicativo. A janela ainda exibe RC3. O SmartScreen pode alertar porque não há assinatura digital confiável. Não desative a proteção.

**Validado:** instalação/ícone, impressão ASCII, PT-BR, raster, PDF (RC2), saída de QR e Code39. A leitura dos códigos, 80 mm, USB, rede física e integração de fila Windows ainda aguardam homologação.

SHA-256 do ZIP: `491df4e5675ae3d922e5eab3f8edb5aade8bc04c5c39e8f8a95c36699429486c`.

Créditos: Yuri Gomes Junior — YuriPHB LAB, com auxílio do ChatGPT.

> "Deus é amor." — 1 João 4:8

---

## Versão 1.0 preservada
# YuriPHB Print 58P Studio
**Versão 1.0 — pré-homologação em hardware**

Utilitário Windows 10/11 para impressoras térmicas Bluetooth de 58 mm com
SPP (porta COM) e linguagem ESC/POS. Desenvolvido para YuriPHB LAB.

## Instalação

Baixe o arquivo [ZIP de instalação](dist/YuriPHB-Print58P-Studio-Windows-1.0.zip),
extraia todo o conteúdo e execute `INSTALAR.bat`. Também é possível usar
`ABRIR-PORTATIL.bat` sem instalação. O pareamento e o PIN ficam a cargo do Windows.

- Escolha a porta COM de saída no painel e faça o teste ASCII.
- Se funcionar, crie a fila Windows e teste a impressão RAW.
- Defina a impressora padrão e ajuste a codificação se necessário.
- Consulte [LEIA-ME.txt](LEIA-ME.txt) para detalhes, limitações e diagnóstico.

## Código e testes

PowerShell 5.1, WinForms e APIs de impressão do Windows; não exige Python,
dependências externas ou conexão à internet. Execute
`TESTAR-SEM-IMPRESSORA.bat` para o autoteste de sintaxe e bytes ESC/POS
sem imprimir. O driver genérico é de texto, não um driver gráfico ou
driver assinado próprio. Não há suporte garantido a BLE, imagens ou PDFs.

O pacote local teve sua estrutura e conteúdo verificados; a execução real
no Windows e a comunicação física ainda precisam de homologação.
Créditos: YuriPHB LAB.

SHA-256 do ZIP: `4f4bd52e0e0d6fb1d69c6dd949bcbeb634d216307aea3e35f1ec64e98304706f`.
