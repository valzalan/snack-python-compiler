#include <stdlib.h>
#include <stdio.h>
#include "function.h"

#include <stdarg.h>

#include "runtime.h"

// Function* function_create(void* ptr, void* staticLink, bool isNative) {
//     debugPrint("function_create(ptr: %p, staticLink: %p, isNative: %d)\n", ptr, staticLink, isNative);
//     Function* function = malloc(sizeof(Function));
//     function->base.type = FUNCTION;
//     function->ptr = ptr;
//     function->staticLink = staticLink;
//     function->isNative = isNative;
//     debugPrint("function: %p\n", function);
//     return function;
// }

Function* function_create(void* ptr) {
    // debugPrint("function_create(ptr: %p, cellCount: %d)\n", ptr, cellCount);

    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    //This is redundant with calloc?
    function->isNative = false;
    //TODO: Might as well? free to add? What uses are there?
    // function->cellCount = cellCount;

    // if (cellCount > 0) {
    //     function->env = malloc(sizeof(PyObject*) * cellCount);
    //     va_list args;
    //     va_start(args, cellCount);
    //     for (int i = 0; i < cellCount; i++) {
    //         function->env[i] = va_arg(args, PyObject*);
    //     }
    //     va_end(args);
    // }

    debugPrint("function: %p\n", function);
    return function;
}

// Function* function_create(void* ptr, int cellCount, ...) {
//     debugPrint("function_create(ptr: %p, cellCount: %d)\n", ptr, cellCount);
//
//     Function* function = calloc(1, sizeof(Function));
//     function->base.type = FUNCTION;
//     function->ptr = ptr;
//     //This is redundant with calloc?
//     function->isNative = false;
//     //TODO: Might as well? free to add? What uses are there?
//     // function->cellCount = cellCount;
//
//     if (cellCount > 0) {
//         function->env = malloc(sizeof(PyObject*) * cellCount);
//         va_list args;
//         va_start(args, cellCount);
//         for (int i = 0; i < cellCount; i++) {
//             function->env[i] = va_arg(args, PyObject*);
//         }
//         va_end(args);
//     }
//
//     debugPrint("function: %p\n", function);
//     return function;
// }

Function* function_create_native(void* ptr) {
    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->isNative = true;
    return function;
}