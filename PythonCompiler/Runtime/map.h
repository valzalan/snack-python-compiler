#ifndef MAP_H
#define MAP_H

#define MAX_SIZE 100 // Maximum number of elements in the map

typedef struct Map Map;

struct Map {
    int size; // Current number of elements in the map
    char keys[MAX_SIZE][100]; // Array to store the keys
    int values[MAX_SIZE]; // Array to store the values
};

int getIndex(const Map* map, char key[]);
void insert(Map* map, char key[], int value);
int get(Map* map, char key[]);
void printMap(Map* map);
void testMap();
#endif //MAP_H
