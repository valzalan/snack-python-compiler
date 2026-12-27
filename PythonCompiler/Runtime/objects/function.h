#ifndef FUNCTION_H
#define FUNCTION_H
#include "cell.h"
#include "object.h"
#include "list.h"
#include "dict.h"
#include "string.h"

extern PyType* funcType;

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

extern Signature* sig_func_posOnly1;
extern Signature* sig_func_posOnly2;
extern Signature* sig_func_posOnly3;

extern Signature* sig_method_posOnly0;
extern Signature* sig_method_posOnly1;
extern Signature* sig_method_posOnly2;
extern Signature* sig_method_posOnly3;

void function_initType();
Function* function_create(PyString* name, void* ptr, Signature* signature, Cell** env);
Signature* signature_create(PyList* defaultArgs, int posOnlyCount, PyList* standardParams, PyList* kwOnlyParams, PyDict* kwOnlyDefaults, char* vararg, char* kwarg);
PyObject* function_getAttribute(Function* func, PyObject* attr);
PyObject* function_getAttributeOrNull(Function* func, PyObject* attr);
void function_setAttribute(Function* func, PyObject* attr, PyObject* value);
void function_print(Function* func);
PyString* function_repr(PyObject* obj);

#endif //FUNCTION_H
