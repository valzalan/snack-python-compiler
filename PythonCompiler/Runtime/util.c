#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#include <stdarg.h>
#include "util.h"
#include "extern.h"
#include "function.h"
#include "object.h"
#include "runtime.h"

int max(int a, int b) {
    return a > b ? a : b;
}

int min(int a, int b) {
    return a < b ? a : b;
}

int convertToIndex(PyObject* obj, int size, bool clamp) {
    debugPrint("convertToIndex(obj: %p, size: %d, clamp: %d)\n", obj, size, clamp);
    if (obj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }
    int index = obj->intValue;
    if (index < 0) {
        index = clamp ? max(size + index, 0) : size + index;
    }

    if (clamp) index = min(index, size - 1);

    if (index < 0 || index >= size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    debugPrint("result: %d\n", index);
    return index;
}

unsigned long hash_string(char* str, int length) {
    unsigned long hash = 5381;
    int c;

    // Cast to unsigned char* to ensure character values are treated as positive integers
    unsigned char *u_str = (unsigned char *) str;

    for(int i = 0; i < length; i++) {
        c = *u_str++;
        hash = ((hash << 5) + hash) + c;
    }

    return hash;
}

uint64_t hash_numeric(double canonicalValue) {
    // Handle -0.0 vs 0.0 (they have different bits but are equal)
    if (canonicalValue == 0.0) canonicalValue = 0.0;

    uint64_t bits;
    memcpy(&bits, &canonicalValue, sizeof(uint64_t));
    return bits;
}

void** allocate_ptr_array(int count, ...) {
    void** arr = malloc(count * sizeof(void*));
    va_list args;
    va_start(args, count);
    for(int i = 0; i < count; i++) {
        arr[i] = va_arg(args, void*);
    }
    va_end(args);
    return arr;
}

void registerMethod(Class* cls, char* name, void* func) {
    PyObject* method = (PyObject*) function_create_native(func, NULL, NULL);
    class_setAttribute(cls, (PyObject*) str_create(name), method);
}

void registerMethodWithParams(Class* cls, char* name, void* func, int paramCount, char** params, PyList* defaultArgs) {
    PyList* paramList = NULL;
    if (params != NULL) {
        paramList = list_create(1, str_create("self"));
        for (int i = 0; i < paramCount; i++) {
            list_append(paramList, (PyObject*) str_create(params[i]));
        }
    }

    PyObject* method = (PyObject*) function_create_native(func, defaultArgs, paramList);
    class_setAttribute(cls, (PyObject*) str_create(name), method);
}