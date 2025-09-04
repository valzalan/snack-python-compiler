#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>

#include "linked_list.h"

#define DEBUG false
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

enum Type {
    INT,
    FLOAT,
    BOOL,
    STRING
  };

void startRuntime();
void stopRuntime();
List* createList(char* name);
void addListItem(char* listName, int value, int index);
int getListItem(char* listName, int index);
void printList(char* listName);

#endif //RUNTIME_H
