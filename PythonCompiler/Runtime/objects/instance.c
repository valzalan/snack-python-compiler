#include <stdlib.h>
#include <stdio.h>
#include "instance.h"

#include "extern.h"
#include "method.h"
#include "runtime.h"

Instance* instance_create(PyType* type) {
    debugPrint("instance_create(type: %p)\n", type);
    Instance* instance = malloc(sizeof(Instance));
    instance->base.typeTag = INSTANCE;
    instance->type = type;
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
    PyObject* result = instance_getAttributeOrNull(self, attr);
    if (result != NULL) return result;
    printf("RUNTIME ERROR: attribute not found.\n");
    panic();
}

PyObject* instance_getAttributeOrNull(Instance* self, PyObject* attr) {
    debugPrint("instance_getAttributeOrNull(self: %p, attr: %p)\n", self, attr);
    PyObject* obj = dict_getItem(self->attrs, attr, false);
    if (obj != NULL) return obj;
    return bindAttribute(type_getAttributeOrNull(self->type, attr), (PyObject*) self);
}

Instance* instance_copy(Instance* instance) {
    debugPrint("instance_copy(instance: %p)\n", instance);
    Instance* result = instance_create(instance->type);
    result->attrs = dict_copy(instance->attrs);
    return result;
}

void instance_print(Instance* obj) {
    //eg.: <__main__.A object at 0x1059ef910>
    //TODO: Print actual module name too
    printf("<__main__.%s' object at %p>", obj->type->name, obj);
}