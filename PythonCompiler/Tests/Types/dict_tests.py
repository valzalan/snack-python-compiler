print("----- dict type -----")
print(dict)
print(type({}))
print(dict.__name__)
print(dict.__base__)
print(dict.__bases__)
print(dict.__mro__)

print("----- dict(): empty -----")
print(dict())                          # {}

print("----- dict(): from mapping (dict) -----")
print(dict({}))                        # {}
print(dict({1: 1, 2.2: 2.2, "b": True}))

print("----- dict(): from keyword arguments -----")
print(dict(a=1))                       # {'a': 1}
print(dict(a=1, b=2, c=True, d={3:4}, e=[1, 2]))

print("----- dict(): from iterable of pairs -----")
print(dict([]))                        # {}
print(dict([["a", 1], ["b", 2]]))      # {'a': 1, 'b': 2}
print(dict(((1, 2), (3, 4))))          # {1: 2, 3: 4}
print(dict(zip(["a", "b"], [1, 2])))   # {'a': 1, 'b': 2}

print("----- dict(): mapping + kwargs combined -----")
print(dict({1: 1}, a=2))               # {1: 1, 'a': 2}
print(dict({}, a=1))                   # {'a': 1}
print(dict({"a": 1}, a=2))             # {'a': 2}  (kwargs override mapping)

print("----- len() -----")
print(len({}))                          # 0
print(len({1: 1, 2: 2}))                # 2

print("----- dict: list/len/get/set/in/iter -----")
d = {"a": 1, "b": 2}
print(list(d))                  # ['a', 'b']
print(d["a"])                   # 1

d["a"] = 10
print(d)                        # {'a': 10, 'b': 2}
d["c"] = 3
print(d)                        # {'a': 10, 'b': 2, 'c': 3}
print(len(d))                   # 3

print("a" in d)                 # True
print("z" not in d)             # True

it = iter(d)
print(next(it, "done"))         # a
print(next(it, "done"))         # b
print(next(it, "done"))         # c
print(next(it, "done"))         # done

print("----- equality -----")
print({} == {})                                          # True

# Size mismatch: an empty dict never equals a non-empty one.
print({} == {0: 0})                                      # False

# Dict equality is mapping equality: insertion order is irrelevant.
print({1: "a", 2: "b", 3: "c"} == {3: "c", 1: "a", 2: "b"})   # True

# Same values, different key-value pairing: values must be looked up per key,
# not compared by position.
print({1: "x", 2: "y"} == {2: "x", 1: "y"})              # False

# Same keys, one value differs.
print({"a": 1, "b": 2} == {"a": 1, "b": 3})              # False

# hash(-1) == hash(-2), but the keys are still distinct.
print({-1: "a"} == {-2: "a"})                            # False

# Key equality is == with a matching hash: True and 1 are the same key.
print({True: "a"} == {1: "a"})                           # True

# 0.0 and -0.0 share a hash and compare equal: the same key.
print({0.0: "a"} == {-0.0: "a"})                         # True

# No coercion between key types: 1 and "1" are different keys.
print({1: 1} == {"1": 1})                                # False

# Nested dicts are compared recursively (order-independent at every level).
print({1: {"a": 2, "b": 3}} == {1: {"b": 3, "a": 2}})    # True

# A mismatch in a nested value makes the outer dicts unequal.
print({1: {"a": 2}} == {1: {"a": 3}})                    # False

# Comparing a dict with a non-dict is False, not an error.
print({1: 2} == [(1, 2)])                                # False

# A self-referential dict equals itself; comparison must terminate.
d = {}
d[1] = d
print(d == d)                                            # True

print("----- dict.copy() -----")
a = {1:1,2:2,3:3}
b = a.copy()
print(b)
print(a is b)               # False
b["a"] = 99
print(a)
print(b)

print("----- dict.clear() -----")
a = {1:1,2:2,3:3}
a.clear()
print(a)

print("----- dict.get() -----")
d = {"a": 1, "b": 2}
print(d.get("a"))               # 1
print(d.get("missing"))         # None
print(d.get("missing", 42))     # 42
print(d.get("a", 99))           # 1  (present key wins over default)

print("----- dict.pop() -----")
d = {"a": 1, "b": 2, "c": 3}
#TODO: Explicit 2. argument is required currently
print(d.pop("b", None))               # 2
print(d)                        # {'a': 1, 'c': 3}  (order preserved)
print(d.pop("a", 99))           # 1  (present key wins over default)
print(d)                        # {'c': 3}
print(d.pop("missing", 42))     # 42
print(d)                        # {'c': 3}  (unchanged)
