@echo off
setlocal
rc /nologo Art.rc || exit /b 1
set M=..\sdk\deps\minhook
set L=..\loader\src
cl /nologo /EHsc /MT /O2 /std:c++20 /I%M%\include /DTEST Akari.cpp /Fe:Test.exe || exit /b 1
Test.exe || exit /b 1
cl /nologo /EHsc /MT /O2 /std:c++20 /LD /I%M%\include Akari.cpp %M%\src\hook.c %M%\src\buffer.c %M%\src\trampoline.c %M%\src\hde\hde32.c Art.res user32.lib gdi32.lib /Fe:Moonfall.dll /link /MANIFEST:EMBED,ID=2 /MANIFESTDEPENDENCY:"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='*' publicKeyToken='6595b64144ccf1df' language='*'" || exit /b 1
cl /nologo /EHsc /MT /O2 /std:c++20 /DUNICODE /D_UNICODE /I%L% /FIstdafx.hpp %L%\main.cpp %L%\utils\loader\loader.cpp %L%\utils\logger\logger.cpp user32.lib shell32.lib /Fe:Haggle.exe /link /NXCOMPAT:NO /IGNORE:4254 /DYNAMICBASE:NO /SAFESEH:NO /LARGEADDRESSAWARE /LAST:.main

