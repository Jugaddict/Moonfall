#pragma once
#include <commctrl.h>
#include <gdiplus.h>
#include <shlwapi.h>
#pragma comment(lib,"gdiplus.lib")
#pragma comment(lib,"shlwapi.lib")
#pragma comment(lib,"comctl32.lib")

// Activate common controls v6 for this dialog only, without changing the game.
static HINSTANCE module;
static int roster(HWND owner,bool active){
 wchar_t path[MAX_PATH]{};
 GetModuleFileNameW(module,path,MAX_PATH);
 ACTCTXW cfg{};cfg.cbSize=sizeof cfg;cfg.lpSource=path;
 cfg.dwFlags=ACTCTX_FLAG_RESOURCE_NAME_VALID;cfg.lpResourceName=MAKEINTRESOURCEW(2);
 HANDLE ctx=CreateActCtxW(&cfg);ULONG_PTR cookie=0;
 if(ctx==INVALID_HANDLE_VALUE)return IDCANCEL;
 if(!ActivateActCtx(ctx,&cookie)){ReleaseActCtx(ctx);return IDCANCEL;}
 using Show=HRESULT(WINAPI*)(const TASKDIALOGCONFIG*,int*,int*,BOOL*);
 auto lib=LoadLibraryW(L"comctl32.dll");
 auto show=lib?(Show)GetProcAddress(lib,"TaskDialogIndirect"):nullptr;
 Gdiplus::GdiplusStartupInput input;ULONG_PTR token=0;
 HICON portrait=nullptr;
 if(Gdiplus::GdiplusStartup(&token,&input,nullptr)==Gdiplus::Ok){
  auto resource=FindResourceW(module,MAKEINTRESOURCEW(101),MAKEINTRESOURCEW(10));
  if(resource){
   auto stream=SHCreateMemStream((BYTE*)LockResource(LoadResource(module,resource)),SizeofResource(module,resource));
   if(stream){
    {Gdiplus::Bitmap art(stream);Gdiplus::Bitmap icon(96,96);
     {Gdiplus::Graphics g(&icon);g.SetInterpolationMode(Gdiplus::InterpolationModeHighQualityBicubic);g.DrawImage(&art,0,0,96,96);}
     icon.GetHICON(&portrait);}
    stream->Release();
   }
  }
 }
 TASKDIALOG_BUTTON options[]={{101,L"Akari   /   Lunar Echo\nSplit your shot on green and gain a guide next turn."},{102,L"Original roster\nUse the power of the master you picked in Nights."}};
 TASKDIALOGCONFIG dlg{};dlg.cbSize=sizeof dlg;dlg.hwndParent=owner;
 dlg.pszWindowTitle=L"Moonfall   /   Guest roster";
 dlg.pszMainInstruction=active?L"Akari is active":L"Original master is active";
 dlg.dwFlags=TDF_USE_COMMAND_LINKS|TDF_ALLOW_DIALOG_CANCELLATION|TDF_POSITION_RELATIVE_TO_WINDOW|TDF_USE_HICON_MAIN;
 dlg.hMainIcon=portrait;dlg.pButtons=options;dlg.cButtons=2;dlg.nDefaultButton=active?101:102;
 int answer=IDCANCEL;
 if(!show||FAILED(show(&dlg,&answer,nullptr,nullptr))){
  int result=MessageBoxW(owner,L"Yes: Akari - split on green, guide next turn.\nNo: Original master",L"Moonfall",MB_YESNOCANCEL);
  answer=result==IDYES?101:result==IDNO?102:IDCANCEL;
 }
 if(portrait)DestroyIcon(portrait);
 if(token)Gdiplus::GdiplusShutdown(token);
 if(lib)FreeLibrary(lib);
 DeactivateActCtx(0,cookie);ReleaseActCtx(ctx);return answer;
}
