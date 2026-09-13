#ifndef MODULE_H
#define MODULE_H
#include "dict.h"
#include "object.h"

typedef struct Module {
    PyObject base;
    //TODO: PyString?
    char* name;
    char* path;
    //TODO: Rename to namespace? How is this called in cpython?
    PyDict* globals;
} Module;

Module* module_create(char* name, char* path);
void module_print(Module* module);

#endif //MODULE_H
