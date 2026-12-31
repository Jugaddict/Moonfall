#pragma once
#include <cstdint>
#include <bcrypt.h>
#include "utils/memory.hpp"
// Guard the extra row against mismatched packs and other versions of Nights.
static bool hasOrbitBanners(){
 const unsigned char expected[]={
#include "PackDigest.inc"
};
 HANDLE f=CreateFileW(L"main.pak",GENERIC_READ,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);
 if(f==INVALID_HANDLE_VALUE)return false;
 BCRYPT_ALG_HANDLE alg=nullptr;
 BCRYPT_HASH_HANDLE hash=nullptr;
 UCHAR digest[32]{}, buf[16384];
 bool ok=BCryptOpenAlgorithmProvider(&alg,BCRYPT_SHA256_ALGORITHM,nullptr,0)==0 &&
         BCryptCreateHash(alg,&hash,nullptr,0,nullptr,0,0)==0;
 while(ok){
  DWORD n=0;
  ok=ReadFile(f,buf,sizeof buf,&n,nullptr)!=0;
  if(!n)break;
  ok=ok && BCryptHashData(hash,buf,n,0)==0;
 }
 ok=ok && BCryptFinishHash(hash,digest,sizeof digest,0)==0 && !memcmp(expected,digest,32);
 if(hash)BCryptDestroyHash(hash);
 if(alg)BCryptCloseAlgorithmProvider(alg,0);
 CloseHandle(f);
 return ok;
}
static bool enableBanner(){
 // The game clamps the character index at Marina before drawing the power label.
 // Extend the comparison to Akari. Retain the native fallback for unknown IDs.
 const unsigned char stock[]={0x83,0xff,10,0x7e,5,0xbf,10,0,0,0};
 if(!hasOrbitBanners() || memcmp((const void*)0x453ac9,stock,sizeof stock))return false;
 set<unsigned char>(0x453acb,11);
 FlushInstructionCache(GetCurrentProcess(),(const void*)0x453ac9,sizeof stock);
 return true;
}
