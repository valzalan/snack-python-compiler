#include <stdio.h>
#include <stdlib.h>
#include <stdarg.h>
#include "set.h"
#include "extern.h"
#include "function.h"
#include "iterator.h"
#include "runtime.h"
#include "string.h"
#include "util.h"

PyType* setType;

PySet* set_create(int argc, ...) {
    debugPrint("set_create(argc: %d)\n", argc);
    PySet* set = calloc(1, sizeof(PySet));
    set->base.base.typeTag = SET;
    set->base.base.type = setType;
    set->base.next = set_next;
    int size = max(8, argc * 2);
    set->size = size;
    set->buckets = calloc(size, sizeof(Node*));

    va_list args;
    va_start(args, argc);
    for (int i = 0; i < argc; i++) {
        set_add(set, va_arg(args, PyObject*));
    }
    va_end(args);

    debugPrint("result: %p\n", set);
    return set;
}

PyType* set_createType() {
    PyType* type = type_create("set", 1, objType);
    type->tp_new = set_new;
    type->tp_init = set_init;

    registerMethodWithParams(type, "add", set_add, sig_method_posOnly1);
    registerMethodWithParams(type, "remove", set_remove, sig_method_posOnly1);
    return type;
}

PyObject* set_new() {
    debugPrint("set_new()\n");
    PySet* set = calloc(1, sizeof(PySet));
    set->base.base.typeTag = SET;
    set->base.base.type = setType;
    set->base.next = set_next;
    set->size = 8;
    set->buckets = calloc(8, sizeof(Node*));
    debugPrint("result: %p\n", set);
    return set;
}

// set(iterable=(), /)
PyObject* set_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("set_init(set: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    PySet* set = (PySet*) obj;

    //TODO: Type check arg?
    if (args->size == 1) {
        PyObject* iterable = args->head[0];
        Iterator* iterator = iterator_create((Iterable*) iterable);
        PyObject* item = iterator_next(iterator);
        while (item != NULL) {
            set_add(set, item);
            item = iterator_next(iterator);
        }
    } else if (args->size > 1) {
        error_fmt("TypeError: set expected at most 1 argument, got %d", args->size);
    }
    return set;
}

//TODO: Optimize?
PyObject* set_next(Iterator* iterator) {
    debugPrint("set_next(iterator: %p)\n", iterator);
    PySet* set = (PySet*) iterator->iterable;
    int count = 0;
    for(int i = 0; i < set->size; i++) {
        Node* cursor = set->buckets[i];
        while(cursor != NULL) {
            if(count == iterator->location) {
                iterator->location++;
                return cursor->data;
            }
            cursor = cursor->next;
            count++;
        }
    }
    return NULL;
}

bool set_contains(PySet* set, PyObject* item) {
    debugPrint("set_contains(set: %p, item: %p)\n", set, item);
    unsigned int index = pyObject_hash(item) % set->size;
    Node* cursor = set->buckets[index];

    while (cursor != NULL) {
        if (pyObject_cmp(EQ, cursor->data, item)) {
            return true;
        }
        cursor = cursor->next;
    }

    return false;
}

void set_resize(PySet* set) {
    debugPrint("set_resize(set: %p)\n", set);
    int new_size = set->size * 2;
    Node** new_buckets = calloc(new_size, sizeof(Node*));

    for (int i = 0; i < set->size; i++) {
        Node *cursor = set->buckets[i];

        while (cursor != NULL) {
            Node* next_node = cursor->next;
            unsigned int new_index = pyObject_hash(cursor->data) % new_size;
            cursor->next = new_buckets[new_index];
            new_buckets[new_index] = cursor;
            cursor = next_node;
        }
    }

    free(set->buckets);
    set->buckets = new_buckets;
    set->size = new_size;
}

void set_add(PySet* set, PyObject* item) {
    debugPrint("set_add(set: %p, item: %p)\n", set, item);
    if (set_contains(set, item)) {
        return;
    }

    if ((float) set->count / (float) set->size > 0.7) {
        set_resize(set);
    }

    unsigned int index = pyObject_hash(item) % set->size;
    Node* new_node = malloc(sizeof(Node));
    new_node->data = item;
    new_node->next = set->buckets[index];
    set->buckets[index] = new_node;
    set->count++;
}

void set_remove(PySet* set, PyObject* item) {
    debugPrint("set_remove(set: %p, item: %p)\n", set, item);
    unsigned int index = pyObject_hash(item) % set->size;

    Node *cursor = set->buckets[index];
    Node *prev = NULL;

    while (cursor != NULL) {
        if (pyObject_cmp(EQ, cursor->data, item)) {
            if (prev == NULL) {
                set->buckets[index] = cursor->next;
            } else {
                prev->next = cursor->next;
            }
            set->count--;
            return;
        }
        prev = cursor;
        cursor = cursor->next;
    }

    printf("RUNTIME ERROR: Element is not contained in the set!");
    panic();
}

PySet* set_copy(PySet* set) {
    debugPrint("set_copy(set: %p)\n", set);
    PySet* result = calloc(1, sizeof(PySet));
    result->base.base.typeTag = SET;
    result->base.next = set_next;
    result->size = set->size;
    result->count = set->count;
    result->buckets = calloc(set->size, sizeof(Node*));
    for (int i = 0; i < set->size; i++) {
        for (Node* cursor = set->buckets[i]; cursor != NULL; cursor = cursor->next) {
            Node* node = malloc(sizeof(Node));
            node->data = cursor->data;
            node->next = result->buckets[i];
            result->buckets[i] = node;
        }
    }
    return result;
}

//NOTE: eg.: {1, 2, 3}
void set_print(PySet* set) {
    debugPrint("set_print(set: %p)\n", set);

    if(set->count == 0) {
        printf("set()");
        return;
    }

    bool first = true;
    printf("{");
    for(int i = 0; i < set->size; i++) {
        Node* cursor = set->buckets[i];
        while(cursor != NULL) {
            if (!first) {
                printf(", ");
            }
            printPyObject(cursor->data, true);
            first = false;
            cursor = cursor->next;
        }
    }
    printf("}");
}
