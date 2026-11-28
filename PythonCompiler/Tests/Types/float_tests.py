print("----- float type -----")
print(float)
print(type(0.0))
print(float.__name__)
print(float.__base__)
print(float.__bases__)
print(float.__mro__)

print("----- float(): no arguments -----")
print(float())                                # 0.000000

print("----- float(): from int -----")
print(float(0))                               # 0.000000
print(float(42))                              # 42.000000
print(float(-42))                             # -42.000000
print(float(1_000))                           # 1000.000000

print("----- float(): from bool -----")
print(float(True))                            # 1.000000
print(float(False))                           # 0.000000

print("----- float(): from float -----")
print(float(0.0))                             # 0.000000
print(float(1.5))                             # 1.500000
print(float(-1.5))                            # -1.500000
print(float(3.14))                            # 3.140000
print(float(.5))                              # 0.500000
print(float(5.))                              # 5.000000
print(float(1e6))                             # 1000000.000000
print(float(1.5e-3))                          # 0.001500

print("----- float(): from string -----")
print(float("0"))                             # 0.000000
print(float("42"))                            # 42.000000
print(float("-42"))                           # -42.000000
print(float("+1.23"))                         # 1.230000
print(float("1.23"))                          # 1.230000
print(float("3.14"))                          # 3.140000

print("----- float(): string with exponent -----")
print(float("1e6"))                           # 1000000.000000
print(float("1e-003"))                        # 0.001000
print(float("+1E6"))                          # 1000000.000000
print(float("1.5e2"))                         # 150.000000

print("----- float(): string with whitespace -----")
print(float("  42  "))                        # 42.000000
print(float("  -12.5  "))                     # -12.500000

print("----- float(): infinity and nan -----")
print(float("inf"))                           # inf
print(float("Infinity"))                      # inf
print(float("-Infinity"))                     # -inf
print(float("nan"))                           # nan

print("----- float(): underscores -----")
print(float("1_000.5"))                       # 1000.500000
print(float("1_0"))                           # 10.000000

print("----- equality -----")
print(1.0 == 1.0)                                    # True
print(1.0 == 1.5)                                    # False
print(1.0 == 1)                                      # True
print(1.0 == True)                                   # True
print(0.0 == -0.0)                                   # True
print(float("inf") == float("inf"))                  # True
print(float("inf") == float("-inf"))                 # False
print(float("nan") == float("nan"))                  # False
x = float("nan")
print(x == x)                                        # False (currently True: identity shortcut)
print(1.0 == "1.0")                                  # False
print(1.0 == None)                                   # False