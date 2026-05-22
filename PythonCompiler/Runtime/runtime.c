#include <stdio.h>
#include <stdlib.h>
#include <stdarg.h>
#include <math.h>
#include "runtime.h"
#include "class.h"
#include "dict.h"
#include "map.h"
#include "extern.h"
#include "instance.h"
#include "list.h"
#include "set.h"
#include "tuple.h"

//TODO: Was objectMap actually the globals dict all along? i think so, just with ids instead of names
Map* objectMap;

//TODO:?
PyDict* globals;

Class* listClass;
Class* setClass;

// NOTE: It seems like this attribute is not needed anymore
// __attribute__((force_align_arg_pointer))

void startRuntime() {
    debugPrint("runtime.c:startRuntime\n");

    // NOTE: This is only needed for running tests!
    setvbuf(stdout, NULL, _IONBF, 0);

    // objectMap = calloc(1, sizeof(Map));

    globals = dict_create(0);

    listClass = list_initClass();
    setClass = set_initClass();
}

void stopRuntime() {
    debugPrint("runtime.c:stopRuntime\n");
    // NOTE: We don't have to free because everything is released on program exit automatically
    // TODO: What to do here? something at some point maybe
}

uint64_t unbox(PyObject* obj) {
    return obj->rawBits;
}

void setGlobal(char* name, PyObject* obj) {
    PyObject* nameObj = pyObject_create_string(name);
    dict_setItem(globals, nameObj, obj);
}

PyObject* getGlobal(char* name) {
    PyObject* nameObj = pyObject_create_string(name);
    return dict_getItem(globals, nameObj, true);
}

PyObject* getOrCreatePyObject(int id) {
    PyObject* obj = get(objectMap, id);
    if (obj == NULL) {
        obj = malloc(sizeof(PyObject));
        insert(objectMap, id, obj);
    }
    return obj;
}

PyObject* setPyObject_int(int id, int value) {
    PyObject* obj = getOrCreatePyObject(id);
    obj->type = INT;
    obj->intValue = value;
    return obj;
}

PyObject* setPyObject_float(int id, double value) {
    PyObject* obj = getOrCreatePyObject(id);
    obj->type = FLOAT;
    obj->floatValue = value;
    return obj;
}

PyObject* setPyObject_bool(int id, bool value) {
    PyObject* obj = getOrCreatePyObject(id);
    obj->type = BOOL;
    // Clearing, because setting boolValue only sets the lowest 1 byte
    obj->rawBits = 0;
    obj->boolValue = value;
    return obj;
}

PyObject* setPyObject_string(int id, char* value) {
    PyObject* obj = getOrCreatePyObject(id);
    obj->type = STRING;
    obj->stringValue = value;
    return obj;
}

void storePyObject(int id, PyObject* obj) {
    debugPrint("storePyObject(id: %d, obj: %p)\n", id, obj);
    insert(objectMap, id, obj);
}

PyObject* getItem(PyObject* container, PyObject* subscript) {
    debugPrint("getItem(container: %p, subscript: %p)\n", container, subscript);
    switch (container->type) {
        case LIST:
            return list_getItem((PyList*) container, subscript);
        case DICT:
            return dict_getItem((PyDict*) container, subscript, true);
        case STRING:
            return pyObject_str_charAt(container, subscript);
        default:
            printf("RUNTIME ERROR: %d type does not support subscripting!", container->type);
            panic();
    }
}

void setItem(PyObject* container, PyObject* subscript, PyObject* value) {
    debugPrint("getItem(container: %p, subscript: %p)\n", container, subscript);
    switch (container->type) {
        case LIST:
            list_setItem((PyList*) container, subscript, value);
            break;
        case DICT:
            dict_setItem((PyDict*) container, subscript, value);
            break;
        default:
            printf("RUNTIME ERROR: %d type does not support subscripting!", container->type);
            panic();
    }
}

void setAttribute(PyObject* target, PyObject* attr, PyObject* value) {
    debugPrint("setAttribute(target: %p, attribute: %p, value: %p)\n", target, attr, value);
    switch (target->type) {
        case CLASS:
            class_setAttribute((Class*) target, attr, value);
            break;
        case INSTANCE:
            instance_setAttribute((Instance*) target, attr, value);
            break;
        default:
            printf("RUNTIME ERROR: NOT IMPLEMENTED!");
            panic();
    }
}

PyObject* getAttribute(PyObject* target, PyObject* attr) {
    debugPrint("getAttribute(target: %p, attribute: %p)\n", target, attr);
    switch (target->type) {
        case CLASS:
            return class_getAttribute((Class*) target, attr);
        case INSTANCE:
            return instance_getAttribute((Instance*) target, attr);
        case LIST:
            return class_getAttribute(listClass, attr);
        case SET:
            return class_getAttribute(setClass, attr);
        default:
            printf("RUNTIME ERROR: NOT IMPLEMENTED!");
            panic();
    }
}

void printPyObject(PyObject* obj, bool quoteStrings) {
    debugPrint("printPyObject(obj: %p, quoteStrings: %d)\n", obj, quoteStrings);
    switch (obj->type) {
        case NONE:
            printf("None");
        case INT:
            printf("%d", obj->intValue);
            break;
        case FLOAT:
            printf("%f", obj->floatValue);
            break;
        case BOOL:
            printf("%s", obj->boolValue ? "True" : "False");
            break;
        case STRING:
            printf(quoteStrings ? "'%s'" : "%s", obj->stringValue);
            break;
        case LIST:
            list_print((PyList*) obj);
            break;
        case TUPLE:
            tuple_print((PyTuple*) obj);
            break;
        case DICT:
            dict_print((PyDict*) obj);
            break;
        case SET:
            set_print((PySet*) obj);
            break;
        default:
            printf("RUNTIME ERROR: Printing not implemented for type: %d\n", obj->type);
            panic();
    }
}

void print(int argc, ...) {
    debugPrint("print(argc: %d)\n", argc);
    va_list args;
    va_start(args, argc);
    for (int i = 0; i < argc; i++) {
        if (i > 0 && i < argc) printf(" ");
        PyObject* obj = va_arg(args, PyObject*);
        printPyObject(obj, false);
    }
    va_end(args);
    printf("\n");
}

PyObject* len(PyObject* obj) {
    switch (obj->type) {
        case LIST:
            return pyObject_create_int(((PyList*)obj)->size);
        case TUPLE:
            return pyObject_create_int(((PyTuple*)obj)->size);
        case DICT:
            return pyObject_create_int(((PyDict*)obj)->size);
        case SET:
            return pyObject_create_int(((PySet*)obj)->count);
        default:
            printf("RUNTIME ERROR: len is not defined for type %d", obj->type);
            panic();
    }
}

PyList* zip(int argc, ...) {
    Iterator* iterators[argc];
    va_list args;
    va_start(args, argc);
    for (int i = 0; i < argc; i++) {
        iterators[i] = iterator_create(va_arg(args, Iterable*));
    }
    va_end(args);

    PyList* result = list_create(0);
    bool hasNull = false;
    while(!hasNull) {
        PyTuple* tuple = tuple_create(0);
        for(int i = 0; i < argc; i++) {
            PyObject* item = iterator_next(iterators[i]);
            if (item == NULL) {
                hasNull = true;
                break;
            }
            tuple_append(tuple, item);
        }
        if (!hasNull) {
            list_append(result, (PyObject*) tuple);
        }
    }

    return result;
    // return iterator_create((Iterable*) result);
}

PyObject* py_abs(PyObject* obj) {
    switch (obj->type) {
        case INT:
            return pyObject_create_int(abs(obj->intValue));
        case FLOAT:
            return pyObject_create_float(fabs(obj->floatValue));
        case BOOL:
            return pyObject_create_int(obj->boolValue);
        default:
            printf("RUNTIME ERROR: Value must be a number!\n");
            panic();
    }
}

PyObject* all(Iterable* iterable) {
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        if(!pyObject_cast_bool(item)) {
            return pyObject_create_bool(false);
        }
        item = iterator_next(iterator);
    }
    return pyObject_create_bool(true);
}

PyObject* any(Iterable* iterable) {
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        if(pyObject_cast_bool(item)) {
            return pyObject_create_bool(true);
        }
        item = iterator_next(iterator);
    }
    return pyObject_create_bool(false);
}

// PyObject* py_bool(PyObject* obj) {
//
// }

//TODO: How to handle optional arguments? sum(iterable, start=0)?
// Probably with explicit other function

PyObject* sum(Iterable* iterable) {
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    PyObject* result = pyObject_create_int(0);
    while(item != NULL) {
        result = pyObject_add(result, item);
        item = iterator_next(iterator);
    }
    return result;
}

// PyObject* sum_start(Iterable* iterable, int start) {
//
// }

PyList* list(Iterable* iterable) {
    PyList* list = list_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        list_append(list, item);
        item = iterator_next(iterator);
    }
    return list;
}

PyTuple* tuple(Iterable* iterable) {
    PyTuple* tuple = tuple_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        tuple_append(tuple, item);
        item = iterator_next(iterator);
    }
    return tuple;
}

PySet* set(Iterable* iterable) {
    PySet* set = set_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        set_add(set, item);
        item = iterator_next(iterator);
    }
    return set;
}

PyDict* dict(Iterable* iterable) {
    PyDict* dict = dict_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        Iterator* subIterator = iterator_create((Iterable*) item);
        PyObject* key = iterator_next(subIterator);
        PyObject* value = iterator_next(subIterator);
        dict_setItem(dict, key, value);
        item = iterator_next(iterator);
    }
    return dict;
}

//TODO: self currently unused;
Class* super(Class* cls, Instance* self) {
    return cls->parent;
}