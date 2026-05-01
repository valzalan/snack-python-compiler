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

    # Initialize lookup_multistep manually
    lookup_multistep = []
    for i in range(2**K):
        lookup_multistep.append(i)

    # REWRITTEN: Replacing "lookup_c = [0] * len(lookup_multistep)"
    lookup_c = []
    for _ in range(len(lookup_multistep)):
        lookup_c.append(0)

    # Perform K steps in one
    for k in range(K):
        new_lookup_c = []
        for i in range(len(lookup_multistep)):
            val_i = lookup_multistep[i]
            val_c = lookup_c[i]
            new_lookup_c.append(val_c + (val_i % 2))
        lookup_c = new_lookup_c

        new_multistep = []
        for i in lookup_multistep:
            new_multistep.append(step(i, True))
        lookup_multistep = new_multistep

    lookup_pow = []
    for c in range(K + 1):
        lookup_pow.append(3**c)

    # REWRITTEN: Also replacing the other multiplication "lookup_tail = [0] * (2**K)"
    lookup_tail = []
    for _ in range(2**K):
        lookup_tail.append(0)

    for n in range(1, 2**K):
        current_n = n
        steps = 0
        while current_n != 1:
            current_n = step(current_n, False)
            steps += 1
        lookup_tail[n] = steps

    print('1 2')

    delay_record = 0
    rest9 = 1
    for n in range(2, N):
        rest9 += 1
        if rest9 == 9:
            rest9 = 0

        if rest9 == 2 or rest9 == 4 or rest9 == 5 or rest9 == 8:
            continue

        if n & 7 == 5:
            continue

        orign = n
        current_val = n
        steps = 0

        while current_val > bmask:
            a = current_val >> K
            b = current_val & bmask

            c = lookup_c[b]
            d = lookup_multistep[b]

            steps += 2*c + (K-c)
            current_val = a * lookup_pow[c] + d

        steps += lookup_tail[current_val]

        if steps > delay_record:
            delay_record = steps
            print(delay_record, orign)

main()