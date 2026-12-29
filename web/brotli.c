// One CHSL group at a time. Match CompactModelFile.Compress (quality 5, window 22).
extern int BrotliEncoderCompress(int, int, int, unsigned, const unsigned char *, unsigned *, unsigned char *);
unsigned char input[1048576+8192], output[sizeof(input)+8192];
unsigned pack(unsigned n) {
    unsigned size=sizeof(output);
    return n<=sizeof(input) && BrotliEncoderCompress(5,22,0,n,input,&size,output) ? size : 0;
}
void exit(int code) { __builtin_trap(); }
