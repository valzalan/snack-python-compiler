#ifndef FUNCTION_H
#define FUNCTION_H
#include "cell.h"
#include "object.h"
#include "list.h"

typedef struct Function {
    PyObject base;
    void* ptr;
    bool isNative;
    Cell** env;
    PyList* defaultArgs;
    int argCount;
} Function;

Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, int argCount);
Function* function_create_native(void* ptr);

#endif //FUNCTION_H
