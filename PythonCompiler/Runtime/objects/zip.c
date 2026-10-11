#include "zip.h"

#include <stdio.h>
#include <stdlib.h>

#include "extern.h"

//TODO: Type check iterables items!
Zip* zip_create(PyTuple* iterables, PyObject* strict) {
    Zip* zip = malloc(sizeof(Zip));
    zip->base.base.typeTag = ZIP;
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
                printf("ValueError: zip() argument %d is longer than argument %d\n", i + 1, nullIndex + 1);
                panic();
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
