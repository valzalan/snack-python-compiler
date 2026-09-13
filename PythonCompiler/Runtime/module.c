#include "module.h"
#include <stdio.h>
#include <stdlib.h>

#include "extern.h"
#include "runtime.h"

Module* module_create(char* name, char* path) {
    debugPrint("module_create(name: %s, path: %s)\n", name, path);
    Module* module = malloc(sizeof(Module));
    module->base.type = MODULE;
    module->name = name;
    module->path = path;
    module->attrs = dict_create(0);
    debugPrint("module: %p\n", module);
    return module;
}

PyObject* module_getAttribute(Module* module, PyString* attr) {
    debugPrint("class_getAttribute(module: %p, attr: %p)\n", module, attr);
    PyObject* result = dict_getItem(module->attrs, attr, false);
    if (result != NULL) return result;
    printf("AttributeError: module ");
    printf("'%s'", module->name);
    printf(" has no attribute ");
    str_print(attr, true);
    printf("\n");
    panic();
}

void module_setAttribute(Module* module, PyObject* attr, PyObject* value) {
    debugPrint("module_setAttribute(module: %p, attr: %p, value: %p)\n", module, attr, value);
    dict_setItem(module->attrs, attr, value);
}

void module_print(Module* module) {
    //eg.: <module 'mymodule' from '/Users/valzalan/Projects/python-compiler/PythonCompiler/Input/mymodule.py'>
    printf("<module '%s' from '%s'>", module->name, module->path);
}
