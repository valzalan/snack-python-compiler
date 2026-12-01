#include "zip.h"
#include <stdio.h>
#include <stdlib.h>
#include "extern.h"
#include "runtime.h"
#include "type.h"
#include "util.h"

PyType* zipType;

PyType* zip_createType() {
    PyType* type = type_create("zip", 1, objType);
    inheritFrom(type, objType);
    type->_new = zip_new;
    type->init = zip_init;
    return type;
}

PyObject* zip_new(PyType* type) {
    debugPrint("zip_new(type: %p)\n", type);
    Zip* zip = calloc(1, sizeof(Zip));
    zip->base.base.typeTag = ZIP;
    zip->base.base.type = zipType;
    zip->base.next = zip_next;
    return zip;
}

// zip(*iterables, strict=False)
PyObject* zip_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("zip_init(obj: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    checkKeywordArgs(kwargs, list_fromStrings(1, "strict"));
    Zip* zip = (Zip*)obj;
    zip->iters = list_create(0);
    for (int i = 0; i < args->size; i++) {
        list_append(zip->iters, (PyObject*) iterator_create((Iterable*) args->head[i]));
    }
    zip->strict = pyObject_convertToBool(dict_getItem(kwargs, str_create("strict"), false));
    return obj;
}

//TODO: Type check iterables items!
Zip* zip_create(PyTuple* iterables, PyObject* strict) {
    Zip* zip = calloc(1, sizeof(Zip));
    zip->base.base.typeTag = ZIP;
    zip->base.base.type = zipType;
    zip->base.next = zip_next;
    zip->iters = list_create(0);
    for (int i = 0; i < iterables->size; i++) {
        list_append(zip->iters, (PyObject*) iterator_create((Iterable*) iterables->head[i]));
    }
    zip->strict = pyObject_convertToBool(strict);
    return zip;
}

PyObject* zip_next(Iterator* iter) {
    Zip* zip = (Zip*) iter->iterable;
    PyTuple* result = tuple_create(0);
    bool hasNull = false;
    int nullIndex = 0;

    for (int i = 0; i < zip->iters->size; i++) {
        PyObject* obj = iterator_next((Iterator*) zip->iters->head[i]);
        if (obj == NULL) {
            hasNull = true;
            nullIndex = i;
        }
        if (obj != NULL) {
            if (hasNull && zip->strict) {
                error_fmt("zip() argument %d is longer than argument %d\n", i + 1, nullIndex + 1);
            }
            if (!hasNull) {
                tuple_append(result, obj);
            }
        }
    }

    return hasNull ? NULL : (PyObject*) result;
}

void zip_print(Zip* zip) {
    printf("<zip object at %p>", zip);
}
