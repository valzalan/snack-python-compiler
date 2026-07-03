#include <stdio.h>
#include "util.h"

#include <stdarg.h>
#include <stdlib.h>

#include "extern.h"
#include "object.h"
#include "runtime.h"

int max(int a, int b) {
    return a > b ? a : b;
}

int convertToIndex(PyObject* obj, int size) {
    debugPrint("convertToIndex(obj: %p, size: %d)\n", obj, size)
    if (obj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }
    int index = obj->intValue;
    if (index < 0) {
        index = size + index;
    }
    if (index < 0 || index >= size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    debugPrint("result: %d\n", index);
    return index;
}

//TODO: Unused
PyObject** createArray(int size, ...)
{
    PyObject** arr = malloc(sizeof(PyObject*) * size);
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        arr[i] = va_arg(args, PyObject*);
    }
    va_end(args);
    return arr;
}