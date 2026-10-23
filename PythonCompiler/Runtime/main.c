#include <stdarg.h>
#include "runtime.h"
#include <stdlib.h>
#include "util.h"
#include "modules/builtins.h"
#include "objects/iterator.h"
#include "objects/int.h"
#include "objects/zip.h"

PyList* createIntList(int size, ...) {
    PyList* list = malloc(sizeof(PyList));
    // list->base.base.typeTag = LIST;
    list->base.base.type = listType;
    list->size = size;
    list->base.next = list_next;
    list->head = malloc(sizeof(PyObject*) * size);
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        int item = va_arg(args, int);
        list->head[i] = int_newFrom(item);
    }
    va_end(args);
    return list;
}

PyList* testSlice(PyList* list, int start, int end, int step)
{
    PyObject* startObj = int_newFrom(start);
    PyObject* endObj = int_newFrom(end);
    PyObject* stepObj = int_newFrom(step);
    PySlice* slice = slice_create(3, startObj, endObj, stepObj);
    return list_slice(list, slice);
}

int main(void)
{
    startRuntime();

    // Range* range = callPyObject(rangeType, list_create(1, int_newFrom(5)), 0);
    // PyList* list = callPyObject(listType, list_create(1, range), 0);
    

    // PyString* funcName = str_create("range");
    // Signature* rangeSig = signature_create(list_create(3, 0, 0, pyObject_create_int(1)), 3, 0, 0, 0, 0, 0);
    // Function* func = function_create(funcName, builtins_range, rangeSig, NULL);
    // func->isBuiltin = true;
    //
    // Range* range = callFunction(func, 1, allocate_ptr_array(1, pyObject_create_int(1)), dict_create(0));


    // PyString* hi = str_create("hi");
    // PyString* hello = str_create("hello");

    // PyObject* res = str_startsWith(hi, hello, noneObject, noneObject);


    // PyString* str = str_create("hello");
    // PyTuple* tuple = tuple_create(2, str_create("asd"), str_create("he"));

    // str_startsWith(str, tuple, noneObject, noneObject);

    // print("hello".startswith(("asd", "he", "lol")))


    // PyString* str = str_create("café");
    // PyObject* x = len(str);
    // int n = x->intValue;

    // PyList* list = createIntList(5, 1,2,3,4,5);
// # 14. [::-1]
// # [5, 4, 3, 2, 1]
// # 15. [5:0:-1]
// # [5, 4, 3, 2]

    // PyList* l1 = testSlice(list, 5, 0, -1);
    // printPyObject((PyObject*) l1, false);
    // PyList* l2 = list_slice(list, noneObject, noneObject, pyObject_create_int(-1));
    // printPyObject((PyObject*) l2, false);

    // rs = range(1,6)
    // print(rs[1:4])
    // Range* range = range_create(2, pyObject_create_int(1), pyObject_create_int(6));
    // PySlice* slice = slice_create(3, pyObject_create_int(1), pyObject_create_int(4), noneObject);
    // Range* r1 = range_slice(range, slice);

    // PyObject* n1 = pyObject_create_float(1.0);
    // PyObject* n2 = pyObject_create_float(1.2);
    // PyObject* n3 = pyObject_create_float(-0.0);
    // PyObject* n4 = pyObject_create_float(0.0);
    // PyObject* n5 = pyObject_create_bool(true);
    // PyObject* n6 = pyObject_create_int(1);
    //
    // uint64_t r1 = pyObject_hash(n1);
    // uint64_t r2 = pyObject_hash(n2);
    // uint64_t r3 = pyObject_hash(n3);
    // uint64_t r4 = pyObject_hash(n4);
    // uint64_t r5 = pyObject_hash(n5);
    // uint64_t r6 = pyObject_hash(n6);

    // PySet* set = set_create(3, pyObject_create_int(1), pyObject_create_int(2), pyObject_create_int(3));
    // set_add(set, pyObject_create_int(4));
    // set_add(set, pyObject_create_int(5));
    // set_add(set, pyObject_create_int(6));
    // set_add(set, pyObject_create_int(7));
    // set_add(set, pyObject_create_int(8));
    // set_add(set, pyObject_create_int(9));
    // set_add(set, pyObject_create_int(10));
    // set_add(set, pyObject_create_int(11));
    // set_add(set, pyObject_create_int(12));
    // set_add(set, pyObject_create_int(13));
    // set_add(set, pyObject_create_int(14));

    // set_print(set);
    // PyList* list1 = list(0);
    // PyObject* n = pyObject_create_int(1);
    // list_append(list1, n);
    // PyList* list1 = createIntList(3, 1, 2, 3,4);

    // PyObject* x = all(list1);

    // list_print(list1);
    // printf("\n");
    //
    // PyList* list2 = createIntList(3, 4, 5, 6);
    // list_print(list2);
    // printf("\n");
    //
    // Iterator* res = zip(2, list1, list2);
    // iterator_print(res);
    // printf("\n");

    stopRuntime();
    return 0;
}