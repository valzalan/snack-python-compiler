#ifndef LINKED_LIST_H
#define LINKED_LIST_H

typedef struct Node {
    int PyType;
    int intData;
    float floatData;
    // void* nonPrimitiveData?
    struct Node* next;
    struct Node* prev;
} Node;

typedef struct List
{
    int size;
    Node* head;
} List;

Node* createNode(int intData, float floatData);
Node* getItemAt(List* list, int index);

void insertAtBeginning(List* list, Node* newNode);
void insertAtEnd(List* list, Node* newNode);
void insertAt(List* list, Node* newNode, int index);

void deleteAtBeginning(List* list);
void deleteAtEnd(List* list);
void deleteAt(List* list, int index);

void printLinkedList(Node* head);
void testLinkedList();

#endif //LINKED_LIST_H
