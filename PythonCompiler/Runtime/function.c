#include <stdlib.h>
#include <stdio.h>
#include <stdarg.h>
#include "runtime.h"
#include "function.h"

Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, PyList* parameters, char* vararg, char* kwarg) {
    debugPrint("function_create(ptr: %p, env: %p, defaultArgs: %p, parameters: %p)\n", ptr, env, defaultArgs, parameters);

    Function* function = malloc(sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->isNative = false;
    function->env = env;
    function->defaultArgs = defaultArgs;
    function->fixedParameters = parameters;
    function->vararg = vararg;
    function->kwarg = kwarg;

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