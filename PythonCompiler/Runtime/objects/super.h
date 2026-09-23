#ifndef SUPER_H
#define SUPER_H
#include "class.h"
#include "instance.h"
#include "object.h"

typedef struct Super {
    PyObject  base;
    Class*    startClass;
    Instance* self;
} Super;

//TODO: Rename these to _new?
Super* super_create(Class* startClass, Instance* self);
PyObject* super_getAttribute(Super* super, PyObject* attr);
PyObject* super_getAttributeOrNull(Super* super, PyObject* attr);

#endif //SUPER_H
