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
    //TODO: What should this be called? Object?
    INSTANCE,
    SUPER,
    ITERATOR,
    ZIP,

    METHOD,
    FUNCTION,
    OBJECT,
};

#endif // PYTYPE_H
