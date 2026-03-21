#include "map.h"
#include "runtime.h"
#include <stdio.h>
#include <stdlib.h>

int getIndex(Map* map, int key) {
    // debugPrint("map.c:getIndex(key: %d)\n", key);
    for (int i = 0; i < map->size; i++) {
        if (map->keys[i] == key) {
            return i;
        }
    }
    return -1;
}

void insert(Map* map, int key, PyObject* value) {
    // debugPrint("map.c:insert(key: %d)\n", key);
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
    // debugPrint("map.c:get(key: %d)\n", key);
    int index = getIndex(map, key);
    if (index == -1) {
        debugPrint("Key not found\n");
        return NULL;
    }
    else {
        return map->values[index];
    }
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

    PyObject* obj1 = malloc(sizeof(PyObject));
    obj1->intValue = 10;
    insert(map, 1, obj1);

    PyObject* obj2 = malloc(sizeof(PyObject));
    obj2->intValue = 11;
    insert(map, 2, obj2);

    PyObject* obj3 = malloc(sizeof(PyObject));
    obj3->intValue = 12;
    insert(map, 3, obj3);

    printf("Printing map:\n");
    printMap(map);

    freeMap(map);
}