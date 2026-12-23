#ifndef NONE_H
#define NONE_H
#include "type.h"

extern PyType* noneType;

void none_initType();
PyString* none_str(PyObject* obj);

#endif //NONE_H