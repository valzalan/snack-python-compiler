#include <stdlib.h>
#include <stdint.h>

struct List {
    int capacity;
    int count;
    int64_t* ptr;
};

struct List* createList() {
    struct List* list = malloc(sizeof(struct List));
    list->count = 0;
    list->capacity = 10;
    list->ptr = malloc(list->capacity * sizeof(int64_t));
}

void add(struct List* list, int index, int64_t value) {
    list->ptr[index] = value;
}

int64_t get(struct List* list, int index) {
    return list->ptr[index];
}

// struct List declareNewList()
// {
//     struct List list;
//     list.capacity = 50;
//     list.count = 0;
//     list.ptr = (int*) malloc(50 * sizeof(int));
// }

int64_t* ctest()
{
    int64_t* arr = (int64_t*) malloc(3 * sizeof(int64_t));
    arr[0] = 5;
    arr[1] = 6;
    arr[2] = 7;
    return arr;
    // printf("ctest!");
}

