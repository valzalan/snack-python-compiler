#ifndef FUNCTION_H
#define FUNCTION_H
#include "cell.h"
#include "object.h"
#include "list.h"

typedef struct Function {
    PyObject base;
    void* ptr;
    Cell** env;
    PyList* defaultArgs;
    PyList* fixedParameters;
    char* vararg;
    char* kwarg;
} Function;

Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, PyList* parameters, char* vararg, char* kwarg);
Function* function_create_native(void* ptr, PyList* defaultArgs, PyList* parameters);

#endif //FUNCTION_H
