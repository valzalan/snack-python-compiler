#include "map.h"
#include <math.h>
#include <stdarg.h>

#include "runtime.h"
#include <stdio.h>
#include <stdlib.h>

#include "iterator.h"
#include "list.h"
#include "range.h"

PyList* createIntList(int size, ...) {
    PyList* list = malloc(sizeof(PyList));
    list->base.base.type = LIST;
    list->size = size;
    list->base.next = list_next;
    list->head = malloc(sizeof(PyObject*) * size);
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        int item = va_arg(args, int);
        list->head[i] = pyObject_create_int(item);
    }
    va_end(args);
    return list;
}

int main(void)
{
    startRuntime();

    PyObject* n = pyObject_create_int(4);
    Range* range = range_create(1, n);

    // PyList* list1 = list(0);
    // PyObject* n = pyObject_create_int(1);
    // list_append(list1, n);
    // PyList* list1 = createIntList(3, 1, 2, 3,4);

    // PyObject* x = all(list1);

    // list_print(list1);
    // printf("\n");
    //
    // PyList* list2 = createIntList(3, 4, 5, 6);
    // list_print(list2);
    // printf("\n");
    //
    // Iterator* res = zip(2, list1, list2);
    // iterator_print(res);
    // printf("\n");

    stopRuntime();
    return 0;
}