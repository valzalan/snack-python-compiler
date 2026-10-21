#include "pyInt.h"
#include <stdio.h>
#include <stdlib.h>
#include "runtime.h"
#include "type.h"

PyType* int_createType() {
    PyType* result = type_create("int", 1, objType);
    result->tp_new = int_new;
    result->tp_init = int_init;
    return result;
}

PyObject* int_new() {
    debugPrint("int_new()\n");
    PyInt* result = calloc(1, sizeof(PyInt));
    result->base.typeTag = INT;
    result->base.type = intType;
    debugPrint("result: %p\n", result);
    return result;
}

PyInt* int_newFrom(int64_t value) {
    debugPrint("int_newFrom(value: %ld)\n", value);
    PyInt* result = calloc(1, sizeof(PyInt));
    result->base.typeTag = INT;
    result->base.type = intType;
    result->value = value;
    debugPrint("result: %p\n", result);
    return result;
}

// class int(number=0, /)
// class int(string, /, base=10)
void int_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("int_init(int: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    //TODO:???
    PyInt* result = (PyInt*) obj;
    if (args->head[0]->type == intType) result->value = ((PyInt*)args->head[0])->value;
}

void int_print(PyInt* obj) {
    printf("%lld", obj->value);
}