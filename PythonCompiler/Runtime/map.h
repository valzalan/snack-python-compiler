#ifndef MAP_H
#define MAP_H

#include "linked_list.h"

#define MAX_SIZE 100

typedef struct Map Map;

struct Map {
    int size;
    char keys[MAX_SIZE][100];
    List* values[MAX_SIZE];
};

int getIndex(Map* map, char key[]);
void insert(Map* map, char key[], List* list);
List* get(Map* map, char key[]);
void printMap(Map* map);
void testMap();
#endif //MAP_H
