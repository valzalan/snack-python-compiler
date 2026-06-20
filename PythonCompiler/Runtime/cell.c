#include <stdlib.h>
#include "cell.h"

Cell* cell_create(PyObject* value)
{
    Cell* cell = malloc(sizeof(Cell));
    cell->value = value;
    return cell;
}
