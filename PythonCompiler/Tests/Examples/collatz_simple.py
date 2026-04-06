def step(n, extra):
    if n % 2 == 0:
        return n // 2
    else:
        if extra:
            return (3 * n + 1) // 2
        else:
            return (3 * n + 1)

def main():
    N = 10000000
    K = 17
    bmask = 2**K - 1

    # Initialize lookups manually
    lookup_multistep = []
    for i in range(0, 2**K):
        lookup_multistep.append(i)

    lookup_c = [0] * len(lookup_multistep)

    # Perform K steps in one
    for k in range(K):
        # Replacing the zipped list comprehension
        new_lookup_c = []
        for i, c in zip(lookup_multistep, lookup_c):
            new_lookup_c.append(c + (i % 2))
        lookup_c = new_lookup_c

        # Replacing the multistep step-calculation comprehension
        new_multistep = []
        for i in lookup_multistep:
            new_multistep.append(step(i, True))
        lookup_multistep = new_multistep

    # Replacing the power lookup comprehension
    lookup_pow = []
    for c in range(K + 1):
        lookup_pow.append(3**c)

    # Lookup for final steps (< 2**K)
    lookup_tail = [0]
    for n in range(1, 2**K):
        current_n = n
        steps = 0
        while current_n != 1:
            current_n = step(current_n, False)
            steps += 1
        lookup_tail.append(steps)

    print('1 2') # skipped record

    delay_record = 0
    rest9 = 1
    for n in range(2, N):
        # Skip 2, 4, 5, 8 mod 9 and 5 mod 8
        rest9 += 1
        if rest9 == 9:
            rest9 = 0
        if rest9 in (2, 4, 5, 8):
            continue
        if n & 7 == 5:
            continue

        orign = n
        steps = 0

        while n > bmask:
            a = n >> K
            b = n & bmask

            c = lookup_c[b]
            d = lookup_multistep[b]

            steps += 2*c + (K-c)
            n = a * lookup_pow[c] + d

        # Add final steps
        steps += lookup_tail[n]

        # Check record
        if steps > delay_record:
            delay_record = steps
            print(delay_record, orign)

main()