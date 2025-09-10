#include "map.h"
#include "runtime.h"

int main(void)
{
    startRuntime();

    List* list = createList("test");
    addListItem("test", 5, 0);
    addListItem("test", 6, 1);
    addListItem("test", 7, 2);

    int n0 = getListItem("test", 0);
    int n1 = getListItem("test", 1);
    int n2 = getListItem("test", 2);

    // testLinkedList();
    // testMap();
    return 0;
}