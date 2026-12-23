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

void set_initType() {
    type_initFor(setType, "set", 1, objType);
    setType->_new = set_new;
    setType->init = set_init;
    setType->str = set_str;

    registerMethodWithParams(setType, "add", set_add, sig_method_posOnly1);
    registerMethodWithParams(setType, "remove", set_remove, sig_method_posOnly1);
    registerMethodWithParams(setType, "discard", set_discard, sig_method_posOnly1);
    registerMethodWithParams(setType, "copy", set_copy, sig_method_posOnly0);
    registerMethodWithParams(setType, "clear", set_clear, sig_method_posOnly0);
    registerMethodWithParams(setType, "pop", set_pop, sig_method_posOnly0);
    Signature* updateSig = signature_create(0, 1, 0, 0, 0, "others", 0);
    registerMethodWithParams(setType, "update", set_update, updateSig);
}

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

PyObject* set_new(PyType* type) {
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
    checkArgCount(args, 0, 1);
    checkKeywordArgs(kwargs, list_fromStrings(0));
    //TODO: Type check arg
    PySet* set = (PySet*) obj;
    if (args->size == 0) return set;
    PyObject* iterable = args->head[0];
    Iterator* iterator = iterator_create((Iterable*) iterable);
    PyObject* item = iterator_next(iterator);
    while (item != NULL) {
        set_add(set, item);
        item = iterator_next(iterator);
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

PyObject* set_add(PySet* set, PyObject* item) {
    debugPrint("set_add(set: %p, item: %p)\n", set, item);
    if (set_contains(set, item)) {
        return noneObject;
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
    return noneObject;
}

PyObject* set_remove(PySet* set, PyObject* item) {
    debugPrint("set_remove(set: %p, item: %p)\n", set, item);
    //TODO: This is not really efficient, should think about it later
    if (!set_contains(set, item)) error("element is not contained in the set");
    set_discard(set, item);
    return noneObject;
}

PyObject* set_discard(PySet* set, PyObject* item) {
    debugPrint("set_discard(set: %p, item: %p)\n", set, item);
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
            return noneObject;
        }
        prev = cursor;
        cursor = cursor->next;
    }
    return noneObject;
}

PySet* set_copy(PySet* set) {
    debugPrint("set_copy(set: %p)\n", set);
    PySet* result = set_new(setType);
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

PyObject* set_clear(PySet* set) {
    debugPrint("set_clear(set: %p)\n", set);
    for (int i = 0; i < set->size; i++) {
        Node* cursor = set->buckets[i];
        while (cursor != NULL) {
            Node* next = cursor->next;
            free(cursor);
            cursor = next;
        }
        set->buckets[i] = NULL;
    }
    set->count = 0;
    return noneObject;
}

PyObject* set_pop(PySet* set) {
    debugPrint("set_pop(set: %p)\n", set);
    if (set->count == 0) error("pop from an empty set");

    for (int i = 0; i < set->size; i++) {
        Node* node = set->buckets[i];
        if (node == NULL) continue;

        set->buckets[i] = node->next;
        set->count--;

        PyObject* item = node->data;
        free(node);
        return item;
    }

    error("set.count was non-zero, but there was no item in it");
}

PyObject* set_update(PySet* set, PyTuple* others) {
    debugPrint("set_update(set: %p, others: %p)\n", set, others);
    for (int i = 0; i < others->size; i++) {
        Iterator* iter = iterator_create((Iterable*) others->head[i]);
        for (PyObject* item = iterator_next(iter); item != NULL; item = iterator_next(iter)) {
            set_add(set, item);
        }
    }
    return noneObject;
}

bool set_equals(PySet* set, PySet* other) {
    debugPrint("set_equals(set: %p, other: %p)\n", set, other);
    if (set == other) return true;
    if (set->count != other->count) return false;
    for (int i = 0; i < set->size; i++) {
        for (Node* cursor = set->buckets[i]; cursor != NULL; cursor = cursor->next) {
            if (!set_contains(other, cursor->data)) return false;
        }
    }
    return true;
}

void set_print(PySet* set) {
    printf(set_str(set)->data);
}

//NOTE: eg.: {1, 2, 3}
PyString* set_str(PyObject* obj) {
    PySet* set = (PySet*) obj;
    if (set->count == 0) {
        return str_create("set()");
    }
    bool first = true;
    PyString* str = str_create("{");
    for(int i = 0; i < set->size; i++) {
        Node* cursor = set->buckets[i];
        while(cursor != NULL) {
            if (!first) {
                str_appendStr(str, ", ");
            }
            PyObject* item = cursor->data;
            //TODO: __repr__ instead?
            str = str_concat(str, item->type->str(item));
            first = false;
            cursor = cursor->next;
        }
    }
    str_appendStr(str, "}");
    return str;
}
