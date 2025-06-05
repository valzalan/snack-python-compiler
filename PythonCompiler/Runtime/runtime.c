#include "runtime.h"
#include "map.h"
#include <stdio.h>

// Nem tom de lehet kevés lesz az az egy év
// TODO: Figure out when and where this magic incantation is needed.
__attribute__((force_align_arg_pointer))
void startRuntime()
{
    printf("Runtime started.\n");
    testMap();
}