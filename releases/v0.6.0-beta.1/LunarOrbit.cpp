// Peggle Nights 1.0 only. Calling conventions and game identifiers from
// PeggleCommunity/haggle 9faa039, SexyNights/LogicMgr.cpp and HaggleSDK.hpp.
#include <windows.h>
#include <cstring>
#include <cstdio>
#include "MinHook.h"
using PowerFn=void(__fastcall*)(void*,void*,void*,void*,int,int);
using TurnFn=void(__fastcall*)(void*,void*);
using DtorFn=char*(__fastcall*)(void*,void*);
PowerFn power; TurnFn turn; DtorFn destroy;
#include "Orbit.hpp"
#include "OrbitBanner.hpp"
static Orbit orbit;
// Nights 1.0 only. The bundled SDK incorrectly points to Deluxe gravity.
static float& gravity=*reinterpret_cast<float*>(0x006C77CC);
static void record(const char* event,int powerId=0){
 FILE* log=fopen("mods/LunarOrbit.log","a");
 if(log){fprintf(log,"%lu %s power=%d gravity=%.7f\n",(unsigned long)GetTickCount(),event,powerId,gravity);fclose(log);}
}
// ShotExtender is unused by all 11 masters and all 60 stock challenges.
// Only Akari's new definition emits it in the Moonfall pack.
constexpr int orbitToken=8, split=3;
void __fastcall green(void* logic,void* edx,void* ball,void* peg,int id,int extra){
 // Zero requests the current player's default green power.
 int resolved=id;
 if(!id && logic){
    auto data=static_cast<const char*>(logic);
    int player=-1;
    memcpy(&player,data+0x1ac,4);
    if(player==0 || player==1)memcpy(&resolved,data+0x250+4*player,4);
 }
 const bool lunar=ball && peg && id==0 && resolved==orbitToken;
 record("resolved",resolved);
 record("trigger",id);
 if(lunar && orbit.start(true,gravity))record("orbit-start",resolved);
 power(logic,edx,ball,peg,lunar?split:id,extra);
 if(lunar)record("split-dispatched",split);
}
void __fastcall begin(void* logic,void* edx){
 if(orbit.finish(gravity))record("orbit-end");
 turn(logic,edx);
 record("turn");
}
char* __fastcall reset(void* logic,void* edx){
 if(orbit.finish(gravity))record("orbit-exit");
 return destroy(logic,edx);
}
bool supported(){
 MEMORY_BASIC_INFORMATION m{};
 const char* label=(const char*)0x006851D0;
 return VirtualQuery(label,&m,sizeof m)&&m.State==MEM_COMMIT&&
 !(m.Protect&(PAGE_GUARD|PAGE_NOACCESS))&&
 !memcmp(label,"Peggle Nights",14);
}
DWORD WINAPI menu(void*){
 if(!supported() || gravity!=0.05f)return 0;
 if(MH_Initialize()!=MH_OK||
 MH_CreateHook((void*)0x0046E9C0,(void*)green,(void**)&power)!=MH_OK||
 MH_CreateHook((void*)0x0046B950,(void*)begin,(void**)&turn)!=MH_OK||
 MH_CreateHook((void*)0x00466E80,(void*)reset,(void**)&destroy)!=MH_OK||
 MH_EnableHook(MH_ALL_HOOKS)!=MH_OK){
  MessageBoxW(nullptr,L"Moonfall could not initialize. Close Haggle and check for conflicting mods.",L"Moonfall",MB_ICONERROR);return 0;
 }
 record("ready"); record(enableBanner()?"banner-12":"banner-stock"); return 0;
}
BOOL WINAPI DllMain(HINSTANCE h,DWORD event,LPVOID){
 if(event==DLL_PROCESS_ATTACH){
  HANDLE worker=CreateThread(nullptr,0,menu,nullptr,0,nullptr);
  if(!worker)return FALSE;
  CloseHandle(worker);
 }
 return TRUE;
}
