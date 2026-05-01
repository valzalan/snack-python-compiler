#include <stdlib.h>
#include <stdio.h>
#include "iterator.h"
#include "runtime.h"

Iterator* iterator_create(Iterable* iterable) {
    debugPrint("iterator_create(iterable: %p)\n", iterable);
    Iterator* iterator = malloc(sizeof(Iterator));
    iterator->iterable = iterable;
    iterator->location = 0;
    return iterator;
}

PyObject* iterator_next(Iterator* iterator) {
    debugPrint("iterator_next(iterator: %p)\n", iterator);
    return iterator->iterable != NULL ? iterator->iterable->next(iterator) : NULL;
}

void iterator_print(Iterator* iterator) {
    printf("iterator: [");
    PyObject* item = iterator_next(iterator);
    while(item) {
        if (iterator->location > 1) printf(", ");
        printPyObject(item, true);
        item = iterator_next(iterator);
    }
    printf("]");
}