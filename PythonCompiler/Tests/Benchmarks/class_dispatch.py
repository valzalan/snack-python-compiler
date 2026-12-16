# Object model: attribute load/store, method calls, subclass method override.
# Measures: instance allocation, attr access, bound-method call overhead.
# Expected: class_dispatch 5999995 2000000 8000100 2000000
#           scaled 19999985

class Accumulator:
    def __init__(self, start):
        self.value = start
        self.hits = 0
    def add(self, amount):
        self.value = self.value + amount
        self.hits += 1
        return self.value
    def scaled(self, factor):
        return self.value * factor + self.hits

class Doubler(Accumulator):
    def add(self, amount):
        self.value = self.value + amount * 2
        self.hits += 1
        return self.value

N = 2000000

def main():
    a = Accumulator(0)
    d = Doubler(100)
    i = 0
    while i < N:
        a.add(i % 7)
        d.add(i % 5)
        i += 1
    print("class_dispatch", a.value, a.hits, d.value, d.hits)
    print("scaled", a.scaled(3))

main()
