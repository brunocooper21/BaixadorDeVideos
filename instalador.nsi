Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
Name "Baixador de Vídeos Público"
OutFile "Instalar Baixador de Vídeos 1.2.2 x64.exe"
InstallDir "$LOCALAPPDATA\Programs\BaixadorDeVideosPublico"
RequestExecutionLevel user
SetCompressor /SOLID lzma
VIProductVersion "1.2.2.0"
VIAddVersionKey "ProductName" "Baixador de Vídeos"
VIAddVersionKey "FileDescription" "Instalador do Baixador de Vídeos"
VIAddVersionKey "FileVersion" "1.2.2"
VIAddVersionKey "LegalCopyright" "GPL v3 ou posterior - uso autorizado"
AllowSkipFiles off
!define MUI_ICON "app.ico"
!define MUI_UNICON "app.ico"
!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\BaixadorDeVideos.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Abrir Baixador de Vídeos"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "PortugueseBR"
Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "Este instalador requer Windows de 64 bits (x64)."
    Abort
  ${EndIf}
FunctionEnd
; Ask to close the previous app normally before writing any files.
Function CheckPreviousInstallation
  check_again:
    IfFileExists "$INSTDIR\BaixadorDeVideos.exe" 0 free_to_install
    System::Call 'kernel32::CreateFileW(w "$INSTDIR\BaixadorDeVideos.exe", i 0x40000000, i 0, p 0, i 3, i 0x80, p 0) p .r0'
    StrCmp $0 -1 file_busy
    System::Call 'kernel32::CloseHandle(p r0)'
    Goto free_to_install
  file_busy:
    IfSilent end_install
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Não foi possível preparar a atualização. Se o Baixador de Vídeos estiver aberto, deixe a tarefa terminar e feche a janela. Depois clique em Repetir. Se já estiver fechado, cancele para verificar o acesso à pasta." IDRETRY check_again
  end_install:
    SetErrorLevel 1
    Abort
  free_to_install:
FunctionEnd

Section "Baixador de Vídeos"
  SetShellVarContext current
  Call CheckPreviousInstallation
  SetOutPath "$INSTDIR"
  File "BaixadorDeVideos.exe"
  File "LEIA-ME.txt"
  File "NSIS-COPYRIGHT.txt"
  File "LICENSE"
  File "AVISOS-TERCEIROS.txt"
  CreateDirectory "$SMPROGRAMS\Baixador de Vídeos Público"
  CreateShortcut "$SMPROGRAMS\Baixador de Vídeos Público\Baixador de Vídeos Público.lnk" "$INSTDIR\BaixadorDeVideos.exe"
  CreateShortcut "$DESKTOP\Baixador de Vídeos Público.lnk" "$INSTDIR\BaixadorDeVideos.exe"
  WriteUninstaller "$INSTDIR\Desinstalar.exe"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico" "DisplayName" "Baixador de Vídeos Público"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico" "DisplayIcon" "$INSTDIR\BaixadorDeVideos.exe"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico" "DisplayVersion" "1.2.2"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico" "UninstallString" '"$INSTDIR\Desinstalar.exe"'
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico" "InstallLocation" "$INSTDIR"
  WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico" "NoModify" 1
  WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico" "NoRepair" 1
SectionEnd
Section "Uninstall"
  SetShellVarContext current
  Delete "$DESKTOP\Baixador de Vídeos Público.lnk"
  Delete "$SMPROGRAMS\Baixador de Vídeos Público\Baixador de Vídeos Público.lnk"
  RMDir "$SMPROGRAMS\Baixador de Vídeos Público"
  Delete "$INSTDIR\BaixadorDeVideos.exe"
  Delete "$INSTDIR\LEIA-ME.txt"
  Delete "$INSTDIR\NSIS-COPYRIGHT.txt"
  Delete "$INSTDIR\LICENSE"
  Delete "$INSTDIR\AVISOS-TERCEIROS.txt"
  Delete "$INSTDIR\Desinstalar.exe"
  RMDir "$INSTDIR"
  DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\BaixadorDeVideosPublico"
SectionEnd
