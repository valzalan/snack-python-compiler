#ifndef BUILTINS_H
#define BUILTINS_H
#include "objects/module.h"
#include "objects/tuple.h"

Module* builtins_initModule();
void builtins_print(PyTuple* objects);
PyObject* builtins_len(PyObject* obj);
PyObject* builtins_abs(PyObject* number);

#endif //BUILTINS_H
