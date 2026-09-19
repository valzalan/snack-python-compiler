#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#include <stdarg.h>
#include "util.h"
#include "extern.h"
#include "runtime.h"
#include "objects/function.h"

int64_t max(int64_t a, int64_t b) {
    return a > b ? a : b;
}

int64_t min(int64_t a, int64_t b) {
    return a < b ? a : b;
}

int convertToIndex(PyObject* obj, int size, bool clamp) {
    debugPrint("convertToIndex(obj: %p, size: %d, clamp: %d)\n", obj, size, clamp);
    if (obj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }

    //TODO: Are 32 bit indexes a problem?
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
    registerMethodWithParams(cls, name, func, 0, 0, 0);
}

void registerMethodWithParams(Class* cls, char* name, void* func, PyList* posOnlyParams, PyList* standardParams, PyList* defaults) {
    if (posOnlyParams == 0) posOnlyParams = list_create(0);
    if (standardParams == 0) standardParams = list_create(0);
    if (defaults == 0) defaults = list_create(0);

    list_prepend(posOnlyParams, (PyObject*) str_create("self"));
    Signature* params = signature_create(defaults, posOnlyParams, standardParams, NULL, NULL);
    PyObject* method = (PyObject*) function_create(name, func, params, NULL);
    class_setAttribute(cls, (PyObject*) str_create(name), method);
}

void registerBuiltinFunction(Module* builtins, char* name, void* funcPtr, PyList* posOnlyParams, PyList* standardParams, PyList* defaults) {
    if (posOnlyParams == 0) posOnlyParams = list_create(0);
    if (standardParams == 0) standardParams = list_create(0);
    if (defaults == 0) defaults = list_create(0);

    Signature* params = signature_create(defaults, posOnlyParams, standardParams, NULL, NULL);
    PyString* funcName = str_create(name);
    Function* func = function_create(funcName, funcPtr, params, NULL);
    func->isBuiltin = true;
    module_setAttribute(builtins, funcName, func);
}