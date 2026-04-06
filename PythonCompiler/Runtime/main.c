#include "map.h"
#include <math.h>
#include "runtime.h"
#include <stdio.h>
#include <stdlib.h>

#include "iterator.h"
#include "pyList.h"
#include "range.h"

int main(void)
{
    startRuntime();

    PyObj* n1 = boxInt(0);
    PyObj* n2 = boxInt(10);
    PyObj* n3 = boxInt(1);
    PyList* list = pyList_create(2, n1, n2);
    Range* range = range_create(2, n1, n2);
    Iterator* iter = iterator_create(range);

    PyObj* item = iterator_next(iter);
    while(item) {
        printf("%d\n", item->intValue);
        item = iterator_next(iter);
    }

    stopRuntime();
    return 0;
}
