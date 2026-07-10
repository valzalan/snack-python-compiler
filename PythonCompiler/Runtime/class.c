#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include "class.h"
#include "extern.h"
#include "instance.h"
#include "runtime.h"

Class* class_create(char* name, Class* parent) {
    debugPrint("class_create(name: %p)\n", name);
    Class* class = calloc(1, sizeof(Class));
    class->base.type = CLASS;
    class->name = strdup(name);
    class->parent = parent;
    class->attrs = dict_create(0);
    debugPrint("class: %p\n", class);
    return class;
}

void class_setAttribute(Class* cls, PyObject* attr, PyObject* value) {
    debugPrint("class_setAttribute(cls: %p, attr: %p, value: %p)\n", cls, attr, value);
    dict_setItem(cls->attrs, attr, value);
}

//TODO: Can attr be char* here?
PyObject* class_getAttribute(Class* cls, PyObject* attr) {
    debugPrint("class_getAttribute(cls: %p, attr: %p)\n", cls, attr);
    PyObject* result = class_getAttributeOrNull(cls, attr);
    if (result != NULL) return result;
    printf("RUNTIME ERROR: Attribute \"%s\" not found on class.\n", attr->stringValue);
    panic();
}

PyObject* class_getAttributeOrNull(Class* cls, PyObject* attr) {
    debugPrint("class_getAttributeOrNull(cls: %p, attr: %p)\n", cls, attr);
    PyObject* result = dict_getItem(cls->attrs, attr, false);
    if (result != NULL) return result;
    if (cls->parent != NULL) return class_getAttribute(cls->parent, attr);
    return NULL;
}

//TODO: Inline maybe?
void class_print(Class* cls) {
    //eg.: <class '__main__.A'>
    //TODO: Print actual module name too
    printf("<class '__main__.%s'>", cls->name);
}