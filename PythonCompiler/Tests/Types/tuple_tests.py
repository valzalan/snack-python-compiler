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
print(tuple([1, 2, 3]))                     # (1, 2, 3)
print(tuple([1, "a", True]))                # (1, 'a', True)
print(tuple([5]))                           # (5)   (single element: no trailing comma)

print("----- tuple(): from tuple -----")
print(tuple(()))                            # ()
print(tuple((1, 2)))                        # (1, 2)
print(tuple((1, 2, 3)))                     # (1, 2, 3)

print("----- tuple(): from string -----")
print(tuple(""))                            # ()
print(tuple("abc"))                         # ('a', 'b', 'c')

print("----- tuple(): from range -----")
print(tuple(range(0)))                      # ()
print(tuple(range(3)))                      # (0, 1, 2)
print(tuple(range(1, 4)))                   # (1, 2, 3)

print("----- tuple(): from dict (iterates keys) -----")
print(tuple({}))                            # ()
print(tuple({1: "a", 2: "b"}))              # (1, 2)

print("----- tuple(): from set -----")
print(tuple({5}))                           # (5)

print("----- tuple(): nested -----")
print(tuple([(1, 2), (3, 4)]))              # ((1, 2), (3, 4))
print(tuple([[1], [2]]))                    # ([1], [2])

#TODO: Add iteration tests