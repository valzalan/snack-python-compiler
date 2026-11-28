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

print("----- len() -----")
print(len([]))                          # 0
print(len([1, 2, 3]))                   # 3

print("----- indexing / assignment -----")
a = [10, 20, 30]
print(a[0], a[-1])                      # 10 30
a[1] = 99
print(a)                                # [10, 99, 30]

print("----- slicing -----")
a = [0, 1, 2, 3, 4]
print(a[1:4])                           # [1, 2, 3]
print(a[::2])                           # [0, 2, 4]
print(a[::-1])                          # [4, 3, 2, 1, 0]
b = a[:]
b.append(5)
print(a)                                # [0, 1, 2, 3, 4]  (slice is a copy)
print(b)                                # [0, 1, 2, 3, 4, 5]

print("----- concatenation -----")
a = [1, 2]
b = [3]
c = a + b
print(c)                                # [1, 2, 3]
print(a, b)                             # [1, 2] [3]  (operands unchanged)
print(c is a)                           # False

print("----- multiplication -----")
a = [1, 2]
print(a * 0, a * -1)                    # [] []
print(a * 2)                            # [1, 2, 1, 2]
inner = [3]
b = [inner] * 2
b[0].append(4)
print(b)                                # [[3, 4], [3, 4]]  (shared references)

print("----- membership -----")
two = 2
a = [1, two, 3]
print(two in a)                           # True
print(4 not in a)                       # True

print("----- iteration -----")
for x in [1, 2, 3]:
    print(x)                            # 1, 2, 3

print("----- equality -----")
print([1, 2, 3] == [1, 2, 3])                        # True  — all elements match
print([[1, 2], [3, 4]] == [[1, 2], [3, 5]])          # False — recursive, mismatching inner element
#TODO:
print([1, 2] == (1, 2))                              # False — non-list operand
a = []
a.append(a)
print(a == a)

print("----- list.append() -----")
a = [1]
a.append(2)
print(a)                                # [1, 2]
inner = [3]
a.append(inner)
inner.append(4)
print(a)                                # [1, 2, [3, 4]]  (stores a reference)

print("----- list.extend() -----")
a = [1, 2]
b = [3, 4]
a.extend(b)
print(a)                                # [1, 2, 3, 4]
print(b)                                # [3, 4]  (source unchanged)
a.extend(range(5, 7))
print(a)                                # [1, 2, 3, 4, 5, 6]
a.extend([])
print(a)                                # [1, 2, 3, 4, 5, 6]  (no-op)
inner = [7]
a.extend([inner])
inner.append(8)
print(a)                                # [1, 2, 3, 4, 5, 6, [7, 8]]
# TODO: a.extend(a)!!

print("----- list.pop() -----")
a = [1, 2, 3]
print(a.pop())      # 3
print(a)            # [1, 2]
print(a.pop(0))     # 1
print(a)            # [2]
print(a.pop(-1))    # 2
print(a)            # []

print("----- list.remove() -----")
a = [1, 2, 1, 3]
a.remove(1)
print(a)              # [2, 1, 3]

print("----- list.insert() -----")
a = [1, 2, 3]
a.insert(1, 9)
print(a)                # [1, 9, 2, 3]
a.insert(0, 0)
print(a)                # [0, 1, 9, 2, 3]
# TODO: Fix!!
# a.insert(len(a), 4)     # append
# print(a)                # [0, 1, 9, 2, 3, 4]
# a.insert(-1, 5)         # before the last element
# print(a)                # [0, 1, 9, 2, 3, 5, 4]
# a = []
# a.insert(0, 1)
# print(a)                # [1]

print("----- list.copy() -----")
a = [1, 2, 3]
b = a.copy()
print(b)                    # [1, 2, 3]
print(a is b)               # False
inner = [1]
a = [inner]
b = a.copy()
print(b[0] is inner)        # True           (shallow copy)

print("----- list.clear() -----")
a = [1, 2, 3]
print(a.clear())     # None
print(a)             # []

print("----- list.count() -----")
a = [1, 2, 1, 3, 1]
print(a.count(1))                    # 3

print("----- list.index() -----")
a = [1, 2, 3, 2]
print(a.index(2))              # 1
# TODO: Maybe test the clamping stuff separately?
print(a.index(2, 2))           # 3
print(a.index(2, 0, 2))        # 1
print(a.index(2, 2, 4))        # 3  (stop == len)
print(a.index(2, 2, 100))      # 3  (stop > len)
print(a.index(2, -2))          # 3
print(a.index(2, 0, -1))       # 1
print(a.index(2, -100))        # 1  (start clamps to 0)

print("----- list.reverse() -----")
a = [1,2,3,4,5,6,7,8,9]
a.reverse()
print(a)