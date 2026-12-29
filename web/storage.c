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
static unsigned detail(byte *o, const byte *v, unsigned *estimate) {
    unsigned n=0, first=0, many=0;
    for (int i=0; i<512; ++i) {
        unsigned mask=0;
        for (int b=0; b<8; ++b) {
            unsigned c=v[8*i+b];
            if (!c) continue;
            mask |= 1u<<b;
            if (!first) first=c;
            many |= first^c;
            o[513+n++]=c;
        }
        o[1+i]=mask;
    }
    // The mod plans groups from an upper bound, even for monochrome cells.
    *estimate += 13 + (2+2*n < 512 ? 2+2*n : 512) + n;
    unsigned p=513, tag=1;
    if (n==4096) { p=1; tag=0; }
    else if (2+2*n < 512) {
        tag=2; o[1]=n; o[2]=n>>8; p=3;
        for (unsigned i=0;i<4096;i++) if (v[i]) {
            o[p++]=i; o[p++]=i>>8;
        }
    }
    o[0]=tag | (many ? 4 : 0);
    unsigned colours=many ? n : 1;
    if (p!=513) for (unsigned i=0;i<colours;i++) o[p+i]=o[513+i];
    return p+colours;
}

unsigned encode(const Row *rows, unsigned count, const byte *cells, byte *out) {
    size=0;
    unsigned done=0, estimate=0;
    while (row<count && estimate<1048576 && done<8192) {
        const Row *r=rows+row;
        byte *p=out+size;
        ((Word*)p)->value=r->x;
        ((Word*)(p+4))->value=r->y;
        ((Word*)(p+8))->value=r->z+offset;
        if (r->colour<0) size+=12+detail(p+12,cells+(u64)(-1-r->colour)*4096,&estimate);
        else { p[12]=0; p[13]=r->colour; size+=14; estimate+=14; }
        if (++offset==(unsigned)r->count) { ++row; offset=0; }
        ++done;
    }
    return done;
}
