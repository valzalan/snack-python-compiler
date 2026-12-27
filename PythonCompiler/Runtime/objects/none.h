#ifndef NONE_H
#define NONE_H
#include "type.h"

extern PyType* noneType;

void none_initType();
PyString* none_repr(PyObject* obj);

#endif //NONE_H