#ifndef RUNTIME_H
#define RUNTIME_H
#include "linked_list.h"

enum Type {
    INT,
    FLOAT,
    BOOL,
    STRING
  };

void startRuntime();
void stopRuntime();
Node* createList(char* name);
void addListItem(char* listName, int value);

#endif //RUNTIME_H
