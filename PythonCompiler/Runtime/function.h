#ifndef FUNCTION_H
#define FUNCTION_H
#include "object.h"

typedef struct Function {
    PyObject base;
    void* ptr;
    void* staticLink;
} Function;

Function* function_create(void* ptr, void* staticLink);

#endif //FUNCTION_H
