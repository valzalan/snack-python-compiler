#include "iterable.h"

#include <stdlib.h>

Iterable* iter_init(PyList* list) {
    Iterable* iterable = malloc(sizeof(Iterable));
    iterable->values = list;
    iterable->location = 0;
    return iterable;
}

PyObj* iter_next(Iterable* iter) {
    if (iter->location < iter->values->size) {
        return iter->values->head[iter->location++];
    }
    return NULL;
}
