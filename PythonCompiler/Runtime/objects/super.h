#ifndef SUPER_H
#define SUPER_H
#include "object.h"
#include "tuple.h"

extern PyType* superType;

typedef struct Super {
    PyObject base;
    PyType* startType;
    PyObject* self;
} Super;

PyType* super_createType();
PyObject* super_new(PyType* type);
PyObject* super_init(PyObject* obj, PyList* args, PyDict* kwargs);
Super* super_create(PyType* startType, PyObject* self);
PyObject* super_getAttribute(Super* super, PyObject* attr);
PyObject* super_getAttributeOrNull(PyObject* obj, PyObject* attr);

#endif //SUPER_H
