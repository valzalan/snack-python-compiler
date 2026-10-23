print("----- int + int -----")
print(0 + 0)                            # 0
print(1 + 0)                            # 1
print(0 + 1)                            # 1
print(-1 + 1)                           # 0
print(1 + -1)                           # 0
print(-5 + -5)                          # -10
print(100 + 250)                        # 350
print(123456789 + 987654321)            # 1111111110
print(7 + 8 + 9)                        # 24

print("----- int + bool / bool + int (bool inherits int's nb_add) -----")
print(1 + True)                         # 2
print(1 + False)                        # 1
print(True + 1)                         # 2
print(False + 1)                        # 1
print(True + True)                      # 2
print(True + False)                     # 1
print(False + True)                     # 1
print(False + False)                    # 0
print(0 + False)                        # 0
print(False + 0)                        # 0

print("----- int + float / float + int (reflected fallback) -----")
print(1 + 0.5)                          # 1.500000
print(0 + 1.5)                          # 1.500000
print(-1 + 1.5)                         # 0.500000
print(2 + 1.0)                          # 3.000000
print(1.5 + 2)                          # 3.500000
print(2.5 + 1)                          # 3.500000
print(1 + 1.1)                          # 2.100000
print(1.1 + 1)                          # 2.100000

print("----- float + float -----")
print(1.5 + 1.5)                        # 3.000000
print(0.5 + 0.5)                        # 1.000000
print(-1.5 + 1.5)                       # 0.000000
print(2.5 + 2.5)                        # 5.000000

print("----- float + bool / bool + float -----")
print(1.5 + True)                       # 2.500000
print(True + 1.5)                       # 2.500000
print(1.5 + False)                      # 1.500000
print(False + 1.5)                      # 1.500000

print("----- mixed numeric (chained) -----")
print(1 + 2 + 3.5)                      # 6.500000
print(True + 1 + 0.5)                   # 2.500000
print(1.5 + True + False)               # 2.500000

print("----- str + str -----")
print("a" + "b")                        # ab
print("" + "")                          # (empty line)
print("hello " + "world")               # hello world
print("spam" + "spam")                  # spamspam
print("café" + "😀")                    # café😀

print("----- list + list -----")
print([1, 2] + [3, 4])                  # [1, 2, 3, 4]
print([] + [])                          # []
print([1] + [2, 3])                     # [1, 2, 3]
print(["a"] + ["b"])                    # ['a', 'b']
print([[1]] + [[2]])                    # [[1], [2]]

print("----- tuple + tuple -----")
print((1, 2) + (3, 4))                  # (1, 2, 3, 4)
print(() + ())                          # ()
print(tuple([1]) + tuple([2]))          # (1, 2)