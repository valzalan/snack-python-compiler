#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include "class.h"
#include "instance.h"
#include "runtime.h"

//TODO: Maybe this can be a char*?
Class* class_create(PyObject* name) {
    debugPrint("class_create(name: %p)\n", name);
    Class* class = calloc(1, sizeof(Class));
    class->base.type = CLASS;
    class->name = name->stringValue;
    class->attrs = dict_create(0);
    debugPrint("class: %p\n", class);
    return class;
}

void class_setAttribute(Class* cls, PyObject* attr, PyObject* value) {
    debugPrint("class_setAttribute(cls: %p, attr: %p, value: %p)\n", cls, attr, value);
    dict_setItem(cls->attrs, attr, value);
}

PyObject* class_getAttribute(Class* cls, PyObject* attr) {
    debugPrint("class_getAttribute(cls: %p, attr: %p)\n", cls, attr);
    return dict_getItem(cls->attrs, attr, true);
}

// void class_addMethod(Class* cls, char* name, void* func) {
//     debugPrint("class_addMethod(cls: %p, name: %s, func: %p)\n", cls, name, func);
//     int index = cls->methodCount;
//     cls->methodCount++;
//     cls->methods = realloc(cls->methods, sizeof(MethodEntry) * cls->methodCount);
//     cls->methods[index].name = strdup(name);
//     cls->methods[index].methodPtr = func;
// }