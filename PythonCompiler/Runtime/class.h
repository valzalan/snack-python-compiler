#ifndef CLASS_H
#define CLASS_H
#include "dict.h"

//TODO: Rename to Type maybe? No thats a different thing
typedef struct Class {
    PyObject base;
    char* name;
    PyDict* attrs;
    //TODO: Multiple inheritance
    struct Class* parent;
    //TODO: We could do things like these so no attr lookup?
    // void* initMethodPtr;
} Class;

Class* class_create(char* name, Class* parent);
void class_setAttribute(Class* cls, PyObject* attr, PyObject* value);
PyObject* class_getAttribute(Class* cls, PyObject* attr);
PyObject* class_getAttributeOrNull(Class* cls, PyObject* attr);
void class_print(Class* cls);

#endif //CLASS_H
