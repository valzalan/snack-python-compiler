#include <stdlib.h>
#include <stdio.h>
#include "iterator.h"
#include "runtime.h"

Iterator* iterator_create(Iterable* iterable) {
    debugPrint("iterator_create(iterable: %p)\n", iterable);
    Iterator* iterator = calloc(1, sizeof(Iterator));
    iterator->base.typeTag = ITERATOR;
    iterator->iterable = iterable;
    iterator->location = 0;
    return iterator;
}

PyObject* iterator_next(Iterator* iterator) {
    debugPrint("iterator_next(iterator: %p)\n", iterator);
    return iterator->iterable != NULL ? iterator->iterable->next(iterator) : NULL;
}

//eg.: <list_iterator object at 0x104787730>
void iterator_print(Iterator* iterator) {
    printf("<iterator object at %p>", iterator);
}