#ifndef CLASS_H
#define CLASS_H
#include "dict.h"

typedef struct Class {
    PyObject base;
    char* name;
    PyDict* attrs;
} Class;

typedef struct Instance {
    PyObject base;
    Class* class;
    PyDict* attrs;
} Instance;

Class* class_create(PyObject* name);
Instance* instance_create(Class* class);
//TODO: Maybe attr here can be a char*?
void instance_setAttribute(Instance* self, PyObject* attr, PyObject* value);
PyObject* instance_getAttribute(Instance* self, PyObject* attr);

#endif //CLASS_H
