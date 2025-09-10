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
   
    insert(listMap, name, list);
    return list;
}

//TODO: Think about how these would be called from asm side, ideally should not care if the operation is an insert or set? idk if this is true. not really. there is a distinction from python side too

__attribute__((force_align_arg_pointer))
void appendListItem(char* listName, int value)
{
    debugPrint("runtime.c:appendListItem(listName: %s, value: %d)\n", listName, value);
    List* list = get(listMap, listName);
    insertAtEnd(list, value);
}

__attribute__((force_align_arg_pointer))
void prependListItem(char* listName, int value)
{
    debugPrint("runtime.c:prependListItem(listName: %s, value: %d)\n", listName, value);
    List* list = get(listMap, listName);
    insertAtBeginning(list, value);
}

//TODO: insertListItemAt ?

__attribute__((force_align_arg_pointer))
void setListItem(char* listName, int value, int index)
{
    debugPrint("runtime.c:setListItem(listName: %s, value: %d, index: %d)\n", listName, value, index);
    List* list = get(listMap, listName);
    setItemAt(list, value, index);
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