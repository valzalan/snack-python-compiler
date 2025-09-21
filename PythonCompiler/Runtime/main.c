#include "map.h"
#include "runtime.h"

int main(void)
{
    startRuntime();

    List* list = createList("test");
    appendListItem_int("test", 5);
    appendListItem_int("test", 6);
    appendListItem_int("test", 7);

    int n0 = getListItem_int("test", 0);
    int n1 = getListItem_int("test", 1);
    int n2 = getListItem_int("test", 2);
    int n3 = getListItem_int("test", 3);
    int n4 = getListItem_int("test", -4);

    setListItem_int("test", 8, 0);
    setListItem_int("test", 9, 1);
    setListItem_int("test", 10, 2);

    setListItem_int("test", 99, -1);
    setListItem_int("test", 98, -2);
    setListItem_int("test", 97, -3);

    setListItem_int("test", 1, 3);
    setListItem_int("test", 1, -4);

    // testLinkedList();
    // testMap();
    return 0;
}