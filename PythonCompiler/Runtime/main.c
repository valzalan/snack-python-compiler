#include "map.h"
#include "runtime.h"

int main(void)
{
    startRuntime();

    List* list = createList("test");
    appendListItem("test", 5);
    appendListItem("test", 6);
    appendListItem("test", 7);

    int n0 = getListItem("test", 0);
    int n1 = getListItem("test", 1);
    int n2 = getListItem("test", 2);

    int n3 = getListItem("test", 3);
    int n4 = getListItem("test", -4);

    setListItem("test", 8, 0);
    setListItem("test", 9, 1);
    setListItem("test", 10, 2);

    setListItem("test", 99, -1);
    setListItem("test", 98, -2);
    setListItem("test", 97, -3);

    setListItem("test", 1, 3);
    setListItem("test", 1, -4);

    // testLinkedList();
    // testMap();
    return 0;
}