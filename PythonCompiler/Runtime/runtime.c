#include "runtime.h"
#include "map.h"
#include "linked_list.h"
#include <stdio.h>
#include <stdlib.h>

Map* listMap;

// NOTE: It seems like this attribute is needed for functions that are called directly from asm.
__attribute__((force_align_arg_pointer))
void startRuntime()
{
    debugPrint("runtime.c:startRuntime\n");
    debugPrint("Runtime started.\n");

    listMap = malloc(sizeof(Map));
    listMap->size = 0;

    // testLinkedList();
    // testMap();
}

__attribute__((force_align_arg_pointer))
void stopRuntime()
{
    debugPrint("runtime.c:stopRuntime\n");
    debugPrint("Stopping runtime.\n");

    //TODO: Free individual lists and their nodes
    free(listMap);
}

__attribute__((force_align_arg_pointer))
List* createList(char* name)
{
    debugPrint("runtime.c:createList(name: %s)\n", name);
    List* list = malloc(sizeof(List));
    list->head = NULL;
    list->size = 0;
    // printf("listMap: %d\n", listMap);
    // printf("listMap.size: %d\n", listMap->size);
    insert(listMap, name, list);
    // printf("listMap.size: %d\n", listMap->size);
    return list;
}

//TODO: Think about how these would be called from asm side, ideally should not care if the operation is an insert or set?

// TODO: Rename to setListItem?
__attribute__((force_align_arg_pointer))
void addListItem(char* listName, int value, int index)
{
    debugPrint("runtime.c:addListItem(listName: %s, value: %d, index: %d)\n", listName, value, index);
    List* list = get(listMap, listName);

    // setItemAt()
    //TODO:??
    insertAt(list, value, index);

    // insertAtEnd(&head, value);
}

__attribute__((force_align_arg_pointer))
int getListItem(char* listName, int index)
{
    debugPrint("runtime.c:getListItem(listName: %s, index: %d)\n", listName, index);
    List* list = get(listMap, listName);
    return getItemAt(list, index);
}

void printList(char* listName)
{
    debugPrint("runtime.c:printList(listName: %s)\n", listName);
    Node* head = (Node*) get(listMap, listName);
    printLinkedList(head);
}