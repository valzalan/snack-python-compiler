#include "module.h"
#include <stdio.h>
#include <stdlib.h>

#include "extern.h"
#include "runtime.h"

Module* module_create(PyString* name, PyString* filePath) {
    debugPrint("module_create(name: %s, path: %s)\n", name->data, filePath != NULL ? filePath->data : "(null)");
    Module* module = calloc(1, sizeof(Module));
    module->base.typeTag = MODULE;
    module->name = name;
    module->filePath = filePath;
    module->dict = dict_create(0);
    dict_setItem(module->dict, (PyObject*) str_create("__name__"), (PyObject*) name);
    dict_setItem(module->dict, (PyObject*) str_create("__file__"), (PyObject*) filePath);

    debugPrint("module: %p\n", module);
    return module;
}

PyObject* module_getAttribute(Module* module, PyObject* attr) {
    debugPrint("module_getAttribute(module: %p, attr: %p)\n", module, attr);
    PyObject* result = module_getAttributeOrNull(module, attr);
    if (result != NULL) return result;
    printf("AttributeError: module ");
    printf("'%s'", module->name->data);
    printf(" has no attribute ");
    str_print((PyString*) attr, true);
    printf("\n");
    panic();
}

PyObject* module_getAttributeOrNull(Module* module, PyObject* attr) {
    debugPrint("module_getAttributeOrNull(module: %p, attr: %p)\n", module, attr);
    //TODO: Special attribute handling is done through descriptors, not key comparisons
    if (pyObject_eq(attr, (PyObject*) str_create("__dict__"))) {
        return (PyObject*) module->dict;
    }
    return dict_getItem(module->dict, attr, false);
}

void module_setAttribute(Module* module, PyObject* attr, PyObject* value) {
    debugPrint("module_setAttribute(module: %p, attr: %p, value: %p)\n", module, attr, value);
    dict_setItem(module->dict, attr, value);
}

void module_print(Module* module) {
    //TODO: Is this really true? check later
    if (module->filePath == NULL) {
        printf("<module '%s' (built-in)>", module->name->data);
    } else {
        //eg.: <module 'mymodule' from '/Users/valzalan/Projects/python-compiler/PythonCompiler/Input/mymodule.py'>
        printf("<module '%s' from '%s'>", module->name->data, module->filePath->data);
    }
}
