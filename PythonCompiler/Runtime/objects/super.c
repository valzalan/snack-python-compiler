#include <stdlib.h>
#include <stdio.h>
#include "super.h"
#include "extern.h"
#include "method.h"
#include "runtime.h"
#include "string.h"

Super* super_create(Class* startClass, Instance* self) {
    debugPrint("super_create(startClass: %p, self: %p)\n", startClass, self);
    Super* super = malloc(sizeof(Super));
    super->base.type = SUPER;
    super->startClass = startClass;
    super->self = self;
    return super;
}

PyObject* super_getAttribute(Super* super, PyObject* attr) {
    debugPrint("super_getAttribute(super: %p, attr: %p)\n", super, attr);
    PyObject* result = super_getAttributeOrNull(super, attr);
    if (result != NULL) return result;
    printf("RUNTIME ERROR: super object has no attribute ");
    str_print((PyString*) attr, false);
    printf(".\n");
    panic();
}

PyObject* super_getAttributeOrNull(Super* super, PyObject* attr) {
    debugPrint("super_getAttributeOrNull(super: %p, attr: %p)\n", super, attr);
    PyTuple* mro = super->self->class->mro;
    int i = 0;
    while (i < mro->size && (Class*) mro->head[i] != super->startClass) {
        i++;
    }

    for (i = i + 1; i < mro->size; i++) {
        Class* cls = (Class*) mro->head[i];
        PyObject* result = dict_getItem(cls->attrs, attr, false);
        if (result != NULL) {
            return bindAttribute(result, (PyObject*) super->self);
        }
    }

    return NULL;
}
