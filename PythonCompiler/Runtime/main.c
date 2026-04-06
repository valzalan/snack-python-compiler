#include "map.h"
#include <math.h>
#include "runtime.h"
#include <stdio.h>
#include <stdlib.h>

#include "iterator.h"
#include "list.h"
#include "range.h"

int main(void)
{
    startRuntime();

    PyObject* n1 = pyObject_create_int(0);
    PyObject* n2 = pyObject_create_int(10);
    PyObject* n3 = pyObject_create_int(1);

    PyList* list = list_create(2, n1, n2);
    Range* range = range_create(2, n1, n2);
    Iterator* iter = iterator_create(range);

    PyObject* item = iterator_next(iter);
    while(item) {
        printf("%d\n", item->intValue);
        item = iterator_next(iter);
    }

    stopRuntime();
    return 0;
}
