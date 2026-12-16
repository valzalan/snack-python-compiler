# Hand-written quicksort (list.sort isn't supported yet).
# Measures: recursion, in-place swaps, element compares, // and % on ints.
# Expected: quicksort 115177103 0 50074 99999

N = 500000
SEED = 12345

def make_list(n):
    a = [0] * n
    seed = SEED
    i = 0
    while i < n:
        seed = (seed * 1103515245 + 12345) % 2147483648
        a[i] = seed % 100000
        i += 1
    return a

def quicksort(a, lo, hi):
    if lo >= hi:
        return
    pivot = a[(lo + hi) // 2]
    i = lo
    j = hi
    while i <= j:
        while a[i] < pivot:
            i += 1
        while a[j] > pivot:
            j -= 1
        if i <= j:
            tmp = a[i]
            a[i] = a[j]
            a[j] = tmp
            i += 1
            j -= 1
    quicksort(a, lo, j)
    quicksort(a, i, hi)

def main():
    a = make_list(N)
    quicksort(a, 0, N - 1)
    total = 0
    i = 0
    while i < N:
        total = (total + a[i] * (i % 13 + 1)) % 1000000007
        i += 1
    print("quicksort", total, a[0], a[N // 2], a[N - 1])

main()
