#include "map.h"
#include "runtime.h"
#include <stdio.h>
#include <string.h>

// Function to get the index of a key in the keys array
int getIndex(Map* map, char key[])
{
    debugPrint("map.c:getIndex(key: %s)\n", key);
    for (int i = 0; i < map->size; i++) {
        if (strcmp(map->keys[i], key) == 0) {
            return i;
        }
    }
    return -1; // Key not found
}

// Function to insert a key-value pair into the map
void insert(Map* map, char key[], List* value)
{
    debugPrint("map.c:insert(key: %s)\n", key);
    int index = getIndex(map, key);
    if (index == -1) { // Key not found
        strcpy(map->keys[map->size], key);
        map->values[map->size] = value;
        map->size++;
    }
    else { // Key found
        map->values[index] = value;
    }
}

// Function to get the value of a key in the map
List* get(Map* map, char key[])
{
    debugPrint("map.c:get(key: %s)\n", key);
    int index = getIndex(map, key);
    if (index == -1) { // Key not found
        return NULL;
    }
    else { // Key found
        return map->values[index];
    }
}

// Function to print the map
void printMap(Map* map)
{
    printf("map.c:printMap\n");
    for (int i = 0; i < map->size; i++) {
        printf("%s: %p\n", map->keys[i], map->values[i]);
    }
}

void testMap()
{
    printf("map.c:testMap\n");
    // TODO:
    // List* list1 = createList("list1");
    // insertAtEnd(&list1, 2);
    // insertAtEnd(&list1, 3);
    //
    // List* list2 = createList("list2");
    // insertAtEnd(&list2, 5);
    // insertAtEnd(&list2, 6);
    //
    // printf("Printing list1:\n");
    // printLinkedList(list1);
    //
    // printf("Printing list2:\n");
    // printLinkedList(list2);
}