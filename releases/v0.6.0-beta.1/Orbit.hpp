#pragma once
// A new board can start before the previous turn has finished.
struct Orbit {
    bool active = false; // Nights shares one gravity value across turn callbacks.
    float prior = 0, reduced = 0;
    bool start(bool akari, float& gravity) {
        if (!akari || active || !(gravity > 0 && gravity < 1)) return false;
        active = true;
        prior = gravity;
        reduced = gravity = prior * 0.48f;
        return true;
    }
    bool finish(float& gravity) {
        if (!active) return false;
        if (gravity == reduced) gravity = prior;
        active = false;
        return true;
    }
};
