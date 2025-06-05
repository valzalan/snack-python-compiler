#include "map.h"
#include "runtime.h"
#include <stdio.h>
#include <string.h>

// Function to get the index of a key in the keys array
int getIndex(const Map* map, char key[])
{
    for (int i = 0; i < map->size; i++) {
        if (strcmp(map->keys[i], key) == 0) {
            return i;
        }
    }
    return -1; // Key not found
}

// Function to insert a key-value pair into the map
void insert(Map* map, char key[], int value)
{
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
int get(Map* map, char key[])
{
    int index = getIndex(map, key);
    if (index == -1) { // Key not found
        return -1;
    }
    else { // Key found
        return map->values[index];
    }
}

// Function to print the map
void printMap(Map* map)
{
    for (int i = 0; i < map->size; i++) {
        printf("%s: %d\n", map->keys[i], map->values[i]);
    }
}

void testMap()
{
    Map map;
    map.size = 0;

    insert(&map, "Geeks", INT);
    insert(&map, "GFG", FLOAT);
    insert(&map, "GeeksforGeeks", STRING);

    printf("Value of complete Map: \n");
    printMap(&map);

    printf("\nValue of apple: %d\n", get(&map, "GFG"));
    printf("Index of GeeksforGeeks: %d\n",
           getIndex(&map, "GeeksforGeeks"));
}