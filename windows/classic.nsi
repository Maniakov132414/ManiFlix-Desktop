Unicode True
!include "MUI2.nsh"
Name "ManiFlix"
OutFile "target\release\ManiFlix-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\ManiFlix"
RequestExecutionLevel user
SetCompressor /SOLID lzma
SetCompressorDictSize 8
!define MUI_ICON "assets\icon.ico"
!define MUI_UNICON "assets\icon.ico"
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Vietnamese"

!include "Win\COM.nsh"
!include "LogicLib.nsh"

!macro RemoveOwnedShortcut link owner
  StrCpy $0 0
  StrCpy $1 0
  !insertmacro ComHlpr_CreateInProcInstance ${CLSID_ShellLink} ${IID_IShellLink} r0 ""
  ${If} $0 P<> 0
    ${IUnknown::QueryInterface} $0 '("${IID_IPersistFile}",.r1)'
    ${If} $1 P<> 0
      ${IPersistFile::Load} $1 '("${link}",0).r2'
      ${If} $2 = 0
        ${IShellLink::GetPath} $0 '(.r3,${NSIS_MAX_STRLEN},0,0).r2'
        ${If} $2 = 0
        ${AndIf} $3 == "${owner}\ManiFlix.exe"
          Delete "${link}"
        ${EndIf}
      ${EndIf}
      ${IUnknown::Release} $1 ""
    ${EndIf}
    ${IUnknown::Release} $0 ""
  ${EndIf}
!macroend

!include "FileFunc.nsh"
Var UpdateProcess
Function .onInit
  ${GetParameters} $0
  ClearErrors
  ${GetOptions} $0 "/UPDATE=" $UpdateProcess
  IfErrors done
  StrCmp $UpdateProcess "" done
  StrCpy $0 $UpdateProcess
  System::Call 'kernel32::OpenProcess(i 0x100000, i 0, i r0) p.r1'
  StrCmp $1 0 done
  System::Call 'kernel32::WaitForSingleObject(p r1, i 30000) i.r2'
  System::Call 'kernel32::CloseHandle(p r1)'
  StrCmp $2 0 done
  Abort
  done:
FunctionEnd

Section
  SetShellVarContext current
  SetOutPath "$INSTDIR"
  File "target\release\ManiFlix.exe"
  SetOutPath "$INSTDIR\Native"
  File /r /x "ManiFlix.exe" /x "*.pdb" "target\release\Native\*.*"
  SetOutPath "$INSTDIR"
  !insertmacro RemoveOwnedShortcut "$SMPROGRAMS\ManiFlix Rust.lnk" "$LOCALAPPDATA\Programs\ManiFlix-Rust"
  !insertmacro RemoveOwnedShortcut "$DESKTOP\ManiFlix Rust.lnk" "$LOCALAPPDATA\Programs\ManiFlix-Rust"
  File /oname=ManiFlix.ico "assets\icon.ico"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateShortcut "$SMPROGRAMS\ManiFlix.lnk" "$INSTDIR\ManiFlix.exe" "" "$INSTDIR\ManiFlix.ico" 0
  CreateShortcut "$DESKTOP\ManiFlix.lnk" "$INSTDIR\ManiFlix.exe" "" "$INSTDIR\ManiFlix.ico" 0
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ManiFlix" "DisplayName" "ManiFlix"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ManiFlix" "DisplayIcon" "$INSTDIR\ManiFlix.exe"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ManiFlix" "DisplayVersion" "3.6.13"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ManiFlix" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  StrCmp $UpdateProcess "" +2
  Exec '"$INSTDIR\ManiFlix.exe"'
SectionEnd

Section "Uninstall"
  SetShellVarContext current
  !include "target\release\remove-native.nsh"
  !insertmacro RemoveOwnedShortcut "$DESKTOP\ManiFlix.lnk" "$INSTDIR"
  !insertmacro RemoveOwnedShortcut "$SMPROGRAMS\ManiFlix.lnk" "$INSTDIR"
  Delete "$INSTDIR\ManiFlix.ico"
  Delete "$INSTDIR\ManiFlix.exe"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ManiFlix"
SectionEnd
