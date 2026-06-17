#ifndef FUNCTION_H
#define FUNCTION_H
#include "object.h"

typedef struct Function {
    PyObject base;
    void* ptr;
    void* staticLink;
    bool isNative;
} Function;

Function* function_create(void* ptr, void* staticLink, bool isNative);

#endif //FUNCTION_H
