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
    PyList* posOnlyParams;
    PyList* standardParams;
    // //NOTE: pos only & standard param names
    // //TODO: Can it be char** ?
    // PyList* paramNames;
    // int posOnlyParamCount;
    char* vararg;
    char* kwarg;
} Function;

//TODO: Add func signature struct maybe?

Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, PyList* posOnlyParams, PyList* standardParams, char* vararg, char* kwarg);
Function* function_create_native(void* ptr, PyList* defaultArgs, PyList* posOnlyParams, PyList* standardParams);

#endif //FUNCTION_H
