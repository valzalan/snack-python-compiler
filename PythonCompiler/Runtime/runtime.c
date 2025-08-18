#include "runtime.h"
#include "map.h"
#include <stdio.h>
#include <stdlib.h>

#include "linked_list.h"

Map* listMap;

// TODO: Figure out when and where this magic incantation is needed.
__attribute__((force_align_arg_pointer))
void startRuntime()
{
    printf("Runtime started.\n");

    listMap = malloc(sizeof(Map));
    listMap->size = 0;

    // insert(listMap, "Geeks", INT);

    // testMap();
    // testLinkedList();
}

void stopRuntime()
{
    printf("Stopping runtime.\n");

    //TODO: Free individual lists and their nodes
    free(listMap);
}

Node* createList(char* name)
{
    printf("createList\n");
    printf("name: %s\n", name);
    Node* head = createNode(0);
    insert(listMap, name, head);
}

void addListItem(char* listName, int value)
{
    printf("addListItem\n");
    printf("listName: %s\n", listName);
    printf("value: %d\n", value);
    Node* head = (Node*) get(listMap, listName);
    insertAtEnd(&head, value);
}