#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>

#include "linked_list.h"

#define DEBUG false
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

enum PyType {
    INT,
    FLOAT,
    BOOL,
    STRING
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
void appendListItem(char* listName, int value);
void prependListItem(char* listName, int value);
void setListItem(char* listName, int value, int index);
int getListItem(char* listName, int index);
void printList(char* listName);

#endif //RUNTIME_H
