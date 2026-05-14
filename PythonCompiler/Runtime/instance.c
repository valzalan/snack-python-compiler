#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include "instance.h"
#include "extern.h"
#include "runtime.h"

Instance* instance_create(Class* cls) {
    debugPrint("instance_create(class: %p)\n", cls);
    Instance* instance = malloc(sizeof(Instance));
    instance->base.type = INSTANCE;
    instance->class = cls;
    instance->attrs = dict_create(0);
    debugPrint("instance: %p\n", instance);
    return instance;
}

void instance_setAttribute(Instance* self, PyObject* attr, PyObject* value) {
    debugPrint("instance_setAttribute(self: %p, attr: %p, value: %p)\n", self, attr, value);
    dict_setItem(self->attrs, attr, value);
}

PyObject* instance_getAttribute(Instance* self, PyObject* attr) {
    debugPrint("instance_getAttribute(self: %p, attr: %p)\n", self, attr);
    PyObject* instanceAttr = dict_getItem(self->attrs, attr, false);
    if (instanceAttr != NULL) return instanceAttr;
    return class_getAttribute(self->class, attr);
}

// void* instance_getMethod(Instance* instance, char* attrName) {
//     debugPrint("instance_getMethod(instance: %p, attr: %s)\n", instance, attrName);
//     for (int i = 0; i < instance->class->methodCount; i++) {
//         if (strcmp(instance->class->methods[i].name, attrName) == 0) {
//             return instance->class->methods[i].methodPtr;
//         }
//     }
//
//     printf("RUNTIME ERROR: Method \"%s\" not found.\n", attrName);
//     panic();
// }