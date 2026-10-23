print("----- range type -----")
print(range)                                # <class 'range'>
print(type(range(3)))                       # <class 'range'>
print(range.__name__)
print(range.__base__)
print(range.__bases__)
print(range.__mro__)
# TODO:?
# print(range.__class__)

print("----- range(stop) -----")
print(range(0))                             # range(0, 0)
print(range(1))                             # range(0, 1)
print(range(5))                             # range(0, 5)
print(range(-1))                            # range(0, -1)

print("----- range(start, stop) -----")
print(range(0, 0))                          # range(0, 0)
print(range(1, 5))                          # range(1, 5)
print(range(-3, 3))                         # range(-3, 3)
print(range(5, 1))                          # range(5, 1)

print("----- range(start, stop, step) -----")
print(range(0, 5, 1))                       # range(0, 5)
print(range(0, 10, 2))                      # range(0, 10, 2)
print(range(0, 10, 3))                      # range(0, 10, 3)
print(range(10, 0, -1))                     # range(10, 0, -1)
print(range(10, 0, -2))                     # range(10, 0, -2)
print(range(0, 5, -1))                      # range(0, 5, -1)

print("----- list(range()) -----")
print(list(range(0)))                       # []
print(list(range(3)))                       # [0, 1, 2]
print(list(range(1, 4)))                    # [1, 2, 3]
print(list(range(0, 6, 2)))                 # [0, 2, 4]
print(list(range(5, 0, -1)))                # [5, 4, 3, 2, 1]
print(list(range(10, 0, -3)))               # [10, 7, 4, 1]
print(list(range(-3, 3)))                   # [-3, -2, -1, 0, 1, 2]

# TODO: len is not defined for range currently
print("----- len(range()) -----")
print(len(range(0)))                        # 0
print(len(range(10)))                       # 10
print(len(range(1, 10)))                    # 9
print(len(range(0, 10, 2)))                 # 5
print(len(range(0, 10, 3)))                 # 4
print(len(range(10, 0, -1)))                # 10
print(len(range(5, 5)))                     # 0

print("----- range attributes -----")
r = range(1, 10, 2)
print(r.start)                              # 1
print(r.stop)                               # 10
print(r.step)                               # 2
print(range(3).start)                       # 0
print(range(3).stop)                        # 3
print(range(3).step)                        # 1

print("----- range indexing -----")
print(range(10)[0])                         # 0
print(range(10)[9])                         # 9
print(range(10)[-1])                        # 9
print(range(1, 10)[3])                      # 4
print(range(0, 10, 2)[3])                   # 6

print("----- range slicing -----")
print(range(10)[1:3])                       # range(1, 3)
print(range(10)[::-1])                      # range(9, -1, -1)
print(range(10)[::2])                       # range(0, 10, 2)
print(range(0, 10, 2)[1:4])                 # range(2, 8, 2)

print("----- range equality -----")
print(range(3) == range(3))                 # True
print(range(3) == range(4))                 # False
print(range(3) == range(0, 3))              # True
print(range(0, 10, 2) == range(0, 9, 2))    # True
print(range(3) != range(4))                 # True
print(range(3) == [0, 1, 2])                # False

print("----- range.index() / count() -----")
print(range(10).index(5))                   # 5
print(range(0, 10, 2).index(6))             # 3
print(range(10).count(5))                   # 1
print(range(0, 10, 2).count(3))             # 0
print(range(0, 10, 2).count(4))             # 1

print("----- 'in' operator -----")
print(5 in range(10))                       # True
print(10 in range(10))                      # False
print(5 in range(0, 10, 2))                 # False
print(6 in range(0, 10, 2))                 # True