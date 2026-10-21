#include <stdio.h>
#include <stdlib.h>
#include "map.h"
#include "runtime.h"

int getIndex(Map* map, int key) {
    for (int i = 0; i < map->size; i++) {
        if (map->keys[i] == key) {
            return i;
        }
    }
    return -1;
}

void insert(Map* map, int key, PyObject* value) {
    int index = getIndex(map, key);
    if (index == -1) {
        map->keys[map->size] = key;
        map->values[map->size] = value;
        map->size++;
    }
    else {
        map->values[index] = value;
    }
}

PyObject* get(Map* map, int key) {
    int index = getIndex(map, key);
    if (index == -1) {
        debugPrint("Key not found\n");
        return NULL;
    }
    return map->values[index];
}

void freeMap(Map* map) {
    for (int i = 0; i < map->size; i++) {
        free(map->values[i]);
    }
    free(map);
}

void printMap(Map* map) {
    printf("map.c:printMap\n");
    for (int i = 0; i < map->size; i++) {
        printf("%d: %p\n", map->keys[i], map->values[i]);
    }
}

void testMap() {
    printf("map.c:testMap\n");
    Map* map = malloc(sizeof(Map));
    map->size = 0;
    printf("Printing map:\n");
    printMap(map);

    freeMap(map);
}