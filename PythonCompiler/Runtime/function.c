#include <stdlib.h>
#include <stdio.h>
#include <stdarg.h>
#include "runtime.h"
#include "function.h"

Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, int argCount) {
    debugPrint("function_create(ptr: %p, env: %p, defaultArgs: %p, argCount: %d)\n", ptr, env, defaultArgs, argCount);

    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->env = env;
    function->defaultArgs = defaultArgs;
    function->argCount = argCount;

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