#include <stdlib.h>
#include <stdio.h>
#include <stdarg.h>
#include "runtime.h"
#include "function.h"

Function* function_create(void* ptr, int cellCount, ...) {
    debugPrint("function_create(ptr: %p, cellCount: %d)\n", ptr, cellCount);

    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    //TODO: Might as well? free to add? What uses are there?
    // function->cellCount = cellCount;

    if (cellCount > 0) {
        function->env = malloc(sizeof(Cell*) * cellCount);
        va_list args;
        va_start(args, cellCount);
        for (int i = 0; i < cellCount; i++) {
            function->env[i] = va_arg(args, Cell*);
        }
        va_end(args);
    }

    debugPrint("function: %p\n", function);
    return function;
}

Function* function_create_native(void* ptr) {
    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->isNative = true;
    return function;
}