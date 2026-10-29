#ifndef SUPER_H
#define SUPER_H
#include "object.h"

typedef struct Super {
    PyObject base;
    PyType* startType;
    PyObject* self;
} Super;

//TODO: Rename these to _new?
Super* super_create(PyType* startType, PyObject* self);
PyObject* super_getAttribute(Super* super, PyObject* attr);
PyObject* super_getAttributeOrNull(Super* super, PyObject* attr);

#endif //SUPER_H
