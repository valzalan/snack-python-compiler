#ifndef RUNTIME_H
#define RUNTIME_H

#include <stdbool.h>
#include "dict.h"
#include "list.h"
#include "object.h"
#include "set.h"
#include "tuple.h"

#define DEBUG false
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

void startRuntime();
void stopRuntime();

void storePyObject(int id, PyObject* obj);
PyObject* setPyObject_int(int id, int value);
PyObject* setPyObject_float(int id, double value);
PyObject* setPyObject_bool(int id, bool value);
PyObject* setPyObject_string(int id, char* value);
uint64_t unbox(PyObject* obj);

PyObject* getItem(PyObject* container, PyObject* subscript);
void setItem(PyObject* container, PyObject* subscript, PyObject* value);
void setAttribute(PyObject* target, PyObject* attribute, PyObject* value);
PyObject* getAttribute(PyObject* target, PyObject* attribute);

void printPyObject(PyObject* obj, bool quoteStrings);
void print(int argc, ...);

//TODO: Rename all builtins with "py_" prefix?
// Better yet, "builtin_" prefix?
PyObject* len(PyObject* obj);
PyList* list(Iterable* iterable);
//TODO: This should return an iterator of a list?
PyList* zip(int argc, ...);
PyObject* py_abs(PyObject* obj);
PyObject* all(Iterable* iterable);
PyObject* any(Iterable* iterable);
// PyObject* py_bool(PyObject* obj);
PyObject* sum(Iterable* iterable);
PyTuple* tuple(Iterable* iterable);
PySet* set(Iterable* iterable);
PyDict* dict(Iterable* iterable);

#endif //RUNTIME_H
