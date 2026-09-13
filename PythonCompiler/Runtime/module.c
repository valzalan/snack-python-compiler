#include "module.h"
#include <stdio.h>
#include <stdlib.h>

#include "runtime.h"

Module* module_create(char* name, char* path) {
    debugPrint("module_create(name: %s, path: %s)\n", name, path);
    Module* module = malloc(sizeof(Module));
    module->base.type = MODULE;
    module->name = name;
    module->path = path;
    module->globals = dict_create(0);
    debugPrint("module: %p\n", module);
    return module;
}

void module_print(Module* module) {
    //eg.: <module 'mymodule' from '/Users/valzalan/Projects/python-compiler/PythonCompiler/Input/mymodule.py'>
    printf("<module '%s' from '%s'>", module->name, module->path);
}
