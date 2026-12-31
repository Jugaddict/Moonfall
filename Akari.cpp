// Peggle Nights 1.0 only. Calling conventions and game identifiers from
// PeggleCommunity/haggle 9faa039, SexyNights/LogicMgr.cpp and HaggleSDK.hpp.
#include <windows.h>
#include <cstring>
#include <cstdio>
#include "MinHook.h"
enum Power { Guide=1, Split=3, Blast=5 };
struct LunarEcho {
 bool armed=false;
 int trigger(int original,bool selected){
  if(!selected)return original;
  armed=true;
  return Split;
 }
 bool nextTurn(){bool v=armed; armed=false;return v;}
};
#ifdef TEST
#include <cassert>
int main(){
 LunarEcho a;
 for(int i=0;i<14;i++)assert(a.trigger(i,false)==i);
 assert(!a.nextTurn());
 assert(a.trigger(Blast,true)==Split);
 assert(a.nextTurn()&&!a.nextTurn());
 a.trigger(1,true);a.trigger(1,true);
 assert(a.nextTurn()&&!a.nextTurn());
 puts("Original powers, green split, coalescing and one-turn echo OK");
}
#else
#include "Guest.hpp"
using PowerFn=void(__fastcall*)(void*,void*,void*,void*,int,int);
using TurnFn=void(__fastcall*)(void*,void*);
using DtorFn=char*(__fastcall*)(void*,void*);
PowerFn power; TurnFn turn; DtorFn destroy;
LunarEcho echo;
volatile LONG chosen;
void __fastcall green(void* logic,void* edx,void* ball,void* peg,int id,int extra){
 int result=echo.trigger(id,chosen&&ball&&peg&&id>0&&id<=13);
 power(logic,edx,ball,peg,result,extra);
}
void __fastcall begin(void* logic,void* edx){
 turn(logic,edx);
 if(echo.nextTurn()&&chosen){
  using Activate=void(__thiscall*)(void*,int,int);
  reinterpret_cast<Activate>(0x0046AA40)(logic,Guide,1);
 }
}
char* __fastcall reset(void* logic,void* edx){
 echo={};return destroy(logic,edx);
}
bool supported(){
 MEMORY_BASIC_INFORMATION m{};
 const char* label=(const char*)0x006851D0;
 return VirtualQuery(label,&m,sizeof m)&&m.State==MEM_COMMIT&&
 !(m.Protect&(PAGE_GUARD|PAGE_NOACCESS))&&
 !memcmp(label,"Peggle Nights",14);
}
DWORD WINAPI menu(void*){
 if(!supported())return 0;
 if(MH_Initialize()!=MH_OK||
 MH_CreateHook((void*)0x0046E9C0,(void*)green,(void**)&power)!=MH_OK||
 MH_CreateHook((void*)0x0046B950,(void*)begin,(void**)&turn)!=MH_OK||
 MH_CreateHook((void*)0x00466E80,(void*)reset,(void**)&destroy)!=MH_OK||
 MH_EnableHook(MH_ALL_HOOKS)!=MH_OK){
  MessageBoxW(nullptr,L"Moonfall could not initialize. Close Haggle and check for conflicting mods.",L"Moonfall",MB_ICONERROR);return 0;
 }
 chosen=GetEnvironmentVariableW(L"MOONFALL_AKARI",nullptr,0)>0;
 puts("Moonfall | F8 opens the guest roster");
 bool held=false;
 for(;;Sleep(60)){
  HWND window=GetForegroundWindow();DWORD pid=0;
  GetWindowThreadProcessId(window,&pid);
  bool down=pid==GetCurrentProcessId()&&(GetAsyncKeyState(VK_F8)&0x8000);
  if(down&&!held){
   int ans=roster(window,chosen!=0);
   if(ans!=IDCANCEL)InterlockedExchange(&chosen,ans==101);
  }
  held=down;
 }
}
BOOL WINAPI DllMain(HINSTANCE h,DWORD event,LPVOID){
 if(event==DLL_PROCESS_ATTACH){
  module=h; HANDLE worker=CreateThread(nullptr,0,menu,nullptr,0,nullptr);
  if(!worker)return FALSE;
  CloseHandle(worker);
 }
 return TRUE;
}
#endif

