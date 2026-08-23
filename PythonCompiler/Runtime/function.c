#include <stdlib.h>
#include <stdio.h>
#include "runtime.h"
#include "function.h"

//NOTE: User defined function. Only difference is the captured environment.
Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, PyList* posOnlyParams, PyList* standardParams, char* vararg, char* kwarg) {
    debugPrint("function_create(ptr: %p, env: %p, defaultArgs: %p, posOnlyParams: %p, standardParams: %p, vararg: %s, kwarg: %s)\n", ptr, env, defaultArgs, posOnlyParams, standardParams, vararg, kwarg);
    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->env = env;
    function->defaultArgs = defaultArgs;
    function->posOnlyParams = posOnlyParams;
    function->standardParams = standardParams;
    function->vararg = vararg;
    function->kwarg = kwarg;
    debugPrint("function: %p\n", function);
    return function;
}

//TODO: Add vararg, kwarg maybe?
Function* function_create_native(void* ptr, PyList* defaultArgs, PyList* posOnlyParams, PyList* standardParams) {
    debugPrint("function_create_native(ptr: %p, defaultArgs: %p, posOnlyParams: %p, standardParams: %p)\n", ptr, defaultArgs, posOnlyParams, standardParams);
    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->defaultArgs = defaultArgs;
    function->posOnlyParams = posOnlyParams;
    function->standardParams = standardParams;
    debugPrint("function: %p\n", function);
    return function;
}