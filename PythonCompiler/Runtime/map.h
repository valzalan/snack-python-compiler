#ifndef MAP_H
#define MAP_H

#include "objects/object.h"

#define MAX_SIZE 100

typedef struct Map {
    int size;
    int keys[MAX_SIZE];
    PyObject* values[MAX_SIZE];
} Map;

int getIndex(Map* map, int key);
void insert(Map* map, int key, PyObject* obj);
PyObject* get(Map* map, int key);
void printMap(Map* map);
void testMap();

#endif //MAP_H
