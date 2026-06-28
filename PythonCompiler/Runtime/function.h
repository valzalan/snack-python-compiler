#ifndef FUNCTION_H
#define FUNCTION_H
#include "cell.h"
#include "object.h"

typedef struct Function {
    PyObject base;
    void* ptr;
    bool isNative;
    Cell** env;
} Function;

Function* function_create(void* ptr, int cellCount, ...);
Function* function_create_native(void* ptr);

#endif //FUNCTION_H
