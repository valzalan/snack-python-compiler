#ifndef CLASS_H
#define CLASS_H
#include "dict.h"
#include "strings.h"
#include "tuple.h"

//TODO: Rename to Type maybe? No thats a different thing
typedef struct Class {
    PyObject base;
    char* name;
    PyDict* attrs;
    PyTuple* bases;
    PyTuple* mro;
    //TODO: We could do things like these so no attr lookup?
    // void* initMethodPtr;
} Class;

Class* class_create(char* name, int baseCount, ...);
void class_setAttribute(Class* cls, PyObject* attr, PyObject* value);
PyObject* class_getAttribute(Class* cls, PyString* attr);
PyObject* class_getAttributeOrNull(Class* cls, PyObject* attr);
void class_print(Class* cls);
PyTuple* class_computeMro(Class* class);

#endif //CLASS_H
