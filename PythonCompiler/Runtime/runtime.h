#ifndef RUNTIME_H
#define RUNTIME_H

#include "objects/bool.h"
#include "objects/function.h"
#include "objects/module.h"
#include "objects/object.h"

#ifndef DEBUG
#define DEBUG false
#endif

#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

extern PyType* typeType;
extern PyType* objType;
extern PyType* noneType;

extern PyObject* noneObject;
extern PyBool* trueObject;
extern PyBool* falseObject;

typedef Module* (*ModuleInitFunc)(void);

void startRuntime();
void stopRuntime();
void allocSingletons();
void allocTypes();
void initSingletons();
void initTypes();

void setGlobal(char* name, PyObject* obj);
PyObject* getGlobal(char* name);
PyDict* getGlobals();
void setCurrentModule(Module* module);
Module* loadModule(PyString* name, ModuleInitFunc init);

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
// PyObject* instantiate(PyType* cls, PyList* args, PyDict* kwargs);
PyObject* callBound(Function* func, PyObject* self, PyList* args, PyDict* kwargs);
PyObject* callPyObject(PyObject* callable, PyList* args, PyDict* kwargs);
PyObject* callFunction(Function* func, PyList* args, PyDict* kwargs);

void printPyObject(PyObject* obj, bool quoteStrings);

PyType* super(PyType* cls, PyObject* self);

__attribute__((format(printf, 1, 2), noreturn))
void error_fmt(const char* msg, ...);

__attribute__((noreturn))
void error(char* msg);

#endif //RUNTIME_H
