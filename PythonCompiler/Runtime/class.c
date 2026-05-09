#include <stdlib.h>
#include <stdio.h>
#include "class.h"
#include "runtime.h"

//TODO: Maybe this can be a char*?
Class* class_create(PyObject* name) {
    debugPrint("class_create(name: %p)\n", name);
    Class* class = malloc(sizeof(Class));
    class->base.type = CLASS;
    class->name = name->stringValue;
    class->attrs = dict_create(0);
    debugPrint("class: %p\n", class);
    return class;
}

Instance* instance_create(Class* class) {
    debugPrint("instance_create(class: %p)\n", class);
    Instance* instance = malloc(sizeof(Instance));
    instance->base.type = INSTANCE;
    instance->class = class;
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
    //TODO: Search class attributes as well.
    return dict_getItem(self->attrs, attr);
}