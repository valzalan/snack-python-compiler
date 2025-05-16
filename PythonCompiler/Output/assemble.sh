nasm -f macho64 Include/print.nasm &&
gcc -c Include/power.c -o Include/power.o &&
nasm -f macho64 Output/program.nasm &&
gcc -ggdb -O0 -arch x86_64 -o Output/program Output/program.o Include/print.o Include/power.o