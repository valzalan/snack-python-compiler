print("----- list type -----")
print(list)
print(type([]))
print(list.__name__)
print(list.__base__)
print(list.__bases__)
print(list.__mro__)

print("----- list(): empty -----")
print(list())                          # []

print("----- list(): from list -----")
print(list([]))                        # []
print(list([1]))                       # [1]
print(list([1, 2, 3]))                 # [1, 2, 3]
print(list([1, "a", True]))            # [1, 'a', True]
print(list([[1, 2], [3, 4]]))          # [[1, 2], [3, 4]]

print("----- list(): from tuple -----")
print(list(()))                        # []
print(list((1, 2, 3)))                 # [1, 2, 3]
print(list(("a", "b")))                # ['a', 'b']

print("----- list(): from string -----")
print(list(""))                        # []
print(list("abc"))                     # ['a', 'b', 'c']

print("----- list(): from range -----")
print(list(range(0)))                  # []
print(list(range(3)))                  # [0, 1, 2]
print(list(range(1, 4)))               # [1, 2, 3]
print(list(range(0, 6, 2)))            # [0, 2, 4]

print("----- list(): from dict (iterates keys) -----")
print(list({}))                        # []
print(list({1: 1, 2: 2}))              # [1, 2]

print("----- list(): via variables (runtime path) -----")
l = [1, 2, 3]
print(list(l))                         # [1, 2, 3]
t = (4, 5)
print(list(t))                         # [4, 5]
s = "xy"
print(list(s))                         # ['x', 'y']