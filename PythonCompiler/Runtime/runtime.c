#include "runtime.h"
#include "map.h"
#include "linked_list.h"
#include <stdio.h>
#include <stdlib.h>

Map* listMap;

// NOTE: It seems like this attribute is needed for functions that are called directly from asm.
// Only needed when using GCC AND System V ABI?
__attribute__((force_align_arg_pointer))
void startRuntime()
{
    debugPrint("runtime.c:startRuntime\n");

    listMap = malloc(sizeof(Map));
    listMap->size = 0;
}

__attribute__((force_align_arg_pointer))
void stopRuntime()
{
    debugPrint("runtime.c:stopRuntime\n");

    //TODO: Free individual lists and their nodes. Do we have to? If program exits, everything is released no?
    free(listMap);
}

// struct PyObject* PyObject_GetIter(struct PyObject* obj) {
//
//
//     // if (obj->type->tp_iter)
//         // return obj->type->tp_iter(obj);
//
//     // if (obj->type->sq_item)
//     //     return PySeqIter_New(obj);
//
//     // error("object is not iterable");
// }


__attribute__((force_align_arg_pointer))
List* createList(char* name)
{
    debugPrint("runtime.c:createList(name: %s)\n", name);
    List* list = malloc(sizeof(List));
    list->head = NULL;
    list->size = 0;
   
    insert(listMap, name, list);
    return list;
}

__attribute__((force_align_arg_pointer))
void appendListItem_int(char* listName, int value)
{
    debugPrint("runtime.c:appendListItem_int(listName: %s, value: %d)\n", listName, value);
    List* list = get(listMap, listName);
    Node* newNode = createNode(INT, value, 0, 0);
    insertAtEnd(list, newNode);
}

__attribute__((force_align_arg_pointer))
void appendListItem_float(char* listName, float value)
{
    debugPrint("runtime.c:appendListItem_float(listName: %s, value: %f)\n", listName, value);
    List* list = get(listMap, listName);
    Node* newNode = createNode(FLOAT, 0, value, 0);
    insertAtEnd(list, newNode);
}

__attribute__((force_align_arg_pointer))
void appendListItem_bool(char* listName, int value)
{
    debugPrint("runtime.c:appendListItem_bool(listName: %s, value: %d)\n", listName, value);
    List* list = get(listMap, listName);
    Node* newNode = createNode(BOOL, 0, 0, value);
    insertAtEnd(list, newNode);
}

__attribute__((force_align_arg_pointer))
void setListItem_int(char* listName, int value, int index)
{
    debugPrint("runtime.c:setListItem_int(listName: %s, value: %d, index: %d)\n", listName, value, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    node->intData = value;
}

__attribute__((force_align_arg_pointer))
void setListItem_float(char* listName, float value, int index)
{
    debugPrint("runtime.c:setListItem_float(listName: %s, value: %f, index: %d)\n", listName, value, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    node->floatData = value;
}

__attribute__((force_align_arg_pointer))
void setListItem_bool(char* listName, int value, int index)
{
    debugPrint("runtime.c:setListItem_bool(listName: %s, value: %d, index: %d)\n", listName, value, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    node->boolData = value;
}

__attribute__((force_align_arg_pointer))
int getListItem_int(char* listName, int index)
{
    debugPrint("runtime.c:getListItem_int(listName: %s, index: %d)\n", listName, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    return node->intData;
}

__attribute__((force_align_arg_pointer))
float getListItem_float(char* listName, int index)
{
    debugPrint("runtime.c:getListItem_float(listName: %s, index: %d)\n", listName, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    return node->floatData;
}

__attribute__((force_align_arg_pointer))
int getListItem_bool(char* listName, int index)
{
    debugPrint("runtime.c:getListItem_bool(listName: %s, index: %d)\n", listName, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    return node->boolData;
}

//TODO: Use int return for floats too and add conversions? How much precision would be lost?
//TODO: Use void pointer instead as return?
__attribute__((force_align_arg_pointer))
void* getListItem_unknown(char* listName, int index)
{
    debugPrint("runtime.c:getListItem_unknown(listName: %s, index: %d)\n", listName, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    switch (node->pyType)
    {
        case INT:
            return &node->intData;
        case FLOAT:
            return &node->floatData;
        case BOOL:
            return &node->boolData;
        default:
        {
            printf("Type: %d not supported!\n", node->pyType);
            return NULL;
        }
    }
}

__attribute__((force_align_arg_pointer))
void setListItemType(char* listName, int index, int pyType)
{
    debugPrint("runtime.c:setListItemType(listName: %s, index: %d, pyType: %d)\n", listName, index, pyType);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    node->pyType = pyType;
}

__attribute__((force_align_arg_pointer))
int getListItemType(char* listName, int index)
{
    debugPrint("runtime.c:getListItemType(listName: %s, index: %d)\n", listName, index);
    List* list = get(listMap, listName);
    Node* node = getItemAt(list, index);
    return node->pyType;
}

void printList(char* listName)
{
    debugPrint("runtime.c:printList(listName: %s)\n", listName);
    Node* head = (Node*) get(listMap, listName);
    printLinkedList(head);
}