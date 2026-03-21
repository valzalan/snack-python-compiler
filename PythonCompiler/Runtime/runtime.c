#include "runtime.h"
#include "map.h"
#include "linked_list.h"
#include <stdio.h>
#include <stdlib.h>
#include <math.h>

Map* objectMap;

// NOTE: It seems like this attribute is needed for functions that are called directly from asm.
// Only needed when using GCC AND System V ABI?
//TODO: Check at some point later if these are still needed?
__attribute__((force_align_arg_pointer))
void startRuntime()
{
    debugPrint("runtime.c:startRuntime\n");

    objectMap = malloc(sizeof(Map));
    objectMap->size = 0;
}

__attribute__((force_align_arg_pointer))
void stopRuntime()
{
    debugPrint("runtime.c:stopRuntime\n");

    //TODO: Free individual lists and their nodes. Do we have to? If program exits, everything is released no?
    free(objectMap);
}

//TODO: Should we free temp objects here?
// What are temp objects? objects which does not have a valid id?
// Should we just wait until we make a gc?
__attribute__((force_align_arg_pointer))
PyObject* add_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:add_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue + b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue + b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result obj: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* sub_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:sub_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue - b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue - b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* mult_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:mult_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);

    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue * b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue * b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* div_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:div_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);

    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / (float) b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / (float) b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* floorDiv_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:floorDiv_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);

    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue / b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->floatValue / b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->intValue / b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->floatValue / b->intValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* mod_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:mod_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue % b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->floatValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->intValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->floatValue, b->intValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* pow_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:pow_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        if (b->intValue < 0) {
            result->type = FLOAT;
            debugPrint("a value: %d, b value: %d\n", a->intValue, b->intValue);
            result->floatValue = pow(a->intValue, b->intValue);
            debugPrint("result value: %f\n", result->floatValue);
        }
        else {
            result->type = INT;
            result->intValue = pow(a->intValue, b->intValue);
            debugPrint("result value: %d\n", result->intValue);
        }
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = pow(a->floatValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = pow(a->intValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = pow(a->floatValue, b->intValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* bitAnd_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:bitAnd_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue & b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be ints.");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* bitOr_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:bitOr_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue | b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be ints.");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* bitXor_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:bitXor_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue ^ b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be ints.");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* lshift_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:lshift_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue << b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be ints.");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* rshift_pyObj(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:rshift_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue >> b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be ints.");
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* boxInt(int value) {
    debugPrint("runtime.c:boxInt(value: %d)\n", value);
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = value;
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* boxFloat(float value) {
    debugPrint("runtime.c:boxInt(value: %f)\n", value);
    PyObject* result = malloc(sizeof(PyObject));
    result->type = FLOAT;
    result->floatValue = value;
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* createPyObject(int id) {
    PyObject* result = malloc(sizeof(PyObject));
    insert(objectMap, id, result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* setPyObject_int(int id, int value) {
    debugPrint("runtime.c:setPyObject_int(id: %d, value: %d)\n", id, value);
    PyObject* obj = get(objectMap, id);
    if (obj == NULL) {
        obj = createPyObject(id);
    }
    obj->intValue = value;
    obj->type = INT;
    debugPrint("result: %p\n", obj);
    return obj;
}

PyObject* setPyObject_float(int id, float value) {
    debugPrint("runtime.c:setPyObject_float(id: %d, value: %f)\n", id, value);
    PyObject* obj = get(objectMap, id);
    if (obj == NULL) {
        obj = createPyObject(id);
    }
    obj->floatValue = value;
    obj->type = FLOAT;
    debugPrint("result: %p\n", obj);
    return obj;
}

__attribute__((force_align_arg_pointer))
void storePyObject(PyObject* obj, int id) {
    debugPrint("runtime.c:storePyObject(obj: %p, id: %d)\n", obj, id);
    insert(objectMap, id, obj);
}

__attribute__((force_align_arg_pointer))
void printPyObject(PyObject* obj) {
    debugPrint("runtime.c:printPyObject(obj: %p)\n", obj);
    switch (obj->type) {
        case INT:
            printf("%d\n", obj->intValue);
            break;
        case FLOAT:
            printf("%f\n", obj->floatValue);
            break;
        default:
            printf("Unknown type: %d\n", obj->type);
    }
}





// __attribute__((force_align_arg_pointer))
// List* createList(char* name)
// {
//     debugPrint("runtime.c:createList(name: %s)\n", name);
//     List* list = malloc(sizeof(List));
//     list->head = NULL;
//     list->size = 0;
//
//     insert(listMap, name, list);
//     return list;
// }

// __attribute__((force_align_arg_pointer))
// void appendListItem_int(char* listName, int value)
// {
//     debugPrint("runtime.c:appendListItem_int(listName: %s, value: %d)\n", listName, value);
//     List* list = get(listMap, listName);
//     Node* newNode = createNode(INT, value, 0, 0);
//     insertAtEnd(list, newNode);
// }
//
// __attribute__((force_align_arg_pointer))
// void appendListItem_float(char* listName, float value)
// {
//     debugPrint("runtime.c:appendListItem_float(listName: %s, value: %f)\n", listName, value);
//     List* list = get(listMap, listName);
//     Node* newNode = createNode(FLOAT, 0, value, 0);
//     insertAtEnd(list, newNode);
// }
//
// __attribute__((force_align_arg_pointer))
// void appendListItem_bool(char* listName, int value)
// {
//     debugPrint("runtime.c:appendListItem_bool(listName: %s, value: %d)\n", listName, value);
//     List* list = get(listMap, listName);
//     Node* newNode = createNode(BOOL, 0, 0, value);
//     insertAtEnd(list, newNode);
// }
//
// __attribute__((force_align_arg_pointer))
// void setListItem_int(char* listName, int value, int index)
// {
//     debugPrint("runtime.c:setListItem_int(listName: %s, value: %d, index: %d)\n", listName, value, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     node->intData = value;
// }
//
// __attribute__((force_align_arg_pointer))
// void setListItem_float(char* listName, float value, int index)
// {
//     debugPrint("runtime.c:setListItem_float(listName: %s, value: %f, index: %d)\n", listName, value, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     node->floatData = value;
// }
//
// __attribute__((force_align_arg_pointer))
// void setListItem_bool(char* listName, int value, int index)
// {
//     debugPrint("runtime.c:setListItem_bool(listName: %s, value: %d, index: %d)\n", listName, value, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     node->boolData = value;
// }
//
// __attribute__((force_align_arg_pointer))
// int getListItem_int(char* listName, int index)
// {
//     debugPrint("runtime.c:getListItem_int(listName: %s, index: %d)\n", listName, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     return node->intData;
// }
//
// __attribute__((force_align_arg_pointer))
// float getListItem_float(char* listName, int index)
// {
//     debugPrint("runtime.c:getListItem_float(listName: %s, index: %d)\n", listName, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     return node->floatData;
// }
//
// __attribute__((force_align_arg_pointer))
// int getListItem_bool(char* listName, int index)
// {
//     debugPrint("runtime.c:getListItem_bool(listName: %s, index: %d)\n", listName, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     return node->boolData;
// }
//
// //TODO: Use int return for floats too and add conversions? How much precision would be lost?
// //TODO: Use void pointer instead as return?
// __attribute__((force_align_arg_pointer))
// void* getListItem_unknown(char* listName, int index)
// {
//     debugPrint("runtime.c:getListItem_unknown(listName: %s, index: %d)\n", listName, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     switch (node->pyType)
//     {
//         case INT:
//             return &node->intData;
//         case FLOAT:
//             return &node->floatData;
//         case BOOL:
//             return &node->boolData;
//         default:
//         {
//             printf("Type: %d not supported!\n", node->pyType);
//             return NULL;
//         }
//     }
// }
//
// __attribute__((force_align_arg_pointer))
// void setListItemType(char* listName, int index, int pyType)
// {
//     debugPrint("runtime.c:setListItemType(listName: %s, index: %d, pyType: %d)\n", listName, index, pyType);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     node->pyType = pyType;
// }
//
// __attribute__((force_align_arg_pointer))
// int getListItemType(char* listName, int index)
// {
//     debugPrint("runtime.c:getListItemType(listName: %s, index: %d)\n", listName, index);
//     List* list = get(listMap, listName);
//     Node* node = getItemAt(list, index);
//     return node->pyType;
// }
//
// void printList(char* listName)
// {
//     debugPrint("runtime.c:printList(listName: %s)\n", listName);
//     Node* head = (Node*) get(listMap, listName);
//     printLinkedList(head);
// }