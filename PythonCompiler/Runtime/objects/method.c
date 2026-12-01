#include <stdio.h>
#include <stdlib.h>
#include "method.h"
#include "runtime.h"

Method* method_create(Function* func, PyObject* self) {
    debugPrint("method_create(func: %p, self: %p)\n", func, self);
    Method* method = calloc(1, sizeof(Method));
    method->base.typeTag = METHOD;
    method->func = func;
    method->self = self;
    return method;
}

// This should move to "descriptor" handling when we handle classMethods and friends?
PyObject* bindAttribute(PyObject* attr, PyObject* self) {
    if (attr != NULL && attr->typeTag == FUNCTION) {
        return (PyObject*) method_create((Function*) attr, self);
    }
    return attr;
}