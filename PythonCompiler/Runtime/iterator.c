#include "iterator.h"

#include <stdio.h>
#include <stdlib.h>

#include "runtime.h"
#include "pyList.h"
#include "range.h"

Iterator* iterator_create(PyObj* iterable) {
    Iterator* iterator = malloc(sizeof(Iterator));
    iterator->iterable = iterable;
    iterator->location = 0;
    return iterator;
}

PyObj* iterator_next(Iterator* iterator) {
    switch (iterator->iterable->type) {
        case LIST:
            return list_next(iterator, (PyList*) iterator->iterable);
        case RANGE:
            return range_next(iterator, (Range*) iterator->iterable);
        default:
            printf("TYPE %d NOT IMPLEMENTED!", iterator->iterable->type);
            panic();
    }
}