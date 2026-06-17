#include <stdlib.h>
#include <stdio.h>
#include "function.h"
#include "runtime.h"

Function* function_create(void* ptr, void* staticLink, bool isNative) {
    debugPrint("function_create(ptr: %p, staticLink: %p, isNative: %d)\n", ptr, staticLink, isNative);
    Function* function = malloc(sizeof(Function));
    function->base.type = FUNCTION;
    function->ptr = ptr;
    function->staticLink = staticLink;
    function->isNative = isNative;
    debugPrint("function: %p\n", function);
    return function;
}
