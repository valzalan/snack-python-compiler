#ifndef RUNTIME_H
#define RUNTIME_H

#include <stdbool.h>
#include "objects/dict.h"
#include "objects/instance.h"
#include "objects/module.h"
#include "objects/object.h"
#include "objects/set.h"
#include "objects/tuple.h"

#ifndef DEBUG
#define DEBUG false
#endif

#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

extern PyObject* noneObject;
extern PyObject* trueObject;
extern PyObject* falseObject;

void startRuntime();
void stopRuntime();

void setGlobal(char* name, PyObject* obj);
PyObject* getGlobal(char* name);
PyDict* getGlobals();
void setCurrentModule(Module* module);

//TODO: Might remove
void storePyObject(int id, PyObject* obj);
PyObject* setPyObject_int(int id, int value);
PyObject* setPyObject_float(int id, double value);
PyObject* setPyObject_bool(int id, bool value);
PyObject* setPyObject_string(int id, char* value);

uint64_t unbox(PyObject* obj);

PyObject* getItem(PyObject* container, PyObject* subscript);
void setItem(PyObject* container, PyObject* subscript, PyObject* value);
void setAttribute(PyObject* target, PyObject* attr, PyObject* value);
PyObject* getAttribute(PyObject* target, PyObject* attr, PyObject* defaultValue);
PyObject* hasAttribute(PyObject* target, PyObject* attr);
PyObject* getSlice(PyObject* container, PySlice* slice);
PyObject* callPyObject(PyObject* callable, int argc, PyObject** argv, PyDict* kwargs);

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
PyObject* py_bool(PyObject* obj);
PyObject* sum(Iterable* iterable);
PyString* input(PyObject* prompt);
PyObject* id(PyObject* obj);
PyObject* hash(PyObject* obj);
PyObject* py_int(PyObject* obj);
PyObject* next(Iterator* iter, PyObject* defaultValue);
PyObject* ord(PyObject* character);
PyObject* py_pow(PyObject* base, PyObject* exp, PyObject* mod);
PyTuple* tuple(Iterable* iterable);
PySet* set(Iterable* iterable);
PyDict* dict(Iterable* iterable);
Class* super(Class* cls, Instance* self);

#endif //RUNTIME_H
