#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#include <stdarg.h>
#include "util.h"
#include "extern.h"
#include "runtime.h"
#include "objects/function.h"
#include "objects/int.h"

int64_t max(int64_t a, int64_t b) {
    return a > b ? a : b;
}

int64_t min(int64_t a, int64_t b) {
    return a < b ? a : b;
}

int64_t ipow(int64_t base, int64_t exp) {
    int64_t result = 1;
    while (exp > 0) {
        if (exp & 1 && __builtin_mul_overflow(result, base, &result)) {
            error("OverflowError: int pow result too large");
        }
        exp >>= 1;
        if (exp > 0 && __builtin_mul_overflow(base, base, &base)) {
            error("OverflowError: int pow result too large");
        }
    }
    return result;
}

int convertToIndex(PyObject* obj, int size, bool clamp) {
    debugPrint("convertToIndex(obj: %p, size: %d, clamp: %d)\n", obj, size, clamp);
    if (obj->typeTag != INT) {
        error("RUNTIME ERROR: Index must be an integer!");
    }

    PyInt* intObj = (PyInt*) obj;

    int index = intObj->value;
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

void registerMethod(PyType* cls, char* name, void* func) {
    registerMethodWithParams(cls, name, func, sig_func_posOnly1);
}

void registerMethodWithParams(PyType* cls, char* name, void* func, Signature* sig) {
    PyString* methodName = str_create(name);
    PyObject* method = (PyObject*) function_create(methodName, func, sig, NULL);
    type_setAttribute(cls, (PyObject*) methodName, method);
}

void registerBuiltinFuncWithParams(Module* builtins, char* name, void* funcPtr, Signature* sig) {
    PyString* funcName = str_create(name);
    Function* func = function_create(funcName, funcPtr, sig, NULL);
    func->isBuiltin = true;
    module_setAttribute(builtins, (PyObject*) funcName, (PyObject*) func);
}

void registerBuiltinFunc(Module* builtins, char* name, void* funcPtr) {
    Signature* sig = signature_create(0,0,0,0,0,0,0);
    registerBuiltinFuncWithParams(builtins, name, funcPtr, sig);
}

void checkArgCount(PyList* args, int min, int max) {
    int argc = args->size;
    if (argc < min) error_fmt("TypeError: expected at least %d argument, got %d\n", min, argc);
    if (argc > max) error_fmt("TypeError: expected at most %d arguments, got %d", max, argc);
}

void checkKeywordArgs(PyDict* kwargs, PyList* names) {
    for (int i = 0; i < kwargs->size; i++) {
        if (!list_contains(names, kwargs->keys[i])) {
            error("got an unexpected keyword argument");
        }
    }
}

void checkArgType(PyObject* arg, PyType* type) {
    if (!tuple_contains(arg->type->mro, type)) {
        error_fmt("TypeError: argument must be a(n) %s", type->name);
    }
}

void inheritFrom(PyType* type, PyType* parent) {
    type->call = parent->call;
    type->_new = parent->_new;
    type->init = parent->init;
    type->getattr = parent->getattr;
    type->setattr = parent->setattr;
    type->add = parent->add;
    type->sub = parent->sub;
    type->mult = parent->mult;
    type->div = parent->div;
    type->floorDiv = parent->floorDiv;
    type->mod = parent->mod;
    type->pow = parent->pow;
    type->bitAnd = parent->bitAnd;
    type->bitOr = parent->bitOr;
    type->bitXor = parent->bitXor;
    type->lshift = parent->lshift;
    type->rshift = parent->rshift;
    type->neg = parent->neg;
    type->invert = parent->invert;
}

char* format_str(const char* fmt, ...) {
    va_list ap, ap2;

    va_start(ap, fmt);
    va_copy(ap2, ap);

    int len = vsnprintf(NULL, 0, fmt, ap);
    va_end(ap);

    if (len < 0) {
        va_end(ap2);
        return NULL;
    }

    char *buf = malloc((size_t) len + 1);
    if (!buf) {
        va_end(ap2);
        return NULL;
    }

    vsnprintf(buf, (size_t) len + 1, fmt, ap2);
    va_end(ap2);
    return buf;
}

typedef struct {
    char* data;
    int len;
    int cap;
} StrBuf;

void strbuf_append(char** buf, int* len, int* cap, char* s) {
    int n = strlen(s);
    if (*len + n + 1 > *cap) {
        while (*len + n + 1 > *cap) *cap *= 2;
        *buf = realloc(*buf, *cap);
    }
    memcpy(*buf + *len, s, n);
    *len += n;
    (*buf)[*len] = '\0';
}