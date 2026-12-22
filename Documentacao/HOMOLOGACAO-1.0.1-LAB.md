# POS Printer Studio 1.0.1-LAB — identidade e isolamento de autoteste

**By YuriPHB — 22/12/2026. Somente candidata, sem distribuição.**

Base: `77298ad13ce2cd24ef2e94154e93e83fd27a4c12` (main). A edição oficial 1.0.0 e os ZIPs de dist permanecem inalterados.

## Alterações
- Cabeçalho ESC/POS 58/80 mm, QR da página completa, título dos erros, nome visível do trabalho RAW e texto da ajuda/relatório seguem a identidade POS Printer Studio. A fila criada anteriormente, o nome do executável e o diretório do perfil de produção permanecem compatíveis.
- Autoteste da janela usa diretório descartável ao lado do relatório, sem ler/gravar o perfil real. Dois testes novos validam cabeçalho e QR nas duas larguras.
- Identificação interna 1.0.1-LAB, assembly 1.0.1.0. Não confundir com a versão oficial distribuída.

## Validação observada
- Windows nativo, compilador .NET Framework 4.x (Framework64/v4.0.30319/csc.exe), fontes e ícone/manifesto recuperados via API e conferidos por SHA Git sem filtros. Compilação C# 5, WinForms, anycpu; retorno 0.
- **44 testes aprovados, 0 falhas, retorno 0**: includes interface, TCP loopback, ESC/POS, códigos, raster e perfil descartável. Sem impressora física, instalação, alteração de fila, assinatura ou CI.
- SHA-256 do EXE local (não publicado): `f4cf51dc32ef34abb595dd32fa3b9e2e9bf7a826bf15c745d215af010958961b`.
- SHA-256 do relatório local: `4cf28449c87d17cbeF435272162d9a49e896cf4b1192fef82035f1201da3feb6`.

## Pendências / rollback
Testar emissão e leitura física de QR/Code39, contraste, PDF, sensores, fila USB/RAW e TCP físico em 58/80 mm. Sem conclusão sobre contraste por alteração de nome. Não publicar instalador ou usar versão LAB em produção. Retorno: continuar usando a edição 1.0.0 oficial, cuja fonte e artefatos não mudaram. Não desinstalar automaticamente a versão existente.
