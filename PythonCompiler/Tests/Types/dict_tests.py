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
