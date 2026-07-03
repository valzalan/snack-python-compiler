#ifndef COMPARISON_H
#define COMPARISON_H

//NOTE: Keep in sync with C# enum!
enum Comparison
{
    EQ,
    NOT_EQ,
    LT,
    LTE,
    GT,
    GTE,

    //TODO: Not real comparisons, should be desugared later?
    IN,
    NOT_IN,
    IS,
    IS_NOT,
};

#endif //COMPARISON_H
