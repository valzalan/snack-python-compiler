#include "bool.h"
#include <stdio.h>
#include "int.h"
#include "runtime.h"
#include "util.h"

PyType* boolType;

PyType* bool_createType() {
    PyType* type = type_create("bool", 1, intType);
    type->_new = bool_new;
    type->init = bool_init;
    type->add = int_add;
    type->sub = int_sub;
    type->mult = int_mult;
    type->div = int_div;
    type->floorDiv = int_floorDiv;
    type->mod = int_mod;
    type->pow = int_pow;
    type->bitAnd = int_bitAnd;
    type->bitOr = int_bitOr;
    type->bitXor = int_bitXor;
    type->lshift = int_lshift;
    type->rshift = int_rshift;
    type->neg = int_neg;
    type->invert = int_invert;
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