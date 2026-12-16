# Sieve of Eratosthenes: list allocation, indexed store/load, nested loops.
# Measures: list element read/write, int compare/branch, += on list slots.
# Expected: sieve 283146

N = 4000000

def sieve(n):
    flags = [1] * n
    flags[0] = 0
    flags[1] = 0
    i = 2
    while i * i < n:
        if flags[i] == 1:
            j = i * i
            while j < n:
                flags[j] = 0
                j += i
        i += 1
    count = 0
    k = 0
    while k < n:
        count += flags[k]
        k += 1
    return count

def main():
    print("sieve", sieve(N))

main()
