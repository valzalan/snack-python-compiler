#include "bool.h"
#include <stdio.h>
#include "int.h"
#include "runtime.h"
#include "util.h"

PyType* boolType;

PyType* bool_createType() {
    PyType* type = type_create("bool", 1, intType);
    type->_new = bool_new;
    type->_init = bool_init;
    type->_add = int_add;
    type->_sub = int_sub;
    type->_mult = int_mult;
    type->_div = int_div;
    type->_floorDiv = int_floorDiv;
    return type;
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