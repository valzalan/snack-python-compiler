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
    PyList* fixedParameters;
    char* vararg;
} Function;

Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, PyList* parameters, char* vararg);
Function* function_create_native(void* ptr);

#endif //FUNCTION_H
