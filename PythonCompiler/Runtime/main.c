#include "map.h"
#include <math.h>
#include "runtime.h"
#include <stdio.h>
#include <stdlib.h>

int main(void)
{
    // testMap();
    PyObj* a1 = boxBool(false);
    bool b1 = boolCast_pyObj(a1);
    PyObj* a2 = boxBool(true);
    bool b2 = boolCast_pyObj(a2);
    PyObj* a3 = boxInt(0);
    bool b3 = boolCast_pyObj(a3);
    PyObj* a4 = boxInt(2);
    bool b4 = boolCast_pyObj(a4);
    PyObj* a5 = boxInt(-3);
    bool b5 = boolCast_pyObj(a5);
    PyObj* a6 = boxFloat(0.0);
    bool b6 = boolCast_pyObj(a6);
    PyObj* a7 = boxFloat(5.5);
    bool b7 = boolCast_pyObj(a7);
    PyObj* a8 = boxFloat(-7.7);
    bool b8 = boolCast_pyObj(a8);

    return 0;
}