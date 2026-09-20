#ifndef FUNCTION_H
#define FUNCTION_H
#include "cell.h"
#include "object.h"
#include "list.h"
#include "dict.h"
#include "string.h"

typedef struct Signature {
    //TODO: Rename to defaultParams? No, these are actually args. They are values that are precomputed.
    PyList* defaultArgs;
    int posOnlyCount;
    PyList* standardParams;
    PyList* kwOnlyParams;
    PyDict* kwOnlyDefaults;
    char* vararg;
    char* kwarg;
} Signature;

typedef struct Function {
    PyObject base;
    PyString* name;
    void* ptr;
    Signature* signature;
    Cell** env;
    bool isBuiltin;
    PyDict* dict;
    //TODO: WHAT IS THIS? remove?
    PyDict* globals;
} Function;

Signature* sig_func_posOnly1;
Signature* sig_func_posOnly2;
Signature* sig_func_posOnly3;

Signature* sig_method_posOnly1;
Signature* sig_method_posOnly2;
Signature* sig_method_posOnly3;

Function* function_create(PyString* name, void* ptr, Signature* signature, Cell** env);
Signature* signature_create(PyList* defaultArgs, int posOnlyCount, PyList* standardParams, PyList* kwOnlyParams, PyDict* kwOnlyDefaults, char* vararg, char* kwarg);
PyObject* function_getAttribute(Function* func, PyString* attr);
PyObject* function_getAttributeOrNull(Function* func, PyString* attr);
void function_setAttribute(Function* func, PyObject* attr, PyObject* value);
void function_print(Function* func);

#endif //FUNCTION_H
