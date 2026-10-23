print("----- set type -----")
print(set)
print(type({1}))
print(set.__name__)
print(set.__base__)
print(set.__bases__)
print(set.__mro__)

print("----- set(): empty -----")
print(set())                          # set()

print("----- set(): from list -----")
print(set([]))                        # set()
print(set([1]))                       # {1}
print(set([1, 2, 3]))                 # {1, 2, 3}
print(set([7, 7, 8]))                 # {8, 7}
print(set([3, 1, 2]))                 # {3, 1, 2}

print("----- set(): from tuple -----")
print(set(()))                        # set()
print(set((1, 2, 3)))                 # {1, 2, 3}

print("----- set(): from range -----")
print(set(range(0)))                  # set()
print(set(range(3)))                  # {0, 1, 2}

print("----- set(): from dict (iterates keys) -----")
print(set({}))                        # set()
print(set({1: 1, 2: 2}))              # {1, 2}

print("----- set(): via variables (runtime path) -----")
s = [1, 2, 3]
print(set(s))                         # {1, 2, 3}
t = (4, 5)
print(set(t))                         # {4, 5}