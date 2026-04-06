#include <stdio.h>
#include <stdlib.h>
#include "runtime.h"
#include "map.h"
#include "extern.h"

Map* objectMap;

// NOTE: It seems like this attribute is not needed anymore
// __attribute__((force_align_arg_pointer))

void startRuntime()
{
    debugPrint("runtime.c:startRuntime\n");
    objectMap = malloc(sizeof(Map));
    objectMap->size = 0;
}

void stopRuntime()
{
    debugPrint("runtime.c:stopRuntime\n");
    // NOTE: We don't have to free because everything is released on program exit automatically
    // TODO: What to do here? something at some point maybe
}

uint64_t unbox(PyObject* obj) {
    return obj->rawBits;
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
    insert(objectMap, id, obj);
}

void printPyObject(PyObject* obj) {
    switch (obj->type) {
        case INT:
            printf("%d\n", obj->intValue);
            break;
        case FLOAT:
            printf("%f\n", obj->floatValue);
            break;
        case BOOL:
            if (obj->boolValue) {
                printf("True\n");
            }
            else {
                printf("False\n");
            }
            break;
        case STRING:
            printf("%s\n", obj->stringValue);
            break;
        default:
            printf("RUNTIME ERROR: Printing not implemented for type: %d\n", obj->type);
            panic();
    }
}