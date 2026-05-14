#ifndef CLASS_H
#define CLASS_H
#include "dict.h"

// typedef struct {
//     char* name;
//     void* methodPtr;
// } MethodEntry;

typedef struct Class {
    PyObject base;
    char* name;
    PyDict* attrs;
    // MethodEntry* methods;
    // int methodCount;
} Class;

Class* class_create(PyObject* name);
void class_setAttribute(Class* cls, PyObject* attr, PyObject* value);
PyObject* class_getAttribute(Class* cls, PyObject* attr);
// void class_addMethod(Class* cls, char* name, void* func);

#endif //CLASS_H
