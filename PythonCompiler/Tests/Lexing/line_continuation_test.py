simple_sum = 1 + \
    2

triple_chain = 1 + \
    2 + \
    3

no_indent_next = 1 + \
2

value_on_next_line = \
    42

comparison = 1 < 2 and \
    2 < 3

#TODO: This becomes a single string: "ab"
# string_concat = "a" \
#     "b"

redundant_in_brackets = [1, \
                         2]


def uses_continuation(a, b):
    total = a + \
        b
    return total


if 1 == 1 and \
   2 == 2:
    inside_block = True
