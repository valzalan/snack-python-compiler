#include <stdlib.h>
#include "class.h"

//TODO: Maybe this can be a char*?
Class* class_create(PyObject* name) {
    Class* class = malloc(sizeof(Class));
    class->base.type = CLASS;
    class->name = name->stringValue;
    class->attrs = dict_create(0);
    return class;
}

Instance* instance_create(Class* class) {
    Instance* instance = malloc(sizeof(Instance));
    instance->base.type = INSTANCE;
    instance->class = class;
    instance->attrs = dict_create(0);
    return instance;
}

void instance_setAttribute(Instance* self, PyObject* attr, PyObject* value) {
    dict_setItem(self->attrs, attr, value);
}

PyObject* instance_getAttribute(Instance* self, PyObject* attr) {
    //TODO: Search class attributes as well.
    return dict_getItem(self->attrs, attr);
}