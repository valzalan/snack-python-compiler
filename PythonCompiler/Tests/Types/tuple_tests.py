print("----- tuple type -----")
print(tuple)                                # <class 'tuple'>
print(type(()))                             # <class 'tuple'>
print(tuple.__name__)
print(tuple.__base__)
print(tuple.__bases__)
print(tuple.__mro__)

print("----- tuple(): no arguments -----")
print(tuple())                              # ()

print("----- tuple(): from list -----")
print(tuple([]))                            # ()
print(tuple([1, "a", True]))                # (1, 'a', True)

print("----- tuple(): from tuple -----")
print(tuple(()))                            # ()
print(tuple((1, 2, 3)))                     # (1, 2, 3)

print("----- tuple(): from string -----")
print(tuple(""))                            # ()
print(tuple("abc"))                         # ('a', 'b', 'c')

print("----- tuple(): from range -----")
print(tuple(range(1, 4)))                   # (1, 2, 3)

print("----- tuple(): from dict (iterates keys) -----")
print(tuple({}))                            # ()
print(tuple({1: "a", 2: "b"}))              # (1, 2)

print("----- tuple(): from set -----")
print(tuple({5}))                           # (5)

print("----- tuple(): nested -----")
print(tuple([(1, 2), (3, 4)]))              # ((1, 2), (3, 4))
print(tuple([[1], [2]]))                    # ([1], [2])

print("----- membership -----")
t = (1, 2, 3)
print(2 in t)                  # True
print(4 not in t)              # True
print("a" in ("a", "b"))       # True
print(None in (None,))         # True

print("----- + and * -----")
a = (1, 2)
b = (3, 4)
print(a + b)                   # (1, 2, 3, 4)
print(a + ())                  # (1, 2)
print(a * 0)                   # ()
print(a * 2)                   # (1, 2, 1, 2)
print(2 * a)                   # (1, 2, 1, 2)
print(a * -1)                  # ()

print("----- indexing -----")
t = (10, 20, 30)
print(t[0])                    # 10
print(t[-1])                   # 30

print("----- slicing -----")
t = (0, 1, 2, 3, 4)
print(t[1:4])                  # (1, 2, 3)
print(t[:2])                   # (0, 1)
print(t[3:])                   # (3, 4)
print(t[::2])                  # (0, 2, 4)
print(t[::-1])                 # (4, 3, 2, 1, 0)
print(t[1:5:2])                # (1, 3)

print("----- len() -----")
print(len(()))                 # 0
print(len((1, 2, 3)))          # 3

print("----- equality -----")
print(tuple() == ())                                       # True
print(tuple([1, 2, 3]) == (1, 2, 3))                       # True
print((1, 2) == (1, 2, 3))                                 # False
print((1, 2, 3) == (1, 2, 4))                              # False
print((1, 2) == (2, 1))                                    # False
print((tuple([1, 2]), tuple([3, 4])) == ((1, 2), (3, 4)))  # True
print((1, 2) == [1, 2])                                    # False

print("----- tuple.count() -----")
a = (1, 2, 1, 3, 1)
print(a.count(1))                    # 3

print("----- tuple.index() -----")
a = (1, 2, 3, 2)
print(a.index(2))              # 1
# TODO: Maybe test the clamping stuff separately?
print(a.index(2, 2))           # 3
print(a.index(2, 0, 2))        # 1
print(a.index(2, 2, 4))        # 3  (stop == len)
print(a.index(2, 2, 100))      # 3  (stop > len)
print(a.index(2, -2))          # 3
print(a.index(2, 0, -1))       # 1
print(a.index(2, -100))        # 1  (start clamps to 0)

print("----- iteration -----")
for x in (1, 2, 3):
    print(x)                    # 1, 2, 3

for x in ():
    print(x)                    # (no output)
print("empty done")             # empty done

for row in ((1, 2), (3, 4)):
    print(row)                  # (1, 2) then (3, 4)

it = iter((10, 20))
print(next(it, -1))             # 10
print(next(it, -1))             # 20
print(next(it, -1))             # -1  (exhausted)