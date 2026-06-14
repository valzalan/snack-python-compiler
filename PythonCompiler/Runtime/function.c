#include <stdlib.h>
#include <stdio.h>
#include "function.h"
#include "runtime.h"

Function* function_create(void* ptr, void* staticLink) {
    debugPrint("function_create(staticLink: %p)\n", staticLink);
    Function* function = malloc(sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->staticLink = staticLink;
    debugPrint("function: %p\n", function);
    return function;
}
