single_line_list = [1, 2, 3]
single_line_call = foo(1, 2, 3)

list_across_lines = [1,
                     2,
                     3]

list_trailing_comma = [
    1,
    2,
    3,
]

call_across_lines = foo(a,
                        b,
                        c)

nested_call = outer(inner(x),
                    y)

dict_across_lines = {
    "a": 1,
    "b": 2,
}

tuple_across_lines = (1,
                      2,
                      3)

set_across_lines = {1,
                    2,
                    3}

mixed_nested = ({[1,
                  2]: (3, 4)})

ragged_indentation = [1,
        2,
                            3,
  4]

blank_line_inside = [1,

                     2]

comment_inside = [1,  # first
                  2]

comprehension = [n * 2
                 for n in range(10)
                 if n > 3]


def joined_params(a,
                  b,
                  c):
    result = a + b + c
    return result
