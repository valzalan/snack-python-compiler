nasm -f macho64 Include/pow.nasm &&
nasm -f macho64 Include/print.nasm &&
#gcc -c Include/test.c -o Include/test.o &&
nasm -f macho64 program.nasm &&
gcc -ggdb -O0 -arch x86_64 -o program program.o Include/pow.o Include/print.o #Include/test.o