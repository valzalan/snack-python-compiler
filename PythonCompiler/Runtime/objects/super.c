#include <stdlib.h>
#include <stdio.h>
#include "super.h"
#include "extern.h"
#include "method.h"
#include "runtime.h"
#include "string.h"
#include "tuple.h"
#include "type.h"

Super* super_create(PyType* startType, PyObject* self) {
    debugPrint("super_create(startType: %p, self: %p)\n", startType, self);
    Super* super = malloc(sizeof(Super));
    super->base.typeTag = SUPER;
    super->startType = startType;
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
    PyTuple* mro = super->self->type->mro;
    int i = 0;
    while (i < mro->size && (PyType*) mro->head[i] != super->startType) {
        i++;
    }

    for (i = i + 1; i < mro->size; i++) {
        PyType* cls = (PyType*) mro->head[i];
        PyObject* result = dict_getItem(cls->base.dict, attr, false);
        if (result != NULL) {
            return bindAttribute(result, (PyObject*) super->self);
        }
    }

    return NULL;
}
