#include "module.h"
#include <stdio.h>
#include <stdlib.h>

#include "runtime.h"

Module* module_create(char* name, char* path) {
    debugPrint("module_create()\n");
    Module* module = malloc(sizeof(Module));
    module->base.type = MODULE;
    module->name = name;
    module->path = path;
    module->globals = dict_create(0);
    debugPrint("module: %p\n", module);
    return module;
}
