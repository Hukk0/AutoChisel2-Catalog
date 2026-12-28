// Web worker rasterizer for ChristmasTreeGenerator.Stroke. One half-open
// height band per invocation, no shared memory or cross-worker writes.
// clang --target=wasm32 -O3 -mbulk-memory -ffp-contract=off -nostdlib \
//   -Wl,--no-entry,--export=draw,--export-memory,--strip-all growth.c -o page/growth.wasm
typedef unsigned char byte;
typedef struct { double x,y,z, bx,by,bz, color,r,end,flatten; } Stroke;
typedef struct __attribute__((packed)) { unsigned index; unsigned short start, length; } Header;
static int min(int a,int b) { return a<b?a:b; }
static int max(int a,int b) { return a>b?a:b; }
static int grid(double x) { return (int)__builtin_nearbyint(x); }

static int side, low, high;
static byte *cells;

static inline void paint(int x,int y,int z,int w,int color) {
    if ((unsigned)x >= side || y<low || y>=high) return;
    int from=max(0,z-w), to=min(side,z+w+1);
    if (to>from) __builtin_memset(cells+((y-low)*side+x)*side+from,color,to-from);
}

static void oval(int x,int y,int z,double r,double ry,int color) {
    int n=(int)r, m=(int)ry;
    double denom=ry*ry<.01?.01:ry*ry;
    for(int j=max(-m,low-y);j<=min(m,high-1-y);++j) {
        double rr=r*r*(1-j*j/denom)+.001;
        int w=min(n,(int)__builtin_sqrt(rr));
        paint(x,y+j,z,w,color);
        for(int i=1;i<=w;++i) {
            int dz=min(n,(int)__builtin_sqrt(rr-i*i));
            paint(x+i,y+j,z,dz,color);
            paint(x-i,y+j,z,dz,color);
        }
    }
}

static void stroke(const Stroke *s) {
    double margin=(s->r>s->end?s->r:s->end)*s->flatten+2;
    if ((s->y+margin<low && s->by+margin<low) ||
        (s->y-margin>=high && s->by-margin>=high)) return;
    double dx=s->bx-s->x, dy=s->by-s->y, dz=s->bz-s->z;
    int steps=1+(int)__builtin_ceil(__builtin_sqrt(dx*dx+dy*dy+dz*dz)*1.4);
    int c=side/2, x=grid(s->x)+c, y=grid(s->y), z=grid(s->z)+c;
    int color=(int)s->color;
    oval(x,y,z,s->r,s->r*s->flatten,color);
    for(int i=1;i<=steps;++i) {
        double t=(double)i/steps;
        int xx=grid(s->x+dx*t)+c, yy=grid(s->y+dy*t), zz=grid(s->z+dz*t)+c;
        if(xx==x && yy==y && zz==z) continue;
        if(xx!=x) paint(x=xx,y,z,0,color);
        if(yy!=y) paint(x,y=yy,z,0,color);
        z=zz;
        double size=s->r+(s->end-s->r)*t;
        oval(x,y,z,size,size*s->flatten,color);
    }
}

int draw(const Stroke *plan,int count,int width,int lo,int hi,byte *buffer,byte *out) {
    side=width; low=lo; high=hi; cells=buffer;
    int rows=(hi-lo)*side;
    __builtin_memset(cells,0,rows*side);
    for(int i=0;i<count;++i) stroke(plan+i);
    byte *p=out;
    for(int i=0;i<rows;++i) {
        byte *row=cells+i*side;
        int a=0,b=side;
        while(a<b && !row[a]) ++a;
        if(a==b) continue;
        while(!row[b-1]) --b;
        *(Header*)p=(Header){lo*side+i,a,b-a};
        p+=sizeof(Header);
        __builtin_memcpy(p,row+a,b-a);
        p+=b-a;
    }
    return p-out;
}
