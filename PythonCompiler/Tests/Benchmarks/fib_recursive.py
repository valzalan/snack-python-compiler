# Naive recursive Fibonacci: call frames and call/return overhead.
# Measures: function prologue/epilogue, argument passing, recursion.
# Expected: fib 2178309

def fib(n):
    if n < 2:
        return n
    return fib(n - 1) + fib(n - 2)

def main():
    print("fib", fib(32))

main()
