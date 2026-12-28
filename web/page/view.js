// Draws the surface: one instance is one rectangle of voxels of the same colour.
const VS = `#version 300 es
precision highp float; precision highp int;
layout(location=0) in uvec4 a; layout(location=1) in uvec2 b;
uniform mat4 m; uniform vec3 origin; uniform float size; uniform sampler2D pal; out vec3 col; out float ao;
const vec3 U[3]=vec3[3](vec3(0,1,0),vec3(1,0,0),vec3(1,0,0)); const vec3 V[3]=vec3[3](vec3(0,0,1),vec3(0,0,1),vec3(0,1,0)); const vec3 NN[3]=vec3[3](vec3(1,0,0),vec3(0,1,0),vec3(0,0,1));
const float L[6]=float[6](.80,.74,1.,.52,.70,.90); const float S[4]=float[4](.56,.74,.88,1.);
void main(){ uint side=a.w>>8u; int ax=int(side>>1u); float w=float((a.w&15u)+1u),h=float((a.w>>4u&15u)+1u); uint o=b.x>>8u;
 uvec4 c=uvec4(o&3u,o>>2u&3u,o>>4u&3u,o>>6u&3u); int i=gl_VertexID; if(c.x+c.w<c.y+c.z){} else i=i==0?1:i==1?3:i==2?0:2;
 vec2 k=vec2(float(i&1),float(i>>1)); ao=S[c[i]];
 vec3 p=vec3(a.xyz)+origin+U[ax]*k.x*w+V[ax]*k.y*h; if((side&1u)==0u)p+=NN[ax];
 vec3 t=texelFetch(pal,ivec2(int(b.x&255u),0),0).rgb; col=t*L[side]; gl_Position=m*vec4(p*size,1.); }`;
const FS = `#version 300 es
precision highp float; in vec3 col; in float ao; out vec4 f; void main(){ f=vec4(col*ao,1.); }`;
const GVS = `#version 300 es
precision highp float; uniform mat4 m; uniform vec4 g; out vec2 q; void main(){ vec2 c=vec2(float(gl_VertexID&1),float(gl_VertexID>>1))*2.-1.; q=c*g.w; gl_Position=m*vec4(g.x+q.x,g.y,g.z+q.y,1.); }`;
const GFS = `#version 300 es
precision highp float; in vec2 q; uniform vec4 g; out vec4 f; void main(){ vec2 c=q/16.; vec2 d=abs(fract(c-.5)-.5)/fwidth(c); float l=1.-min(min(d.x,d.y),1.); float r=1.-smoothstep(.25,1.,length(q)/g.w); float a=l*r*.3; f=vec4(vec3(.62,.64,.7)*a,a); }`;

const FOV = .62;
export class View {
  constructor(canvas) {
    this.c = canvas; const g = this.g = canvas.getContext('webgl2', { antialias: true, alpha: true });
    if (!g) throw new Error('WebGL 2');
    const prog = (v, f) => { const p = g.createProgram(); for (const [t, s] of [[g.VERTEX_SHADER, v], [g.FRAGMENT_SHADER, f]]) { const o = g.createShader(t); g.shaderSource(o, s); g.compileShader(o); if (!g.getShaderParameter(o, g.COMPILE_STATUS)) throw new Error(g.getShaderInfoLog(o)); g.attachShader(p, o); } g.linkProgram(p); if (!g.getProgramParameter(p, g.LINK_STATUS)) throw new Error(g.getProgramInfoLog(p)); return p; };
    this.p = prog(VS, FS); this.gp = prog(GVS, GFS);
    this.vao = g.createVertexArray(); this.buf = g.createBuffer(); g.bindVertexArray(this.vao); g.bindBuffer(g.ARRAY_BUFFER, this.buf);
    g.enableVertexAttribArray(0); g.vertexAttribIPointer(0, 4, g.UNSIGNED_SHORT, 12, 0); g.vertexAttribDivisor(0, 1); g.enableVertexAttribArray(1); g.vertexAttribIPointer(1, 2, g.UNSIGNED_SHORT, 12, 8); g.vertexAttribDivisor(1, 1); g.bindVertexArray(null);
    this.none = g.createVertexArray(); this.tex = g.createTexture(); this.count = 0; this.yaw = 215 * Math.PI / 180; this.pitch = .47; this.zoom = 1; this.pan = [0, 0, 0]; this.box = [0, 0, 0, 15, 15, 15];
    this.input(); new ResizeObserver(() => this.draw()).observe(canvas);
  }
  palette(list) { const g = this.g, d = new Uint8Array(1024); list.forEach((c, i) => { d[i * 4] = c >> 16; d[i * 4 + 1] = c >> 8 & 255; d[i * 4 + 2] = c & 255; d[i * 4 + 3] = 255; }); g.bindTexture(g.TEXTURE_2D, this.tex); g.texImage2D(g.TEXTURE_2D, 0, g.RGBA8, 256, 1, 0, g.RGBA, g.UNSIGNED_BYTE, d); g.texParameteri(g.TEXTURE_2D, g.TEXTURE_MIN_FILTER, g.NEAREST); g.texParameteri(g.TEXTURE_2D, g.TEXTURE_MAG_FILTER, g.NEAREST); }
  mesh(m) { const g = this.g; g.bindBuffer(g.ARRAY_BUFFER, this.buf); g.bufferData(g.ARRAY_BUFFER, m.quads, g.STATIC_DRAW); this.count = m.count; this.origin = m.origin || [0, 0, 0]; this.size = m.size || 1; this.draw(); }
  clear() { this.count = 0; this.draw(); }
  home(turn = 0) { this.yaw = (35 + turn) * Math.PI / 180; this.pitch = .42; this.zoom = 1; this.pan = [0, 0, 0]; this.fit(); this.draw(); }
  /** The model has a new size: the camera steps back or closer only when it changed a lot. */
  resized() { const r = this.radius(); if (!this.base || r / this.fitted > 1.25 || r / this.fitted < .8) { this.pan = [0, 0, 0]; this.zoom = 1; this.fit(); } }
  radius() { const b = this.box; return Math.hypot(b[3] - b[0] + 1, b[4] - b[1] + 1, b[5] - b[2] + 1) / 2; }
  axes() { const { yaw, pitch } = this; return [[Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)], [Math.cos(yaw), 0, -Math.sin(yaw)], [-Math.sin(yaw) * Math.sin(pitch), Math.cos(pitch), -Math.cos(yaw) * Math.sin(pitch)]]; }
  fit() {
    const b = this.box, h = [0, 1, 2].map(i => (b[i + 3] - b[i] + 1) / 2), [e, r, u] = this.axes(), k = 1 / Math.tan(FOV / 2), asp = this.c.clientWidth / Math.max(1, this.c.clientHeight), room = this.c.clientHeight < 520 ? .66 : .78; let d = 1;
    for (let i = 0; i < 8; i++) { const c = h.map((x, a) => i >> a & 1 ? x : -x), dot = a => a[0] * c[0] + a[1] * c[1] + a[2] * c[2]; d = Math.max(d, dot(e) + Math.abs(dot(r)) * k / asp / .88, dot(e) + Math.abs(dot(u)) * k / room); }
    this.base = d; this.fitted = this.radius();
  }
  draw() { this.wait ||= requestAnimationFrame(() => { this.wait = 0; this.paint(); }); }
  frame() {
    const [x0, y0, z0, x1, y1, z1] = this.box, sx = x1 - x0 + 1, sy = y1 - y0 + 1, sz = z1 - z0 + 1, rad = this.radius(), asp = this.c.clientWidth / this.c.clientHeight, fov = FOV; if (!this.base) this.fit();
    const dist = this.base / this.zoom;
    const [e, r, u] = this.axes();
    const t = [x0 + sx / 2 + this.pan[0], y0 + sy / 2 + this.pan[1], z0 + sz / 2 + this.pan[2]], p = t.map((v, i) => v + e[i] * dist), dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
    const k = 1 / Math.tan(fov / 2), near = Math.max(.5, dist - rad * 3), far = dist + rad * 4, a = (far + near) / (near - far), b = 2 * far * near / (near - far), tr = [-dot(r, p), -dot(u, p), -dot(e, p)];
    const m = new Float32Array(16); for (let i = 0; i < 3; i++) { m[i * 4] = r[i] * k / asp; m[i * 4 + 1] = u[i] * k; m[i * 4 + 2] = e[i] * a; m[i * 4 + 3] = -e[i]; }
    m[12] = tr[0] * k / asp; m[13] = tr[1] * k; m[14] = tr[2] * a + b; m[15] = -tr[2]; for (let i = 0; i < 4; i++) m[i * 4 + 1] += m[i * 4 + 3] * .07;   // a little higher: buttons are below
    return { m, r, u, px: 2 * dist * Math.tan(fov / 2) / this.c.clientHeight, t, rad, y0 };
  }
  paint() {
    const { c, g } = this, dpr = Math.min(2, devicePixelRatio || 1), w = Math.round(c.clientWidth * dpr), h = Math.round(c.clientHeight * dpr); if (!w || !h) return;
    if (c.width !== w || c.height !== h) { c.width = w; c.height = h; }
    g.viewport(0, 0, w, h); g.clearColor(0, 0, 0, 0); g.clear(g.COLOR_BUFFER_BIT | g.DEPTH_BUFFER_BIT); if (!this.count) return;
    const f = this.frame(); g.enable(g.DEPTH_TEST); g.disable(g.BLEND);
    g.useProgram(this.p); g.uniformMatrix4fv(g.getUniformLocation(this.p, 'm'), false, f.m); g.uniform3fv(g.getUniformLocation(this.p, 'origin'), this.origin); g.uniform1f(g.getUniformLocation(this.p, 'size'), this.size); g.bindTexture(g.TEXTURE_2D, this.tex); g.bindVertexArray(this.vao); g.drawArraysInstanced(g.TRIANGLE_STRIP, 0, 4, this.count);
    g.enable(g.BLEND); g.blendFunc(g.ONE, g.ONE_MINUS_SRC_ALPHA); g.useProgram(this.gp); g.uniformMatrix4fv(g.getUniformLocation(this.gp, 'm'), false, f.m); const [x0, y0, z0, x1, , z1] = this.box, gx = Math.round((x0 + x1 + 1) / 32) * 16, gz = Math.round((z0 + z1 + 1) / 32) * 16; g.uniform4f(g.getUniformLocation(this.gp, 'g'), gx, y0 - .05, gz, Math.max(48, Math.hypot(x1 - x0, z1 - z0) * .95)); g.bindVertexArray(this.none); g.drawArrays(g.TRIANGLE_STRIP, 0, 4);
  }
  // Left drag turns, right drag moves, wheel zooms, middle button resets: as in the game. Two fingers move and zoom.
  input() {
    const c = this.c, on = new Map(); let pinch = 0; c.style.touchAction = 'none';
    const move = (dx, dy) => { const f = this.frame(); for (let i = 0; i < 3; i++) this.pan[i] += (-f.r[i] * dx + f.u[i] * dy) * f.px; };
    c.addEventListener('contextmenu', e => e.preventDefault());
    c.addEventListener('pointerdown', e => { if (e.button === 1) { e.preventDefault(); this.home(this.turn || 0); return; } c.setPointerCapture(e.pointerId); on.set(e.pointerId, [e.clientX, e.clientY, e.button === 2 || e.shiftKey]); pinch = 0; });
    c.addEventListener('pointermove', e => { const p = on.get(e.pointerId); if (!p) return; const dx = e.clientX - p[0], dy = e.clientY - p[1]; p[0] = e.clientX; p[1] = e.clientY;
      if (on.size === 2) { move(dx / 2, dy / 2); const [a, b] = [...on.values()], d = Math.hypot(a[0] - b[0], a[1] - b[1]); if (pinch) this.scale(d / pinch); pinch = d; } else if (p[2]) move(dx, dy); else { this.yaw -= dx * .0085; this.pitch = Math.max(-1.5, Math.min(1.5, this.pitch + dy * .0085)); } this.draw(); });
    for (const n of ['pointerup', 'pointercancel']) c.addEventListener(n, e => { on.delete(e.pointerId); pinch = 0; });
    c.addEventListener('wheel', e => { e.preventDefault(); this.scale(Math.exp(-e.deltaY * (e.deltaMode ? .05 : .0014))); this.draw(); }, { passive: false });
    c.addEventListener('keydown', e => { const k = { ArrowLeft: [-.12, 0], ArrowRight: [.12, 0], ArrowUp: [0, .1], ArrowDown: [0, -.1] }[e.key]; if (k) { e.preventDefault(); this.yaw += k[0]; this.pitch = Math.max(-1.5, Math.min(1.5, this.pitch + k[1])); this.draw(); } else if (e.key === '+' || e.key === '=') { this.scale(1.15); this.draw(); } else if (e.key === '-') { this.scale(1 / 1.15); this.draw(); } });
  }
  scale(k) { this.zoom = Math.max(.3, Math.min(40, this.zoom * k)); }
}
