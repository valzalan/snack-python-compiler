#include <stdlib.h>
#include <stdio.h>
#include "instance.h"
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

//TODO: Maybe remove later, redundant
void instance_setAttribute(Instance* self, PyObject* attr, PyObject* value) {
    debugPrint("instance_setAttribute(self: %p, attr: %p, value: %p)\n", self, attr, value);
    dict_setItem(self->attrs, attr, value);
}

PyObject* instance_getAttribute(Instance* self, PyObject* attr) {
    debugPrint("instance_getAttribute(self: %p, attr: %p)\n", self, attr);
    PyObject* instanceAttr = dict_getItem(self->attrs, attr, false);
    if (instanceAttr != NULL) return instanceAttr;
    return dict_getItem(self->class->attrs, attr, true);
}