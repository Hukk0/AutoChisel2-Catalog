// wasm64. The host allocates rows and cell data above the 2 MiB scratch area.
// The CHSL format uses little-endian, unaligned integers.
typedef unsigned char byte;
typedef unsigned long u64;
typedef struct __attribute__((packed)) { unsigned value; } Word;
typedef struct __attribute__((packed)) { u64 value; } Long;
typedef struct { int x,y,z,count,colour; } Row;
static unsigned row, offset, size;

void reset(void) { row = offset = 0; }
unsigned length(void) { return size; }

u64 checksum(const byte *p, unsigned n) {
    u64 h = 0xCBF29CE484222325UL ^ n;
    while (n >= 8) {
        h = (h ^ ((const Long*)p)->value) * 0x9E3779B97F4A7C15UL;
        h = (h << 29) | (h >> 35);
        p += 8; n -= 8;
    }
    while (n--) h = (h ^ *p++) * 0x100000001B3UL;
    return (h ^ (h >> 32)) * 0xD6E8FEB86659FD93UL;
}

// Partially filled cells use a bit mask. Preserve every original palette index.
static unsigned detail(byte *o, const byte *v) {
    unsigned n=0, first=0, many=0;
    for (int i=0; i<512; ++i) {
        unsigned mask=0;
        for (int b=0; b<8; ++b) {
            unsigned c=*v++;
            if (!c) continue;
            mask |= 1u<<b;
            if (!first) first=c;
            many |= first^c;
            o[513+n++]=c;
        }
        o[1+i]=mask;
    }
    o[0]=many ? 5 : 1;
    return 513+(many ? n : 1);
}

unsigned encode(const Row *rows, unsigned count, const byte *cells, byte *out) {
    size=0;
    unsigned done=0;
    while (row<count && size<=1048576-4621 && done<65536) {
        const Row *r=rows+row;
        byte *p=out+size;
        ((Word*)p)->value=r->x;
        ((Word*)(p+4))->value=r->y;
        ((Word*)(p+8))->value=r->z+offset;
        if (r->colour<0) size+=12+detail(p+12,cells+(u64)(-1-r->colour)*4096);
        else { p[12]=0; p[13]=r->colour; size+=14; }
        if (++offset==(unsigned)r->count) { ++row; offset=0; }
        ++done;
    }
    return done;
}

// Raw DEFLATE for long sequences of 14-byte solid cells. Across adjacent
// cells only the low byte of Z usually changes. A single distance (14)
// and match length (13) suffice. Check the bytes before every match.
typedef struct { byte *p; unsigned bits, used; } Writer;
static inline void put(Writer *w, unsigned value, unsigned width) {
    w->bits |= value << w->used;
    w->used += width;
    while (w->used >= 8) {
        *w->p++ = (byte)w->bits;
        w->bits >>= 8;
        w->used -= 8;
    }
}

static inline void literal(Writer *w, unsigned c) {
    // Canonical codes: symbol 266 gets 0, bytes 0..254 get 256..510,
    // byte 255 and end-of-block get 1022 and 1023. Send MSB first.
    if (c == 255) put(w,511,10);
    else put(w,__builtin_bitreverse32(256+c)>>23,9);
}

static unsigned longRuns(const byte *src, unsigned n, byte *dst) {
    if (n < 4096 || n % 14) return 0;
    Writer w = {dst,0,0};
    put(&w,5,3); // final block, dynamic Huffman
    put(&w,10,5); put(&w,7,5); put(&w,14,4);
    // Code lengths 0,1,9,10 each use two bits.
    for (int i=0;i<18;i++) put(&w,(i==3 || i==6 || i==8 || i==17)?2:0,3);
    for (int i=0;i<255;i++) put(&w,1,2);
    put(&w,15,4); // two ten-bit symbols
    put(&w,0,18); put(&w,2,2); // 257..265 unused, 266 one bit
    put(&w,0,14); put(&w,2,2); // distance symbol 7 only
    unsigned i=0;
    for (;i<22;i++) literal(&w,src[i]);
    while (i+14<=n) {
        if ((unsigned)(w.p-dst)>n/7) return 0; // prefer general compression
        literal(&w,src[i++]);
        const byte *p=src+i;
        if (((const Long*)p)->value==((const Long*)(p-14))->value &&
            ((const Long*)(p+5))->value==((const Long*)(p-9))->value) {
            put(&w,8,5); // length 13 + 0, distance 13 + 1
            i+=13;
        } else {
            for (int j=0;j<13;j++) literal(&w,src[i++]);
        }
    }
    for (;i<n;i++) literal(&w,src[i]);
    put(&w,1023,10);
    if (w.used) *w.p++ = (byte)w.bits;
    return w.p-dst;
}

// Solid cells with frequent colour changes. At distance 14 the four bytes
// after low Z and the eight bytes of the next XY can still be reused.
// Canonical codes: 266 (length 13) has one bit, 258 and 262 (4 and 8)
// have five each. Literals 0..190 take nine bits, the rest and EOB ten.
static inline void colourLiteral(Writer *w, unsigned c) {
    if (c < 191) put(w,__builtin_bitreverse32(288+c)>>23,9);
    else put(w,__builtin_bitreverse32(767+c)>>22,10);
}

unsigned packRuns(const byte *src, unsigned n, byte *dst) {
    unsigned packed = longRuns(src,n,dst);
    if (packed || n < 16384 || n % 14) return packed;
    Writer w = {dst,0,0};
    put(&w,5,3); put(&w,10,5); put(&w,7,5); put(&w,14,4);
    // Code-length alphabet: 0,1,5 have 2 bits and 9,10 have 3.
    const byte lengths[18]={0,0,0,2,0,0,3,0,3,2,0,0,0,0,0,0,0,2};
    for (int i=0;i<18;i++) put(&w,lengths[i],3);
    for (int i=0;i<191;i++) put(&w,3,3);
    for (int i=191;i<=256;i++) put(&w,7,3);
    put(&w,0,2); put(&w,1,2); put(&w,0,6); put(&w,1,2);
    put(&w,0,6); put(&w,2,2);
    put(&w,0,14); put(&w,2,2);
    unsigned i=0;
    for (;i<22;i++) colourLiteral(&w,src[i]);
    while (i+14<=n) {
        if ((unsigned)(w.p-dst)>n/6) return 0;
        colourLiteral(&w,src[i++]);
        const byte *p=src+i;
        int head=((const Word*)p)->value==((const Word*)(p-14))->value;
        int xy=((const Long*)(p+5))->value==((const Long*)(p-9))->value;
        if (head && xy && p[4]==p[-10]) {
            put(&w,8,5);
        } else {
            if (head) put(&w,65,8); // length 4, distance 14
            else for(int j=0;j<4;j++) colourLiteral(&w,p[j]);
            colourLiteral(&w,p[4]);
            if (xy) put(&w,81,8); // length 8, distance 14
            else for(int j=5;j<13;j++) colourLiteral(&w,p[j]);
        }
        i+=13;
    }
    for (;i<n;i++) colourLiteral(&w,src[i]);
    put(&w,1023,10);
    if (w.used) *w.p++ = (byte)w.bits;
    return w.p-dst;
}
