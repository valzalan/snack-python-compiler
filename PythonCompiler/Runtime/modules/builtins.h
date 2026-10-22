#ifndef BUILTINS_H
#define BUILTINS_H
#include "objects/module.h"
#include "objects/range.h"
#include "objects/set.h"
#include "objects/tuple.h"

Module* builtins_initModule();
PyObject* builtins_abs(PyObject* number);
PyObject* builtins_all(Iterable* iterable);
PyObject* builtins_any(Iterable* iterable);
PyObject* builtins_hash(PyObject* obj);
PyObject* builtins_id(PyObject* obj);
PyString* builtins_input(PyObject* prompt);
Iterator* builtins_iter(PyObject* obj, PyObject* sentinel);
PyObject* builtins_len(PyObject* obj);
PyObject* builtins_next(Iterator* iter, PyObject* defaultValue);
PyObject* builtins_ord(PyObject* character);
PyObject* builtins_pow(PyObject* base, PyObject* exp, PyObject* mod);
void builtins_print(PyTuple* objects);
Range* builtins_range(PyTuple* args);
PySlice* builtins_slice(PyTuple* args);
PyObject* builtins_sum(Iterable* iterable, PyObject* start);
PyTuple* builtins_tuple(Iterable* iterable);
PyType* builtins_type(PyObject* obj);

#endif //BUILTINS_H
