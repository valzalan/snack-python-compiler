#include <stdlib.h>
#include <stdio.h>
#include "runtime.h"
#include "function.h"
#include "extern.h"
#include "util.h"

//TODO: Maybe the func and method distinction here is more confusing then helpful? idk?
Signature* sig_func_posOnly1;
Signature* sig_func_posOnly2;
Signature* sig_func_posOnly3;

Signature* sig_method_posOnly0;
Signature* sig_method_posOnly1;
Signature* sig_method_posOnly2;
Signature* sig_method_posOnly3;

PyType* funcType;

PyType* function_createType() {
    PyType* type = type_create("function", 1, objType);
    inheritFrom(type, objType);
    type->str = function_str;;
    return type;
}

Function* function_create(PyString* name, void* ptr, Signature* signature, Cell** env) {
    debugPrint("function_create(name: %s, ptr: %p, signature: %p, env: %p)\n", name->data, ptr, signature, env);
    Function* func = calloc(1, sizeof(Function));
    func->base.typeTag = FUNCTION;
    func->base.type = funcType;
    func->name = name;
    func->ptr = ptr;
    func->signature = signature;
    func->env = env;
    func->dict = dict_create(0);
    debugPrint("function: %p\n", func);
    return func;
}

Signature* signature_create(PyList* defaultArgs, int posOnlyCount, PyList* standardParams, PyList* kwOnlyParams, PyDict* kwOnlyDefaults, char* vararg, char* kwarg) {
    Signature* signature = malloc(sizeof(Signature));

    signature->defaultArgs = defaultArgs == 0 ? list_create(0) : defaultArgs;
    signature->posOnlyCount = posOnlyCount;
    signature->standardParams = standardParams == 0 ? list_create(0) : standardParams;
    signature->kwOnlyParams = kwOnlyParams == 0 ? list_create(0) : kwOnlyParams;
    signature->kwOnlyDefaults = kwOnlyDefaults;
    signature->vararg = vararg;
    signature->kwarg = kwarg;

    return signature;
}

PyObject* function_getAttribute(Function* func, PyObject* attr) {
    debugPrint("function_getAttribute(func: %p, attr: %p)\n", func, attr);
    PyObject* result = function_getAttributeOrNull(func, attr);

    if (result == NULL) {
        printf("AttributeError: 'function' object has no attribute ");
        str_print((PyString*) attr, true);
        printf("\n");
        panic();
    }

    return result;
}

PyObject* function_getAttributeOrNull(Function* func, PyObject* attr) {
    debugPrint("function_getAttributeOrNull(func: %p, attr: %p)\n", func, attr);
    return dict_getItem(func->dict, attr, false);
}

void function_setAttribute(Function* func, PyObject* attr, PyObject* value) {
    debugPrint("function_setAttribute(func: %p, attr: %p, value: %p)\n", func, attr, value);
    dict_setItem(func->dict, attr, value);
}

void function_print(Function* func) {
    printf(function_str(func)->data);
}

PyString* function_str(PyObject* obj) {
    //eg.: <function myfunc at 0x1050dfd30>
    //if its from a different module: <function myfunc at 0x1050dfd30>
    Function* func = (Function*) obj;
    if (func->isBuiltin) {
        return str_create(format_str("<built-in function %s>", func->name->data));
    }
    return str_create(format_str("<function %s at %p>", func->name->data, func->ptr));
}