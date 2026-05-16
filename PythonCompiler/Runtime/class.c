#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include "class.h"
#include "instance.h"
#include "runtime.h"

Class* class_create(char* name) {
    debugPrint("class_create(name: %p)\n", name);
    Class* class = calloc(1, sizeof(Class));
    class->base.type = CLASS;
    class->name = strdup(name);
    class->attrs = dict_create(0);
    debugPrint("class: %p\n", class);
    return class;
}

//TODO: Maybe remove later, redundant
void class_setAttribute(Class* cls, PyObject* attr, PyObject* value) {
    debugPrint("class_setAttribute(cls: %p, attr: %p, value: %p)\n", cls, attr, value);
    dict_setItem(cls->attrs, attr, value);
}

//TODO: Maybe remove later, redundant
PyObject* class_getAttribute(Class* cls, PyObject* attr) {
    debugPrint("class_getAttribute(cls: %p, attr: %p)\n", cls, attr);
    return dict_getItem(cls->attrs, attr, true);
}