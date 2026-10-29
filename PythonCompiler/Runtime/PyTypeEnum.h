#ifndef PYTYPE_H
#define PYTYPE_H

enum PyTypeEnum {
    NONE,

    INT,
    FLOAT,
    BOOL,
    STRING,

    LIST,
    TUPLE,
    DICT,
    SET,
    RANGE,
    SLICE,

    MODULE,
    TYPE,
    SUPER,
    ITERATOR,
    ZIP,

    METHOD,
    FUNCTION,
    OBJECT,
};

#endif // PYTYPE_H
