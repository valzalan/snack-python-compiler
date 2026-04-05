#include "map.h"
#include <math.h>
#include "runtime.h"
#include <stdio.h>
#include <stdlib.h>

#include "iterable.h"
#include "pyList.h"

int main(void)
{
    startRuntime();

    PyObj* n1 = boxInt(1);
    PyObj* n2 = boxInt(2);
    PyList* list = createPyList(2, n1, n2);

    Iterable* iter = iter_init(list);

    while(iter_next(iter)) {
        printf("yay?\n");
    }

    stopRuntime();
    return 0;
}
