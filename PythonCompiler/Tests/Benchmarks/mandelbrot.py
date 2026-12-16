# Float-heavy kernel: multiply/add/compare, early break out of inner loop.
# Measures: float boxing + arithmetic, nested loops, boolean test in loop head.
# Expected: mandelbrot 4187380

W = 480
H = 360
MAX_ITER = 100

def main():
    acc = 0
    y = 0
    while y < H:
        ci = -1.2 + 2.4 * y / H
        x = 0
        while x < W:
            cr = -2.2 + 3.2 * x / W
            zr = 0.0
            zi = 0.0
            it = 0
            while it < MAX_ITER:
                zr2 = zr * zr
                zi2 = zi * zi
                if zr2 + zi2 > 4.0:
                    break
                zi = 2.0 * zr * zi + ci
                zr = zr2 - zi2 + cr
                it += 1
            acc += it
            x += 1
        y += 1
    print("mandelbrot", acc)

main()
