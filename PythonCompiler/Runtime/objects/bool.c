#include "bool.h"
#include <stdio.h>
#include "int.h"
#include "runtime.h"
#include "util.h"

PyType* boolType;

PyType* bool_createType() {
    PyType* type = type_create("bool", 1, intType);
    inheritFrom(type, intType);
    type->_new = bool_new;
    type->init = bool_init;
    type->str = bool_str;
    return type;
}

PyObject* bool_new(PyType* type) {
    return falseObject;
}

PyBool* bool_from(bool value) {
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

PyString* bool_str(PyObject* obj) {
    PyBool* boolObj = (PyBool*) obj;
    return str_create(boolObj->value ? "True" : "False");
}