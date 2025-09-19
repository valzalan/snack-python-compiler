#include "linked_list.h"
#include <stdio.h>
#include <stdlib.h>

#include "runtime.h"

// TODO: use type enum and void pointers for data? Use struct with type enum AND void pointer?
// Would void pointers work? why wouldnt it

Node* createNode(int data)
{
    debugPrint("linked_list.c:createNode(data: %d)\n", data);
    Node* newNode = malloc(sizeof(Node));
    newNode->data = data;
    newNode->next = NULL;
    newNode->prev = NULL;
    return newNode;
}

int getItemAt(List* list, int index)
{
    debugPrint("linked_list.c:getItemAt(index: %d)\n", index);

    if (index < 0) {
        index = list->size + index;
    }

    if (index >= list->size || index < 0)
    {
        printf("Index is out of bounds.\n");
        //TODO: Call some kind of exception handler instead of return.
        return 0;
    }

    Node** head = &list->head;
    Node* temp = *head;

    if (index == 0) return temp->data;
    
    for (int i = 0; temp != NULL && i < index; i++) {
        temp = temp->next;
    }
    
    if (temp == NULL) {
        //TODO: Call some kind of exception handler
        printf("Position greater than the number of nodes.\n");
        return 0;
    }
    
    return temp->data;
}

void insertAtBeginning(List* list, int data)
{
    debugPrint("linked_list.c:insertAtBeginning(data: %d)\n", data);
    Node** head = &list->head;

    Node* newNode = createNode(data);

    if (*head == NULL) {
        *head = newNode;
        list->size++;
        return;
    }
    newNode->next = *head;
    (*head)->prev = newNode;
    *head = newNode;
    list->size++;
}

void insertAtEnd(List* list, int data)
{
    debugPrint("linked_list.c:insertAtEnd(data: %d)\n", data);
    Node** head = &list->head;

    Node* newNode = createNode(data);

    if (*head == NULL) {
        *head = newNode;
        list->size++;
        return;
    }

    Node* temp = *head;
    while (temp->next != NULL) {
        temp = temp->next;
    }
    temp->next = newNode;
    newNode->prev = temp;
    list->size++;
}

void setItemAt(List* list, int data, int index)
{
    debugPrint("linked_list.c:setItemAt(data: %d, index: %d)\n", data, index);

    if (index < 0) {
        index = list->size + index;
    }

    if (index >= list->size || index < 0)
    {
        printf("Index is out of bounds.\n");
        return;
    }

    Node** head = &list->head;

    if (index == 0) {
        (*head)->data = data;
        return;
    }

    Node* temp = *head;
    for (int i = 0; temp != NULL && i < index; i++) {
        temp = temp->next;
    }

    temp->data = data;
}

void insertAt(List* list, int data, int index)
{
    debugPrint("linked_list.c:insertAt(data: %d, index: %d)\n", data, index);
    Node** head = &list->head;

    if (index < 0) {
        //TODO:
        return;
    }

    if (index == 0) {
        insertAtBeginning(list, data);
        return;
    }

    Node* newNode = createNode(data);
    Node* temp = *head;
    for (int i = 0; temp != NULL && i < index - 1; i++) {
        temp = temp->next;
    }
    if (temp == NULL) {
        printf("Position greater than the number of nodes.\n");
        return;
    }
    newNode->next = temp->next;
    newNode->prev = temp;
    if (temp->next != NULL) {
        temp->next->prev = newNode;
    }
    temp->next = newNode;
    list->size++;
}

void deleteAtBeginning(List* list)
{
    debugPrint("linked_list.c:deleteAtBeginning\n");
    Node** head = &list->head;
    if (*head == NULL) {
        printf("The list is already empty.\n");
        return;
    }
    Node* temp = *head;
    *head = (*head)->next;
    if (*head != NULL) {
        (*head)->prev = NULL;
    }
    free(temp);
    list->size--;
}

void deleteAtEnd(List* list)
{
    debugPrint("linked_list.c:deleteAtEnd\n");
    Node** head = &list->head;
    if (*head == NULL) {
        printf("The list is already empty.\n");
        return;
    }

    Node* temp = *head;
    if (temp->next == NULL) {
        *head = NULL;
        free(temp);
        return;
    }
    while (temp->next != NULL) {
        temp = temp->next;
    }
    temp->prev->next = NULL;
    free(temp);
    list->size--;
}

void deleteAt(List* list, int index)
{
    debugPrint("linked_list.c:deleteAt(index: %d)\n", index);
    Node** head = &list->head;
    if (*head == NULL) {
        printf("The list is already empty.\n");
        return;
    }
    Node* temp = *head;
    if (index == 0) {
        deleteAtBeginning(list);
        return;
    }
    for (int i = 1; temp != NULL && i < index; i++) {
        temp = temp->next;
    }
    if (temp == NULL) {
        printf("Position is greater than the number of nodes.\n");
        return;
    }
    if (temp->next != NULL) {
        temp->next->prev = temp->prev;
    }
    if (temp->prev != NULL) {
        temp->prev->next = temp->next;
    }
    free(temp);
    list->size--;
}

void printLinkedList(Node* head)
{
    printf("linked_list.c:printList\n");
    Node* temp = head;
    while (temp != NULL) {
        printf("%d ", temp->data);
        temp = temp->next;
    }
    printf("\n");
}

void testLinkedList()
{
    printf("linked_list.c:testLinkedList\n");
    // TODO:
    // Node* head = NULL;
    //
    // int n1 = 10;
    // insertAtEnd(&head, 10);
    // int n2 = 20;
    // insertAtEnd(&head, 20);
    // int n3 = 5;
    // insertAtBeginning(&head, 5);
    // int n4 = 15;
    // insertAt(&head, 15, 2); // List: 5 15 10 20
    //
    // printf("After Insertions:\n");
    // printLinkedList(head);
    //
    // deleteAtBeginning(&head); // List: 15 10 20
    // deleteAtEnd(&head); // List: 15 10
    // deleteAt(&head, 2); // List: 15
    //
    // printf("After Deletions:\n");
    // printLinkedList(head);

    //TODO test getItemAt!
}