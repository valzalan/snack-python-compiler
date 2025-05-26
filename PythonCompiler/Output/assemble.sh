nasm -f macho64 Include/print.nasm &&
nasm -f macho64 Output/program.nasm &&
gcc -ggdb -O0 -arch x86_64 -o Output/program Output/program.o Include/print.o