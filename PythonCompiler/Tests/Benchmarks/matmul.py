# Integer matrix multiply: nested lists, chained subscript, triple loop.
# Measures: a[i][k]/b[k][j] indexing, list append (setup only), int mul-add.
# Expected: matmul 967942083

N = 200

def make_matrix(n):
    m = []
    for i in range(n):
        row = [0] * n
        for j in range(n):
            row[j] = (i * 31 + j * 17 + 7) % 23
        m.append(row)
    return m

def matmul(a, b, n):
    c = []
    for i in range(n):
        row = [0] * n
        for j in range(n):
            total = 0
            k = 0
            while k < n:
                total += a[i][k] * b[k][j]
                k += 1
            row[j] = total
        c.append(row)
    return c

def checksum(m, n):
    total = 0
    for i in range(n):
        for j in range(n):
            total += m[i][j]
    return total

def main():
    a = make_matrix(N)
    b = make_matrix(N)
    c = matmul(a, b, N)
    print("matmul", checksum(c, N))

main()
