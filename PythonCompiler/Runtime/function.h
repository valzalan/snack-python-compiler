#ifndef FUNCTION_H
#define FUNCTION_H
#include "object.h"
#include "cell.h"

typedef struct Function {
    PyObject base;
    void* ptr;
    bool isNative;
    PyObject** env;
    // Cell** env;
    //TODO: Remove
    void* staticLink;
} Function;

// Function* function_create(void* ptr, void* staticLink, bool isNative);
Function* function_create(void* ptr, int cellCount, ...);
Function* function_create_native(void* ptr);

#endif //FUNCTION_H
