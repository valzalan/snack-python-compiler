# Pure call overhead: trivial callee, tight caller loop.
# Measures: call dispatch cost isolated from callee body work.
# Expected: call_overhead 27000000

N = 6000000

def add(a, b):
    return a + b

def main():
    acc = 0
    i = 0
    while i < N:
        acc = add(acc, i % 10)
        i += 1
    print("call_overhead", acc)

main()
