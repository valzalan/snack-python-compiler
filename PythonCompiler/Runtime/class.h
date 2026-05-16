#ifndef CLASS_H
#define CLASS_H
#include "dict.h"

//TODO: Rename to Type maybe?
typedef struct Class {
    PyObject base;
    char* name;
    PyDict* attrs;
} Class;

Class* class_create(char* name);
void class_setAttribute(Class* cls, PyObject* attr, PyObject* value);
PyObject* class_getAttribute(Class* cls, PyObject* attr);

#endif //CLASS_H
