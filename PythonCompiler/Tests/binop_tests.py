print("----- int + int -----")
print(0 + 0)                            # 0
print(1 + 0)                            # 1
print(0 + 1)                            # 1
print(-1 + 1)                           # 0
print(1 + -1)                           # 0
print(-5 + -5)                          # -10
print(100 + 250)                        # 350
print(123456789 + 987654321)            # 1111111110
print(7 + 8 + 9)                        # 24

print("----- int + bool / bool + int -----")
print(1 + True)                         # 2
print(1 + False)                        # 1
print(True + 1)                         # 2
print(False + 1)                        # 1
print(True + True)                      # 2
print(True + False)                     # 1
print(False + True)                     # 1
print(False + False)                    # 0
print(0 + False)                        # 0
print(False + 0)                        # 0

print("----- int + float / float + int -----")
print(1 + 0.5)                          # 1.500000
print(0 + 1.5)                          # 1.500000
print(-1 + 1.5)                         # 0.500000
print(2 + 1.0)                          # 3.000000
print(1.5 + 2)                          # 3.500000
print(2.5 + 1)                          # 3.500000
print(1 + 1.1)                          # 2.100000
print(1.1 + 1)                          # 2.100000

print("----- float + float -----")
print(1.5 + 1.5)                        # 3.000000
print(0.5 + 0.5)                        # 1.000000
print(-1.5 + 1.5)                       # 0.000000
print(2.5 + 2.5)                        # 5.000000

print("----- float + bool / bool + float -----")
print(1.5 + True)                       # 2.500000
print(True + 1.5)                       # 2.500000
print(1.5 + False)                      # 1.500000
print(False + 1.5)                      # 1.500000

print("----- mixed numeric (chained) -----")
print(1 + 2 + 3.5)                      # 6.500000
print(True + 1 + 0.5)                   # 2.500000
print(1.5 + True + False)               # 2.500000

print("----- str + str -----")
print("a" + "b")                        # ab
print("" + "")                          # (empty line)
print("hello " + "world")               # hello world
print("spam" + "spam")                  # spamspam
print("café" + "😀")                    # café😀

print("----- list + list -----")
print([1, 2] + [3, 4])                  # [1, 2, 3, 4]
print([] + [])                          # []
print([1] + [2, 3])                     # [1, 2, 3]
print(["a"] + ["b"])                    # ['a', 'b']
print([[1]] + [[2]])                    # [[1], [2]]

print("----- tuple + tuple -----")
print((1, 2) + (3, 4))                  # (1, 2, 3, 4)
print(() + ())                          # ()
print(tuple([1]) + tuple([2]))          # (1, 2)

print("----- int - int -----")
print(0 - 0)                            # 0
print(1 - 0)                            # 1
print(0 - 1)                            # -1
print(5 - 3)                            # 2
print(3 - 5)                            # -2
print(-1 - 1)                           # -2
print(1 - -1)                           # 2
print(-5 - -5)                          # 0
print(100 - 250)                        # -150
print(123456789 - 987654321)            # -864197532

print("----- int - bool / bool - int / bool - bool -----")
print(1 - True)                         # 0
print(True - 1)                         # 0
print(1 - False)                        # 1
print(False - 1)                        # -1
print(True - True)                      # 0
print(True - False)                     # 1
print(False - True)                     # -1
print(False - False)                    # 0
print(0 - False)                        # 0
print(False - 0)                        # 0

print("----- int - float / float - int -----")
print(1 - 0.5)                          # 0.500000
print(0 - 1.5)                          # -1.500000
print(1 - 1.5)                          # -0.500000
print(1.5 - 1)                          # 0.500000
print(2 - 1.0)                          # 1.000000
print(2.5 - 1)                          # 1.500000
print(-1 - 1.5)                         # -2.500000

print("----- float - float -----")
print(1.5 - 1.5)                        # 0.000000
print(0.5 - 1.5)                        # -1.000000
print(5.5 - 2.5)                        # 3.000000
print(2.5 - 2.5)                        # 0.000000

print("----- float - bool / bool - float -----")
print(1.5 - True)                       # 0.500000
print(True - 1.5)                       # -0.500000
print(1.5 - False)                      # 1.500000
print(False - 1.5)                      # -1.500000

print("----- mixed numeric (chained) -----")
print(10 - 3 - 2)                       # 5
print(1 - 2 - 3.5)                      # -4.500000
print(10.5 - 2 - 3)                     # 5.500000
print(True - 1 - 0.5)                   # -0.500000

print("---- multiply left operand: int ----")
print(2 * 2)                            # 4
print(2 * 1.5)                          # 3.000000
print(2 * True)                         # 2
print(2 * "ab")                         # abab
print(2 * [1, 2])                       # [1, 2, 1, 2]
print(2 * (1, 2))                       # (1, 2, 1, 2)

print("---- multiply left operand: float ----")
print(1.5 * 2)                          # 3.000000
print(1.5 * 1.5)                        # 2.250000
print(1.5 * True)                       # 1.500000
# print(1.5 * "ab")                     # TypeError ✗
# print(1.5 * [1, 2])                   # TypeError ✗
# print(1.5 * (1, 2))                   # TypeError ✗

print("---- multiply left operand: bool ----")
print(True * 2)                         # 2
print(True * 1.5)                       # 1.500000
print(True * True)                      # 1
print(True * "ab")                      # ab
print(True * [1, 2])                    # [1, 2]
print(True * (1, 2))                    # (1, 2)

print("---- multiply left operand: str ----")
print("ab" * 2)                         # abab
# print("ab" * 1.5)                     # TypeError ✗
print("ab" * True)                      # ab
# print("ab" * "ab")                    # TypeError ✗
# print("ab" * [1, 2])                  # TypeError ✗
# print("ab" * (1, 2))                  # TypeError ✗

print("---- multiply left operand: list ----")
print([1, 2] * 2)                       # [1, 2, 1, 2]
# print([1, 2] * 1.5)                   # TypeError ✗
print([1, 2] * True)                    # [1, 2]
# print([1, 2] * "ab")                  # TypeError ✗
# print([1, 2] * [1, 2])                # TypeError ✗
# print([1, 2] * (1, 2))                # TypeError ✗

print("---- multiply left operand: tuple ----")
print((1, 2) * 2)                       # (1, 2, 1, 2)
# print((1, 2) * 1.5)                   # TypeError ✗
print((1, 2) * True)                    # (1, 2)
# print((1, 2) * "ab")                  # TypeError ✗
# print((1, 2) * [1, 2])                # TypeError ✗
# print((1, 2) * (1, 2))                # TypeError ✗

# TODO: Do these even make any sense here? Might delete
print("---- False multiplier edge cases (bool as 0) ----")
print(2 * False)                        # 0
print(False * 2)                        # 0
print(1.5 * False)                      # 0.000000
print(False * 1.5)                      # 0.000000
print(len("ab" * False))                # 0
print(len(False * "ab"))                # 0
print(len([1, 2] * False))              # 0
print(len(False * [1, 2]))              # 0

print("----- int / int -----")
print(4 / 2)                            # 2.000000
print(5 / 2)                            # 2.500000
print(1 / 2)                            # 0.500000
print(1 / 1)                            # 1.000000
print(0 / 5)                            # 0.000000
print(7 / 2)                            # 3.500000
print(10 / 3)                           # 3.333333
print(-6 / 3)                           # -2.000000
print(6 / -3)                           # -2.000000
print(-6 / -3)                          # 2.000000
print(-10 / 3)                          # -3.333333

print("----- int / bool / bool / int / bool / bool -----")
print(2 / True)                         # 2.000000
print(True / 2)                         # 0.500000
print(False / 2)                        # 0.000000
print(True / True)                      # 1.000000
print(False / True)                     # 0.000000
print(1 / True)                         # 1.000000
print(True / 1)                         # 1.000000

print("----- int / float / float / int -----")
print(1 / 0.5)                          # 2.000000
print(0.5 / 1)                          # 0.500000
print(2 / 1.5)                          # 1.333333
print(1.5 / 2)                          # 0.750000
print(2 / 1.0)                          # 2.000000
print(1.0 / 2)                          # 0.500000
print(-1 / 2.0)                         # -0.500000

print("----- float / float -----")
print(1.5 / 1.5)                        # 1.000000
print(0.5 / 0.5)                        # 1.000000
print(2.5 / 0.5)                        # 5.000000
print(0.5 / 1.5)                        # 0.333333
print(-1.5 / 1.5)                       # -1.000000

print("----- float / bool / bool / float -----")
print(1.5 / True)                       # 1.500000
print(True / 1.5)                       # 0.666667
print(False / 1.5)                      # 0.000000

print("----- mixed numeric (chained) -----")
print(8 / 2 / 2)                        # 2.000000
print(1 / 2 / 2)                        # 0.250000
print(10 / 4 / 2.5)                     # 1.000000

print("----- int // int (non-negative) -----")
print(7 // 3)                            # 2
print(7 // 2)                            # 3
print(8 // 2)                            # 4
print(5 // 2)                            # 2
print(1 // 2)                            # 0
print(0 // 5)                            # 0
print(6 // 3)                            # 2

print("----- int // int (negative) -----")
print(-7 // 3)                           # -3
print(7 // -3)                           # -3
print(-7 // -3)                          # 2
print(-8 // 3)                           # -3
print(8 // -3)                           # -3
print(-1 // 2)                           # -1
print(1 // -2)                           # -1
print(-10 // 3)                          # -4
print(10 // -3)                          # -4

print("----- int // bool / bool // int / bool // bool -----")
print(7 // True)                         # 7
print(True // 2)                         # 0
print(True // True)                      # 1
print(False // True)                     # 0
print(False // 2)                        # 0
print(2 // True)                         # 2
print(5 // True)                         # 5
print(-7 // True)                        # -7
print(True // -2)                        # -1

print("----- int // float / float // int -----")
print(7 // 2.0)                          # 3.000000
print(7.0 // 2)                          # 3.000000
print(5 // 2.0)                          # 2.000000
print(1 // 2.0)                          # 0.000000
print(-7 // 2.0)                         # -4.000000
print(7 // -2.0)                         # -4.000000
print(-7.0 // 2)                         # -4.000000
print(7.5 // 2)                          # 3.000000
print(7 // 0.5)                          # 14.000000

print("----- float // float -----")
print(7.5 // 2.0)                        # 3.000000
print(8.0 // 2.0)                        # 4.000000
print(1.5 // 0.5)                        # 3.000000
print(0.5 // 1.5)                        # 0.000000
print(-1.5 // 1.5)                       # -1.000000
print(2.5 // 0.5)                        # 5.000000

print("----- float // bool / bool // float -----")
print(7.5 // True)                       # 7.000000
print(True // 2.0)                       # 0.000000
print(False // 1.5)                      # 0.000000
print(1.5 // True)                       # 1.000000
print(True // 0.5)                       # 2.000000

print("----- float precision traps -----")
print(1.0 // 0.1)                        # 9.000000
print(2.0 // 0.1)                        # 19.000000

print("----- float // signed zero -----")
print(-0.0 // 2.0)                            # -0.000000
print(0.0 // -2.0)                            # -0.000000
print(-0.0 // -2.0)                           # 0.000000
print(0.0 // 2.0)                             # 0.000000

print("----- // chained -----")
print(20 // 3 // 2)                      # 3
print(20 // 3 // 2.0)                    # 3.000000
print(100 // 10 // 2)                    # 5

print("----- int % int (non-negative) -----")
print(7 % 3)                             # 1
print(7 % 2)                             # 1
print(8 % 2)                             # 0
print(5 % 2)                             # 1
print(1 % 2)                             # 1
print(0 % 5)                             # 0
print(6 % 3)                             # 0

print("----- int % int (negative) -----")
print(-7 % 3)                            # 2
print(7 % -3)                            # -2
print(-7 % -3)                           # -1
print(-8 % 3)                            # 1
print(8 % -3)                            # -1
print(-1 % 2)                            # 1
print(1 % -2)                            # -1
print(-10 % 3)                           # 2
print(10 % -3)                           # -2

print("----- int % bool / bool % int / bool % bool -----")
print(7 % True)                          # 0
print(True % 2)                          # 1
print(True % True)                       # 0
print(False % True)                      # 0
print(False % 2)                         # 0
print(2 % True)                          # 0
print(5 % True)                          # 0
print(-7 % True)                         # 0
print(True % -2)                         # -1

print("----- int % float / float % int -----")
print(7 % 2.0)                           # 1.000000
print(7.0 % 2)                           # 1.000000
print(5 % 2.0)                           # 1.000000
print(1 % 2.0)                           # 1.000000
print(-7 % 2.0)                          # 1.000000
print(7 % -2.0)                          # -1.000000
print(-7.0 % 2)                          # 1.000000
print(7.5 % 2)                           # 1.500000
print(7 % 0.5)                           # 0.000000

print("----- float % float -----")
print(7.5 % 2.0)                         # 1.500000
print(8.0 % 2.0)                         # 0.000000
print(1.5 % 0.5)                         # 0.000000
print(0.5 % 1.5)                         # 0.500000
print(2.5 % 0.5)                         # 0.000000

print("----- float % bool / bool % float -----")
print(7.5 % True)                        # 0.500000
print(True % 2.0)                        # 1.000000
print(False % 1.5)                       # 0.000000
print(1.5 % True)                        # 0.500000
print(True % 0.5)                        # 0.000000

print("----- float % signed zero -----")
print(0.0 % -2.0)                        # -0.000000
print(-0.0 % 2.0)                        # 0.000000
print(-0.0 % -2.0)                       # -0.000000
print(0.0 % 2.0)                         # 0.000000

print("----- % chained -----")
print(20 % 3 % 2)                        # 0
print(10 % 4 % 3)                        # 2
print(7.5 % 2.0 % 2.0)                   # 1.500000

print("----- int ** int (non-negative exponent) -----")
print(2 ** 3)                            # 8
print(2 ** 10)                           # 1024
print(3 ** 4)                            # 81
print(10 ** 2)                           # 100
print(5 ** 3)                            # 125
print(7 ** 0)                            # 1
print(1 ** 100)                          # 1
print(2 ** 62)                           # 4611686018427387904

print("----- int ** int (negative exponent -> float) -----")
print(2 ** -1)                           # 0.500000
print(2 ** -2)                           # 0.250000
print(10 ** -1)                          # 0.100000
print(8 ** -1)                           # 0.125000
print(5 ** -2)                           # 0.040000

print("----- int ** bool / bool ** int / bool ** bool -----")
print(2 ** True)                       # 2
print(2 ** False)                      # 1
print(True ** 2)                       # 1
print(True ** True)                    # 1
print(True ** False)                   # 1
print(False ** 2)                      # 0
print(False ** True)                   # 0
print(False ** False)                  # 1
print(0 ** False)                      # 1
print(3 ** True)                       # 3

print("----- int ** float / float ** int -----")
print(2 ** 1.5)                          # 2.828427
print(2 ** 3.0)                          # 8.000000
print(9 ** 0.5)                          # 3.000000
print(2.0 ** 3)                          # 8.000000
print(2.5 ** 2)                          # 6.250000
print(4 ** 0.5)                          # 2.000000
print(16 ** 0.5)                         # 4.000000

print("----- float ** float -----")
print(2.5 ** 2.0)                        # 6.250000
print(1.5 ** 2.0)                        # 2.250000
print(4.0 ** 0.5)                        # 2.000000
print(0.5 ** 2.0)                        # 0.250000
print(2.0 ** -1.0)                       # 0.500000

print("----- float ** bool / bool ** float -----")
print(2.5 ** True)                     # 2.500000
print(2.5 ** False)                    # 1.000000
print(True ** 2.5)                     # 1.000000
print(False ** 1.5)                    # 0.000000
print(True ** 0.5)                     # 1.000000

print("----- ** zero / one edge cases -----")
print(0 ** 0)                            # 1
print(0 ** 1)                            # 0
print(0 ** 3)                            # 0
print(1 ** 0)                            # 1
print(1 ** 1)                            # 1
print(1 ** 1000)                         # 1
print(5 ** 0)                            # 1
print(0.0 ** 0.0)                        # 1.000000
print(0.0 ** 1)                          # 0.000000
print(1.0 ** 0.0)                        # 1.000000

print("----- ** sign / precedence (** binds tighter than unary -) -----")
print((-2) ** 2)                         # 4
print((-2) ** 3)                         # -8
print((-2) ** 0)                         # 1
print(-2 ** 2)                           # -4    (parsed as -(2 ** 2), NOT (-2) ** 2)
print(-2 ** 3)                           # -8
print(-3 ** 2)                           # -9

print("----- ** right-associativity -----")
print(2 ** 3 ** 2)                       # 512   (2 ** (3 ** 2), NOT (2 ** 3) ** 2)
print(2 ** 2 ** 3)                       # 256
print((2 ** 3) ** 2)                     # 64

print("----- int ** int (large / precision) -----")
print(3 ** 19)                           # 1162261467
print(3 ** 20)                           # 3486784401
print(3 ** 39)                           # 4052555153018976267

print("----- int & int (basic) -----")
print(0 & 0)                             # 0
print(0 & 1)                             # 0
print(1 & 0)                             # 0
print(1 & 1)                             # 1
print(5 & 3)                             # 1
print(7 & 7)                             # 7
print(8 & 7)                             # 0
print(15 & 8)                            # 8
print(255 & 15)                          # 15
print(6 & 3)                             # 2
print(12 & 10)                           # 8

print("----- int & int (negative) -----")
print(-1 & 3)                            # 3
print(-1 & -1)                           # -1
print(-5 & 3)                            # 3
print(-5 & -3)                           # -7
print(12 & -8)                           # 8
print(-8 & 7)                            # 0
print(5 & -1)                            # 5
print(-16 & 15)                          # 0

print("----- int & bool / bool & int (returns int) -----")
print(1 & True)                          # 1
print(True & 1)                          # 1
print(0 & True)                          # 0
print(True & 0)                          # 0
print(3 & True)                          # 1
print(True & 3)                          # 1
print(5 & True)                          # 1
print(True & 5)                          # 1

print("----- bool & bool (returns bool) -----")
print(True & True)                       # True
print(True & False)                      # False
print(False & True)                      # False
print(False & False)                     # False

print("----- & chained -----")
print(12 & 10 & 8)                       # 8
print(7 & 3 & 1)                         # 1
print(1 & 2 & 3)                         # 0

print("----- int | int (basic) -----")
print(0 | 0)                             # 0
print(0 | 1)                             # 1
print(1 | 0)                             # 1
print(1 | 1)                             # 1
print(5 | 3)                             # 7
print(7 | 7)                             # 7
print(8 | 7)                             # 15
print(15 | 8)                            # 15
print(255 | 15)                          # 255
print(6 | 3)                             # 7
print(12 | 10)                           # 14
print(5 | 5)                             # 5    (idempotent: x | x == x)
print(5 | 0)                             # 5    (identity:  x | 0 == x)

print("----- int | int (negative) -----")
print(-1 | 3)                            # -1
print(-1 | -1)                           # -1
print(-5 | 3)                            # -5
print(-5 | -3)                           # -1
print(12 | -8)                           # -4
print(-8 | 7)                            # -1
print(5 | -1)                            # -1   (-1 is all ones -> absorbs everything)
print(8 | -1)                            # -1
print(-16 | 15)                          # -1

print("----- int | bool / bool | int (returns int) -----")
print(1 | True)                          # 1
print(True | 1)                          # 1
print(0 | True)                          # 1
print(True | 0)                          # 1
print(3 | True)                          # 3
print(True | 3)                          # 3
print(5 | True)                          # 5
print(True | 5)                          # 5
print(0 | False)                         # 0
print(False | 0)                         # 0

print("----- bool | bool (returns bool) -----")
print(True | True)                       # True
print(True | False)                      # True
print(False | True)                      # True
print(False | False)                     # False

print("----- | chained -----")
print(12 | 10 | 8)                       # 14
print(7 | 3 | 1)                         # 7
print(1 | 2 | 4)                         # 7

print("----- int ^ int (basic) -----")
print(0 ^ 0)                             # 0
print(0 ^ 1)                             # 1
print(1 ^ 0)                             # 1
print(1 ^ 1)                             # 0
print(5 ^ 3)                             # 6
print(7 ^ 7)                             # 0    (x ^ x == 0)
print(8 ^ 7)                             # 15
print(15 ^ 8)                            # 7
print(255 ^ 15)                          # 240
print(6 ^ 3)                             # 5
print(12 ^ 10)                           # 6
print(5 ^ 0)                             # 5    (identity: x ^ 0 == x)
print(5 ^ -1)                            # -6   (x ^ -1 == ~x)

print("----- int ^ int (negative) -----")
print(-1 ^ 3)                            # -4
print(-1 ^ -1)                           # 0
print(-5 ^ 3)                            # -8
print(-5 ^ -3)                           # 6
print(12 ^ -8)                           # -12
print(-8 ^ 7)                            # -1
print(-16 ^ 15)                          # -1
print(8 ^ -1)                            # -9   (x ^ -1 == ~x)

print("----- int ^ bool / bool ^ int (returns int) -----")
print(1 ^ True)                          # 0
print(True ^ 1)                          # 0
print(0 ^ True)                          # 1
print(True ^ 0)                          # 1
print(3 ^ True)                          # 2
print(True ^ 3)                          # 2
print(5 ^ True)                          # 4
print(True ^ 5)                          # 4
print(0 ^ False)                         # 0
print(False ^ 0)                         # 0

print("----- bool ^ bool (returns bool) -----")
print(True ^ True)                       # False
print(True ^ False)                      # True
print(False ^ True)                      # True
print(False ^ False)                     # False

print("----- ^ chained -----")
print(12 ^ 10 ^ 8)                       # 14
print(7 ^ 3 ^ 1)                         # 5
print(1 ^ 2 ^ 4)                         # 7
print(5 ^ 3 ^ 3)                         # 5    (x ^ y ^ y == x)

print("----- int << int (basic) -----")
print(1 << 0)                            # 1
print(1 << 1)                            # 2
print(1 << 2)                            # 4
print(1 << 3)                            # 8
print(1 << 10)                           # 1024
print(2 << 3)                            # 16
print(5 << 2)                            # 20
print(3 << 4)                            # 48
print(7 << 1)                            # 14
print(0 << 5)                            # 0
print(5 << 0)                            # 5    (shift by 0 == identity)
print(8 << 0)                            # 8

print("----- int << int (negative value) -----")
print(-1 << 2)                           # -4
print(-5 << 1)                           # -10
print(-2 << 3)                           # -16
print(-3 << 2)                           # -12
print(-1 << 0)                           # -1

print("----- int << int (large) -----")
print(1 << 31)                           # 2147483648
print(1 << 32)                           # 4294967296
print(1 << 60)                           # 1152921504606846976
print(1 << 62)                           # 4611686018427387904

print("----- int << bool / bool << int / bool << bool (returns int) -----")
print(1 << True)                         # 2
print(True << 1)                         # 2
print(3 << True)                         # 6
print(True << 3)                         # 8
print(5 << True)                         # 10
print(True << 5)                         # 32
print(1 << False)                        # 1
print(False << 3)                        # 0
print(False << False)                    # 0
print(True << False)                     # 1
print(False << True)                     # 0

print("----- << chained (left-associative) -----")
print(1 << 2 << 3)                       # 32
print(2 << 1 << 2)                       # 16
print(1 << 1 << 1)                       # 4

print("----- int >> int (basic) -----")
print(1 >> 0)                            # 1
print(2 >> 1)                            # 1
print(4 >> 1)                            # 2
print(4 >> 2)                            # 1
print(8 >> 1)                            # 4
print(8 >> 3)                            # 1
print(1024 >> 10)                        # 1
print(16 >> 2)                           # 4
print(20 >> 2)                           # 5
print(48 >> 4)                           # 3
print(14 >> 1)                           # 7
print(0 >> 5)                            # 0
print(5 >> 0)                            # 5    (shift by 0 == identity)
print(8 >> 0)                            # 8

print("----- int >> int (negative value -- arithmetic shift, floors) -----")
print(-1 >> 1)                           # -1   (all ones -> stays -1)
print(-1 >> 2)                           # -1
print(-2 >> 1)                           # -1
print(-4 >> 1)                           # -2
print(-5 >> 1)                           # -3   (floor(-2.5), NOT -2)
print(-5 >> 2)                           # -2   (floor(-1.25), NOT -1)
print(-8 >> 1)                           # -4
print(-16 >> 2)                          # -4
print(-3 >> 1)                           # -2
print(-7 >> 2)                           # -2

print("----- int >> int (large) -----")
print(4611686018427387904 >> 62)         # 1
print(2147483648 >> 31)                  # 1
print(1152921504606846976 >> 60)         # 1

print("----- int >> bool / bool >> int / bool >> bool (returns int) -----")
print(1 >> True)                         # 0
print(True >> 1)                         # 0
print(3 >> True)                         # 1
print(True >> 3)                         # 0
print(8 >> True)                         # 4
print(5 >> True)                         # 2
print(1 >> False)                        # 1
print(False >> 3)                        # 0
print(False >> False)                    # 0
print(True >> False)                     # 1
print(False >> True)                     # 0

print("----- >> chained (left-associative) -----")
print(32 >> 2 >> 1)                      # 4
print(16 >> 1 >> 2)                      # 2
print(64 >> 3 >> 1)                      # 4

print("----- int negation -----")
print(-0)                                # 0
print(-1)                                # -1
print(-5)                                # -5
print(-42)                               # -42
print(-123456789)                        # -123456789
print(-(-5))                             # 5
print(-(-42))                            # 42
print(-(-(-5)))                          # -5

print("----- float negation -----")
print(-0.0)                              # -0.000000  (negative zero)
print(-1.5)                              # -1.500000
print(-(-1.5))                           # 1.500000
print(-3.14)                             # -3.140000
print(-(-0.0))                           # 0.000000   (double negation of -0.0 == +0.0)
print(-(-(-1.5)))                        # -1.500000

print("----- bool negation (returns int) -----")
print(-True)                             # -1
print(-False)                            # 0

print("----- int inversion (~) -----")
print(~0)                                # -1
print(~1)                                # -2
print(~5)                                # -6
print(~10)                               # -11
print(~42)                               # -43

print("----- int inversion (negative) -----")
print(~-1)                               # 0
print(~-5)                               # 4
print(~-6)                               # 5
print(~-42)                              # 41

print("----- int inversion (boundary) -----")
print(~9223372036854775807)              # -9223372036854775808   (~INT64_MAX == INT64_MIN)

print("----- bool inversion (returns int) -----")
# NOTE: Bitwise inversion '~' on bool is deprecated and will be removed in Python 3.16.
print(~True)                             # -2
print(~False)                            # -1

print("----- double / triple inversion -----")
print(~~5)                               # 5    (~~x == x)
print(~~-5)                              # -5
print(~~~5)                              # -6   (~~~x == ~x)