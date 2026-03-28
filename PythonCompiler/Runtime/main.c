#include "map.h"
#include <math.h>
#include "runtime.h"
#include <stdio.h>
#include <stdlib.h>

int main(void)
{
    startRuntime();

    PyObj* a = setPyObj_int(1, 2);
    PyObj* b = setPyObj_int(2, 2);
    bool eq = cmp_pyObj(0, a, b);

    stopRuntime();
    return 0;
}