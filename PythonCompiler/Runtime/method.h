#ifndef METHOD_H
#define METHOD_H
#include "function.h"
#include "object.h"

typedef struct Method {
    PyObject  base;
    Function* func;
    // This can be Class or Instance or even something else?
    PyObject* self;
} Method;

Method* method_create(Function* func, PyObject* self);
PyObject* bindAttribute(PyObject* attr, PyObject* self);

#endif //METHOD_H
