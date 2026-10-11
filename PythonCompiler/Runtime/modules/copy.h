#ifndef COPY_H
#define COPY_H
#include "objects/module.h"

Module* copy_initModule();
PyObject* copy_copy(PyObject* obj);

#endif //COPY_H
