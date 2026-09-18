#ifndef MODULE_H
#define MODULE_H
#include "dict.h"
#include "object.h"
#include "strings.h"

typedef struct Module {
    PyObject base;
    PyString* name;
    PyString* filePath;
    PyDict* dict;
} Module;

Module* module_create(PyString* name, PyString* path);
PyObject* module_getAttribute(Module* module, PyString* attr);
PyObject* module_getAttributeOrNull(Module* module, PyString* attr);
void module_setAttribute(Module* module, PyObject* attr, PyObject* value);
void module_print(Module* module);

#endif //MODULE_H
