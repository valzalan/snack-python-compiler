#include "runtime.h"
#include "map.h"
#include "linked_list.h"
#include <stdio.h>
#include <stdlib.h>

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
PyObject* add_pyObj_int(PyObject* a, int b) {
    debugPrint("runtime.c:add_pyObj_int(a: %p, b: %d)\n", a, b);
    debugPrint("a type: %d\n", a->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT) {
        result->type = INT;
        result->intValue = a->intValue + b;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* add_pyObj_float(PyObject* a, float b) {
    debugPrint("runtime.c:add_pyObj_float(a: %p, b: %f)\n", a, b);
    debugPrint("a type: %d\n", a->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->intValue + b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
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
PyObject* sub_pyObj_int(PyObject* a, int b) {
    debugPrint("runtime.c:sub_pyObj_int(a: %p, b: %d)\n", a, b);
    debugPrint("a type: %d\n", a->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT) {
        result->type = INT;
        result->intValue = a->intValue - b;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* sub_int_pyObj(int a, PyObject* b) {
    debugPrint("runtime.c:sub_int_pyObj(a: %d, b: %p)\n", a, b);
    debugPrint("b type: %d\n", b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (b->type == INT) {
        result->type = INT;
        result->intValue = a - b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a - b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* sub_pyObj_float(PyObject* a, float b) {
    debugPrint("runtime.c:sub_pyObj_float(a: %p, b: %f)\n", a, b);
    debugPrint("a type: %d\n", a->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->intValue - b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* sub_float_pyObj(float a, PyObject* b) {
    debugPrint("runtime.c:sub_float_pyObj(a: %f, b: %p)\n", a, b);
    debugPrint("b type: %d\n", b->type);
    PyObject* result = malloc(sizeof(PyObject));
    if (b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a - b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a - b->floatValue;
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
PyObject* mult_pyObj_int(PyObject* a, int b) {
    debugPrint("runtime.c:mult_pyObj_int(a: %p, b: %d)\n", a, b);
    debugPrint("a type: %d\n", a->type);

    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT) {
        result->type = INT;
        result->intValue = a->intValue * b;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* mult_pyObj_float(PyObject* a, float b) {
    debugPrint("runtime.c:mult_pyObj_float(a: %p, b: %f)\n", a, b);
    debugPrint("a type: %d\n", a->type);

    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->intValue * b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* pyObj_div(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:pyObj_div(a: %p, b: %p)\n", a, b);

    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / (float) b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / b->floatValue;
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / b->floatValue;
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / (float) b->intValue;
    }
    debugPrint("result: %p\n", result);
    return result;
}

__attribute__((force_align_arg_pointer))
PyObject* pyObj_mod(PyObject* a, PyObject* b) {
    debugPrint("runtime.c:pyObj_mod(a: %p, b: %p)\n", a, b);

    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue % b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        //TODO:
        // result->type = FLOAT;
        // result->floatValue = a->floatValue / b->floatValue;
    }
    else if (a->type == INT && b->type == FLOAT) {
        //TODO:
        // result->type = FLOAT;
        // result->floatValue = a->intValue * b->floatValue;
    }
    else if(a->type == FLOAT && b->type == INT) {
        //TODO:
        // result->type = FLOAT;
        // result->floatValue = a->floatValue * b->intValue;
    }
    debugPrint("result: %p\n", result);
    return result;
}

// PyObject* bitAnd()

//     BitAnd,
//     BitOr,
//     BitXor,
//     Lshift,
//     Rshift,
//     And,
//     Or,
//     Neg,
//     Fneg,
//     Not,
//     Invert,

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