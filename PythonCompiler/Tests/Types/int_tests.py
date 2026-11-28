print("----- int type -----")
print(int)
print(type(0))
print(int.__name__)
print(int.__base__)
print(int.__bases__)
print(int.__mro__)

print("----- int(): no arguments -----")
print(int())                              # 0

print("----- int(): from int -----")
print(int(0))                             # 0
print(int(42))                            # 42
print(int(-42))                           # -42
print(int(123456789))                     # 123456789

print("----- int(): from bool -----")
print(int(True))                          # 1
print(int(False))                         # 0

print("----- int(): from float -----")
print(int(0.0))                           # 0
print(int(-0.0))                          # 0
print(int(3.0))                           # 3
print(int(3.1))                           # 3
print(int(3.9))                           # 3
print(int(12.5))                          # 12
print(int(-3.1))                          # -3
print(int(-3.9))                          # -3
print(int(-12.5))                         # -12

print("----- int(): from string (base 10) -----")
print(int("0"))                           # 0
print(int("42"))                          # 42
print(int("-42"))                         # -42
print(int("+42"))                         # 42
print(int("  42  "))                      # 42
print(int("  -42  "))                     # -42
print(int("010"))                         # 10   (leading zeros OK with base 10)
print(int("123456789"))                   # 123456789

print("----- int(): string with explicit base -----")
print(int("101", 2))                      # 5
print(int("1111", 2))                     # 15
print(int("17", 8))                       # 15
print(int("0", 8))                        # 0
print(int("ff", 16))                      # 255
print(int("FF", 16))                      # 255
print(int("1a", 16))                      # 26
print(int("z", 36))                       # 35
print(int("-ff", 16))                     # -255
print(int("010", 10))                     # 10
print(int("010", 8))                      # 8

print("----- int(): base as keyword -----")
print(int("101", base=2))                 # 5
print(int("ff", base=16))                 # 255
print(int("17", base=8))                  # 15

print("----- int(): base=0 (auto-detect prefix) -----")
print(int("0b101", 0))                    # 5
print(int("0B101", 0))                    # 5
print(int("0o17", 0))                     # 15
print(int("0O17", 0))                     # 15
print(int("0x10", 0))                     # 16
print(int("0X10", 0))                     # 16
print(int("42", 0))                       # 42
print(int("-0x10", 0))                    # -16

print("----- int(): underscores -----")
print(int("1_000"))                       # 1000
print(int("1_000_000"))                   # 1000000
print(int("10_00"))                       # 1000

print("----- equality -----")
print(1 == 1)                                        # True
print(1 == 2)                                        # False
print(1 == True)                                     # True
print(2 == True)                                     # False
print(1 == 1.0)                                      # True
print(1 == 1.5)                                      # False
print(1 == "1")                                      # False
print(1 == None)                                     # False
print(1 == [1])                                      # False
print(1 == (1,))                                     # False
print(1 == int)                                      # False