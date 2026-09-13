#include <stdlib.h>
#include <stdio.h>
#include "runtime.h"
#include "function.h"

Function* function_create(char* name, void* ptr, Signature* signature, Cell** env) {
    debugPrint("function_create(name: %s, ptr: %p, signature: %p, env: %p)\n", name, ptr, signature, env);
    Function* func = malloc(sizeof(Function));
    func->base.type = FUNCTION;
    func->name = name;
    func->ptr = ptr;
    func->signature = signature;
    func->env = env;
    debugPrint("function: %p\n", func);
    return func;
}

Signature* signature_create(PyList* defaultArgs, PyList* posOnlyParams, PyList* standardParams, char* vararg, char* kwarg) {
    debugPrint("params_create(defaultArgs: %p, posOnlyParams: %p, standardParams: %p, vararg: %s, kwarg: %s)\n", defaultArgs, posOnlyParams, standardParams, vararg, kwarg);
    Signature* signature = malloc(sizeof(Signature));
    signature->defaultArgs = defaultArgs;
    signature->posOnlyParams = posOnlyParams;
    signature->standardParams = standardParams;
    signature->vararg = vararg;
    signature->kwarg = kwarg;
    return signature;
}

void function_print(Function* func) {
    //eg.: <function myfunc at 0x1050dfd30>
    printf("<function '%s' from '%p'>", func->name, func->ptr);
}