#include "bool.h"
#include <stdio.h>
#include "int.h"
#include "runtime.h"
#include "util.h"

PyType* boolType;

PyType* bool_createType() {
    PyType* result = type_create("bool", 1, intType);
    result->tp_new = bool_new;
    result->tp_init = bool_init;
    result->nb_add = int_add;
    return result;
}

PyObject* bool_new() {
    return falseObject;
}

PyBool* bool_newFrom(bool value) {
    return value ? trueObject : falseObject;
}

// class bool(object=False, /)
PyObject* bool_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("bool_init(obj: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    checkArgCount(args, 0, 1);
    checkKeywordArgs(kwargs, list_fromStrings(0));
    if (args->size == 0) return falseObject;
    return pyObject_convertToBoolObj(args->head[0]);
}

void bool_print(PyBool* obj) {
    printf("%s", obj->value ? "True" : "False");
}