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
PyObject* super_getAttribute(Super* super, PyString* attr);
PyObject* super_getAttributeOrNull(Super* super, PyString* attr);

#endif //SUPER_H
