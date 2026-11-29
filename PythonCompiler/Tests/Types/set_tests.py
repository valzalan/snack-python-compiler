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

print("----- len() -----")
print(len(set()))                          # 0
print(len({1, 2, 3, 4}))                   # 4

print("----- equality -----")
# TODO: Maybe hash equality edge cases don't belong here. eg.: {True} == {1}
# TODO: Is different insertion order the only edge case here? eg.: {1, 9} == {9, 1}

# Empty sets are equal, even as distinct objects.
print(set() == set())                            # True

# Different length: an empty set is not equal to a non-empty one.
print(set() == {0})                              # False

# Insertion order is irrelevant, including within a collision chain:
# 1 and 9 land in the same bucket, but the literals built in opposite order match.
print({1, 9} == {9, 1})                          # True

# hash(-1) == hash(-2), so the buckets match; the elements still must compare ==.
print({-1} == {-2})                              # False

# Same size, one genuinely different element.
print({1, 2, 3} == {1, 2, 4})                    # False

# Numeric equality across types: True and 1 are the same element.
print({True} == {1})                             # True

# Signed zero: 0.0 and -0.0 are the same element.
print({0.0} == {-0.0})                           # True

# No coercion between element types.
print({1} == {"1"})                              # False

# A set never equals a non-set, even an empty dict of the same "shape".
print(set() == {})                               # False

print("----- set.add() -----")
a = {1,2,3}
a.add(4)
print(a)

print("----- set.remove() -----")
a.remove(1)
print(a)

print("----- set.copy() -----")
a = {1, 2, 3}
b = a.copy()
print(b)                    # {1, 2, 3}
print(a is b)               # False

print("----- set.clear() -----")
a = {1, 2, 3}
a.clear()
print(a)

print("----- set.pop() -----")
a = {1, 2, 3}
print(a.pop())
print(a)
print(a.pop())
print(a)

print("----- set.discard() -----")
a = {1,2,3,4}
a.discard(9)
print(a)
a.discard(3)
print(a)

print("----- set.update() -----")
s = {1}
s.update([2, 3], {4}, "ab")
print(s)
print(s.update())
