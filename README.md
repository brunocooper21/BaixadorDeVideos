# Baixador de Vídeos

**Projeto gratuito e de código aberto** (GPL-3.0-or-later). Aplicativo Windows x64 com interface gráfica para organizar e baixar vídeos cujo download seja autorizado. Projeto independente, não afiliado ao YouTube, ao yt-dlp, ao FFmpeg ou ao Deno.

> [!IMPORTANT]
> Use exclusivamente conteúdo cujo download seja permitido pelos titulares e pelos termos da plataforma. Um vídeo publicamente visível não é automaticamente autorizado para download. No YouTube, respeite os [Termos de Serviço](https://www.youtube.com/t/terms): utilize somente formas de download permitidas pelo serviço, pela autorização exigida da plataforma e dos titulares, ou pela legislação aplicável. Não use o programa para obter conteúdo privado, pago, protegido ou para contornar controles de acesso. O programa não confirma automaticamente a licença de cada vídeo.

## Recursos

- Um vídeo ou lote de até 500 links diretos de arquivos MP4, WebM, M4V, MOV, MKV ou AVI (quando a origem disponibilizar download autorizado). Links com tokens, credenciais, manifestos e páginas de outros sites não são aceitos.
- Modos de vídeo individual, lote e playlist do YouTube, **somente quando o download for permitido** nos termos descritos acima. Até 1080p quando disponível.
- Sugestão de nomes, edição, escolha do destino, progresso e resumo de pendências. Não sobrescreve arquivos existentes.
- Confirmação de autorização antes de qualquer download. Sem login, importação de cookies ou funções para remover DRM.
- Instalador leve, sem incluir vídeos, bibliotecas de terceiros de download ou arquivos pessoais. Instala as dependências à parte, com sua confirmação.

## Instalação

1. Em [Releases](https://github.com/brunocooper21/BaixadorDeVideos/releases), baixe o ZIP da edição pública, extraia e execute o instalador Windows 10/11 x64.
2. Abra o atalho **Baixador de Vídeos Público**. Clique em **Instalar dependências** se elas não estiverem disponíveis. O winget instala yt-dlp, FFmpeg e Deno em seu perfil de usuário.
3. O modo de link direto vem selecionado por padrão. Escolha um modo, informe links que você tem autorização para baixar e o local de destino.
4. Revise os nomes e clique em **Baixar vídeos**. Leia a confirmação de autorização; aguarde o resultado.
5. **Abrir local** abre a pasta dos arquivos.

Esta edição instala em uma pasta diferente das versões anteriores e não apaga vídeos. Pode haver incompatibilidades com futuras alterações de sites ou dependências. Não é um serviço de streaming, nem garante acesso a qualquer vídeo. Não inclua credenciais ou URLs privadas.

## Testes e exemplos

Os testes não dependem de filmes, canais comerciais ou conteúdos protegidos. `TestRules.cs` valida URLs, nomes, formato de saída e avisos. `teste_integracao.py` gera dois vídeos sintéticos com FFmpeg, serve-os em um servidor HTTP local temporário e confere os downloads individuais e em lote, os hashes e a decodificação. Não distribui esses vídeos no instalador.

Para executar os testes, com .NET SDK 8+, Python com yt-dlp e FFmpeg no PATH:

```powershell
dotnet build TestRules.csproj -c Release
dotnet .\bin\Release\net8.0\TestRules.dll
python teste_integracao.py dotnet .\bin\Release\net8.0\TestRules.dll
```

Para exemplos externos, escolha mídias que ofereçam download expressamente autorizado, como arquivos com licença CC0 no [Wikimedia Commons](https://commons.wikimedia.org/); confira a licença e as eventuais condições na página de cada arquivo antes de copiar seu link direto.

## Compilar

Windows x64, .NET Framework 4.8, .NET SDK 8 ou superior e NSIS 3 Unicode. Execute no PowerShell:

```powershell
.\build.ps1
```

Use `-Makensis` se necessário. O instalador gerado inclui o executável, documentação e avisos de licença; yt-dlp, FFmpeg e Deno são obtidos separadamente pelo winget. O código-fonte correspondente está neste repositório.

## Licença e avisos

O código próprio está sob GNU GPL versão 3 ou posterior ([LICENSE](LICENSE)). O download oficial é gratuito. Terceiros podem redistribuir e cobrar por cópias se cumprirem a GPL. A licença do programa **não concede direitos sobre os vídeos**. As dependências mantêm suas próprias licenças, conforme [AVISOS-TERCEIROS.txt](AVISOS-TERCEIROS.txt) e [NSIS-COPYRIGHT.txt](NSIS-COPYRIGHT.txt).

### 1.2.2 — edição pública

Baseada na edição 1.2.1, preserva os modos de download, acrescenta avisos permanentes e uma confirmação para todos os modos, usa uma instalação separada e seleciona o modo de link direto por padrão. Compilação e testes de laboratório validados; esta edição ainda precisa de validação da interface e do instalador em Windows real.
