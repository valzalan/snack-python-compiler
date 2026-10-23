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
print(dict({1: 1}))                    # {1: 1}
print(dict({1: 1, 2: 2}))              # {1: 1, 2: 2}
print(dict({"a": 1}))                  # {'a': 1}
print(dict({"a": 1, "b": 2}))          # {'a': 1, 'b': 2}
print(dict({1: 1, "a": 2}))            # {1: 1, 'a': 2}

print("----- dict(): from keyword arguments -----")
print(dict(a=1))                       # {'a': 1}
print(dict(a=1, b=2))                  # {'a': 1, 'b': 2}
print(dict(a="x"))                     # {'a': 'x'}
print(dict(a=True, b=False))           # {'a': True, 'b': False}
print(dict(a=[1, 2], b={3: 4}))        # {'a': [1, 2], 'b': {3: 4}}

print("----- dict(): from iterable of pairs -----")
print(dict([]))                        # {}
print(dict([(1, 1), (2, 2)]))          # {1: 1, 2: 2}
print(dict([["a", 1], ["b", 2]]))      # {'a': 1, 'b': 2}
print(dict(((1, 2), (3, 4))))          # {1: 2, 3: 4}
print(dict(zip(["a", "b"], [1, 2])))   # {'a': 1, 'b': 2}

print("----- dict(): mapping + kwargs combined -----")
print(dict({1: 1}, a=2))               # {1: 1, 'a': 2}
print(dict({}, a=1))                   # {'a': 1}
print(dict({"a": 1}, a=2))             # {'a': 2}  (kwargs override mapping)

print("----- dict(): via variables (runtime path) -----")
d = {1: 1, 2: 2}
print(dict(d))                         # {1: 1, 2: 2}
pairs = [("x", 1), ("y", 2)]
print(dict(pairs))                     # {'x': 1, 'y': 2}