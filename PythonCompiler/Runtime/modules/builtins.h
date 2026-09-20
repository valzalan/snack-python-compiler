#ifndef BUILTINS_H
#define BUILTINS_H
#include "objects/module.h"
#include "objects/tuple.h"

Module* builtins_initModule();
PyObject* builtins_abs(PyObject* number);
PyObject* builtins_all(Iterable* iterable);
PyObject* builtins_any(Iterable* iterable);
PyDict* builtins_dict(PyDict* kwargs);
PyObject* builtins_hash(PyObject* obj);
PyObject* builtins_id(PyObject* obj);
PyString* builtins_input(PyObject* prompt);
PyObject* builtins_int(PyObject* obj);
Iterator* builtins_iter(PyObject* obj);
PyObject* builtins_len(PyObject* obj);
PyList* builtins_list(Iterable* iterable);
PyObject* builtins_next(Iterator* iter, PyObject* defaultValue);
PyObject* builtins_ord(PyObject* character);
void builtins_print(PyTuple* objects);

#endif //BUILTINS_H
