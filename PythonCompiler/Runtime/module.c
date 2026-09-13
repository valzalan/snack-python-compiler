#include "module.h"
#include <stdio.h>
#include <stdlib.h>

#include "extern.h"
#include "runtime.h"

Module* module_create(PyString* name, PyString* filePath) {
    debugPrint("module_create(name: %s, path: %s)\n", name->data, filePath->data);
    Module* module = malloc(sizeof(Module));
    module->base.type = MODULE;
    module->name = name;
    module->filePath = filePath;
    module->dict = dict_create(0);
    dict_setItem(module->dict, str_create("__name__"), name);
    dict_setItem(module->dict, str_create("__file__"), filePath);

    debugPrint("module: %p\n", module);
    return module;
}

PyObject* module_getAttribute(Module* module, PyString* attr) {
    debugPrint("class_getAttribute(module: %p, attr: %p)\n", module, attr);
    //TODO: Special attribute handling is done through descriptors, not key comparisons
    if (pyObject_eq(attr, str_create("__dict__"))) {
        return module->dict;
    }

    PyObject* result = dict_getItem(module->dict, attr, false);
    if (result == NULL) {
        printf("AttributeError: module ");
        printf("'%s'", module->name);
        printf(" has no attribute ");
        str_print(attr, true);
        printf("\n");
        panic();
    }

    return result;
}

void module_setAttribute(Module* module, PyObject* attr, PyObject* value) {
    debugPrint("module_setAttribute(module: %p, attr: %p, value: %p)\n", module, attr, value);
    dict_setItem(module->dict, attr, value);
}

void module_print(Module* module) {
    //eg.: <module 'mymodule' from '/Users/valzalan/Projects/python-compiler/PythonCompiler/Input/mymodule.py'>
    printf("<module '%s' from '%s'>", module->name->data, module->filePath->data);
}
