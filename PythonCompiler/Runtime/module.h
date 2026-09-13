#ifndef MODULE_H
#define MODULE_H
#include "dict.h"
#include "object.h"
#include "strings.h"

typedef struct Module {
    PyObject base;
    //TODO: PyString?
    char* name;
    char* path;
    //TODO: How is this called in cpython?
    PyDict* attrs;
} Module;

Module* module_create(char* name, char* path);
PyObject* module_getAttribute(Module* module, PyString* attr);
void module_setAttribute(Module* module, PyObject* attr, PyObject* value);
void module_print(Module* module);

#endif //MODULE_H
