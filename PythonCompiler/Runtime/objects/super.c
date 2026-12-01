#include <stdlib.h>
#include <stdio.h>
#include "super.h"
#include "extern.h"
#include "method.h"
#include "runtime.h"
#include "string.h"
#include "tuple.h"
#include "type.h"
#include "util.h"

PyType* superType;

PyType* super_createType() {
    PyType* type = type_create("super", 1, objType);
    inheritFrom(type, objType);
    type->_new = super_new;
    type->init = super_init;
    type->getattr = super_getAttributeOrNull;
    return type;
}

PyObject* super_new(PyType* type) {
    debugPrint("super_new(type: %p)\n", type);
    Super* super = calloc(1, sizeof(Super));
    super->base.typeTag = SUPER;
    super->base.type = superType;
    return super;
}

// class super
// class super(type, object_or_type=None, /)
PyObject* super_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("super_init(obj: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    checkArgCount(args, 1, 2);
    checkKeywordArgs(kwargs, list_fromStrings(0));

    Super* super = (Super*)obj;
    super->startType = args->head[0];
    //TODO: Maybe we don't need to actually add noneObject here? NULL could be enough?
    super->self = args->size == 2 ? args->head[1] : noneObject;
    return obj;
}

Super* super_create(PyType* startType, PyObject* self) {
    debugPrint("super_create(startType: %p, self: %p)\n", startType, self);
    Super* super = calloc(1, sizeof(Super));
    super->base.typeTag = SUPER;
    super->base.type = superType;
    super->startType = startType;
    super->self = self;
    return super;
}

PyObject* super_getAttribute(Super* super, PyObject* attr) {
    debugPrint("super_getAttribute(super: %p, attr: %p)\n", super, attr);
    PyObject* result = super_getAttributeOrNull(super, attr);
    if (result != NULL) return result;
    error_fmt("super object has no attribute '%s'", ((PyString*)attr)->data);
}

PyObject* super_getAttributeOrNull(PyObject* obj, PyObject* attr) {
    debugPrint("super_getAttributeOrNull(obj: %p, attr: %p)\n", obj, attr);
    Super* super = (Super*)obj;
    PyTuple* mro = super->self->type->mro;
    int i = 0;
    while (i < mro->size && (PyType*) mro->head[i] != super->startType) {
        i++;
    }
    for (i = i + 1; i < mro->size; i++) {
        PyType* cls = (PyType*) mro->head[i];
        PyObject* result = dict_getItem(cls->base.dict, attr, false);
        if (result != NULL) {
            return bindAttribute(result, super->self);
        }
    }
    return NULL;
}
