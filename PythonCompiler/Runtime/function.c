#include <stdlib.h>
#include <stdio.h>
#include "runtime.h"
#include "function.h"

//NOTE: User defined function. Only difference is the captured environment.
Function* function_create(void* ptr, Cell** env, PyList* defaultArgs, PyList* parameters, char* vararg, char* kwarg) {
    debugPrint("function_create(ptr: %p, env: %p, defaultArgs: %p, parameters: %p)\n", ptr, env, defaultArgs, parameters);

    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->env = env;
    function->defaultArgs = defaultArgs;
    function->fixedParameters = parameters;
    function->vararg = vararg;
    function->kwarg = kwarg;

    debugPrint("function: %p\n", function);
    return function;
}

//TODO: Add vararg, kwarg maybe?
Function* function_create_native(void* ptr, PyList* defaultArgs, PyList* parameters) {
    Function* function = calloc(1, sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->defaultArgs = defaultArgs;
    function->fixedParameters = parameters;
    return function;
}