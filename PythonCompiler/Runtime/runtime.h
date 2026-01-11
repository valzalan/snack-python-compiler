#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>

#include "linked_list.h"

#define DEBUG false
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

enum PyType {
    INT,    // 0
    FLOAT,  // 1
    BOOL,   // 2
    STRING  // 3
};

//TODO:?
struct PyVar
{
    enum PyType Type;
    void* Value;
};

void startRuntime();
void stopRuntime();
List* createList(char* name);

void appendListItem_int(char* listName, int value);
void appendListItem_float(char* listName, float value);
void appendListItem_bool(char* listName, int value);

void setListItem_int(char* listName, int value, int index);
void setListItem_float(char* listName, float value, int index);
void setListItem_bool(char* listName, int value, int index);

int getListItem_int(char* listName, int index);
float getListItem_float(char* listName, int index);
int getListItem_bool(char* listName, int index);
void* getListItem_unknown(char* listName, int index);

void setListItemType(char* listName, int index, int pyType);
int getListItemType(char* listName, int index);

void printList(char* listName);

#endif //RUNTIME_H
