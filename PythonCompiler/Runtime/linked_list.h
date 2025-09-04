#ifndef LINKED_LIST_H
#define LINKED_LIST_H

typedef struct Node {
    int data;
    struct Node* next;
    struct Node* prev;
} Node;

typedef struct List
{
    int size;
    Node* head;
} List;

Node* createNode(int data);
int getItemAt(List* list, int index);
void insertAtBeginning(List* list, int data);
void insertAtEnd(List* list, int data);
void setItemAt(List* list, int data, int index);
void insertAt(List* list, int data, int index);
void deleteAtBeginning(List* list);
void deleteAtEnd(List* list);
void deleteAt(List* list, int index);
void printLinkedList(Node* head);
void testLinkedList();

#endif //LINKED_LIST_H
