print("----- slice type -----")
print(slice)                                # <class 'slice'>
print(type(slice(5)))                       # <class 'slice'>
print(slice.__name__)
print(slice.__base__)
print(slice.__bases__)
print(slice.__mro__)

print("----- slice(stop) -----")
print(slice(0))                             # slice(None, 0, None)
print(slice(1))                             # slice(None, 1, None)
print(slice(5))                             # slice(None, 5, None)
print(slice(-1))                            # slice(None, -1, None)
print(slice(None))                          # slice(None, None, None)

print("----- slice(start, stop) -----")
print(slice(0, 0))                          # slice(0, 0, None)
print(slice(0, 5))                          # slice(0, 5, None)
print(slice(2, 8))                          # slice(2, 8, None)
print(slice(-3, 3))                         # slice(-3, 3, None)
print(slice(5, 0))                          # slice(5, 0, None)
print(slice(None, 5))                       # slice(None, 5, None)
print(slice(2, None))                       # slice(2, None, None)
print(slice(None, None))                    # slice(None, None, None)

print("----- slice(start, stop, step) -----")
print(slice(0, 5, 1))                       # slice(0, 5, 1)
print(slice(0, 10, 2))                      # slice(0, 10, 2)
print(slice(0, 10, 3))                      # slice(0, 10, 3)
print(slice(0, 10, -1))                     # slice(0, 10, -1)
print(slice(10, 0, -2))                     # slice(10, 0, -2)
print(slice(None, None, None))              # slice(None, None, None)
print(slice(None, 5, 2))                    # slice(None, 5, 2)
print(slice(1, None, -1))                   # slice(1, None, -1)

# TODO: These fail currently (getAttribute not implemented)
# print("----- slice attributes -----")
# s = slice(5)
# print(s.start)                              # None
# print(s.stop)                               # 5
# print(s.step)                               # None
# t = slice(1, 10, 2)
# print(t.start)                              # 1
# print(t.stop)                               # 10
# print(t.step)                               # 2
# u = slice(None, None, -1)
# print(u.start)                              # None
# print(u.stop)                               # None
# print(u.step)                               # -1
# 
# print("----- slice.indices() -----")
# print(slice(5).indices(10))                 # (0, 5, 1)
# print(slice(1, 10, 2).indices(20))          # (1, 10, 2)
# print(slice(None, None, -1).indices(5))     # (4, -1, -1)
# print(slice(2, None, 3).indices(10))        # (2, 10, 3)
# print(slice(-3, None).indices(10))          # (7, 10, 1)
# print(slice(None, -2).indices(10))          # (0, 8, 1)
# print(slice(-100, 100, 2).indices(10))      # (0, 10, 2)
# print(slice(None, 100).indices(10))         # (0, 10, 1)

# TODO: Not implemented yet!!
# print("----- slice equality -----")
# print(slice(1, 5) == slice(1, 5))           # True
# print(slice(1, 5) == slice(1, 6))           # False
# print(slice(1, 5) != slice(1, 5, 2))        # True
# print(slice(1, 5) == (1, 5))                # False
# print(slice(1, 5, None) == slice(1, 5))     # True

# TODO: !!!
# print("----- slice() as a subscript -----")
# print([0, 1, 2, 3, 4][slice(1, 3)])         # [1, 2]
# print("hello"[slice(1, 3)])                 # el
# print((0, 1, 2, 3)[slice(None, None, -1)])  # (3, 2, 1, 0)