#include "Orbit.hpp"
#include <cassert>
#include <cstdio>
int main(){
 Orbit o; float g=.05f;
 assert(!o.start(false,g)&&g==.05f);
 assert(o.start(true,g)&&g<.025f);
 float active=g;
 assert(!o.start(true,g)&&g==active);
 // Turn callbacks may use another object. Gravity still belongs to this shot.
 assert(o.finish(g)&&g==.05f);
 assert(!o.finish(g));
 g=.07f;assert(o.start(true,g));g=.06f;
 assert(o.finish(g)&&g==.06f);
 puts("PASS normal play, reduced gravity, double green, next turn, level exit and external changes");
}
