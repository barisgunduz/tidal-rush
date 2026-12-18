// Bake the Unity Simple sprites from geometry. Run from the project root with Node 22+.
const fs = require('node:fs');
const { crc32, deflateSync } = require('node:zlib');
const dir = 'Assets/UI/Generated';
const navy = [15,20,32], slate = [30,42,69], light = [38,51,82];
const teal = [79,209,197], orange = [246,173,85], white = [232,236,244];
const muted = [139,147,167], green = [28,95,79];
const clamp = n => Math.max(0, Math.min(1,n));
const mix = (a,b,t) => a.map((v,i) => Math.round(v+(b[i]-v)*clamp(t)));

function chunk(type, data) {
    const bytes = Buffer.alloc(data.length+12);
    bytes.writeUInt32BE(data.length);
    bytes.write(type,4);
    data.copy(bytes,8);
    bytes.writeUInt32BE(crc32(bytes.subarray(4,-4)),bytes.length-4);
    return bytes;
}

// Pixel centers are half integral. The distance field gives a one-pixel
// coverage ramp for both edges of a ring, with no transparent black fringe.
function bake(name,w,h,paint,pad=0) {
    const header = Buffer.alloc(13);
    header.writeUInt32BE(w);
    header.writeUInt32BE(h,4);
    header[8]=8;
    header[9]=6;
    const stride = w*4+1;
    const data = Buffer.alloc(h*stride);
    for (let y=0;y<h;y++) {
        for (let x=0;x<w;x++) {
            const dx = Math.abs(x+0.5-w/2)-w/2+pad+24;
            const dy = Math.abs(y+0.5-h/2)-h/2+pad+24;
            const depth = 24-Math.hypot(Math.max(0,dx),Math.max(0,dy))-Math.min(0,Math.max(dx,dy));
            const [rgb,alpha] = paint(depth,(y+0.5-pad)/(h-2*pad));
            const offset = y*stride+1+x*4;
            data.set(rgb,offset);
            data[offset+3] = Math.round(255*clamp(alpha));
        }
    }
    fs.writeFileSync(dir+'/'+name+'.png',Buffer.concat([
        Buffer.from('89504e470d0a1a0a','hex'), chunk('IHDR',header),
        chunk('IDAT',deflateSync(data,{level:9})),chunk('IEND',Buffer.alloc(0))
    ]));
}

for (const w of [630,828]) {
    const suffix = w===630 ? '' : 'Wide';
    for (const [name,base] of [['Teal',teal],['Orange',orange],['Slate',slate]]) {
        bake('ButtonFill'+name+suffix,w,115,(d,y)=>{
            const dark = base===slate;
            const top = mix(base,dark?light:white,dark?0.86:0.13);
            const bottom = mix(base,navy,dark?0.38:0.16);
            const face = mix(top,bottom,y);
            const inset = clamp(1-Math.abs(d-3.5))*0.16;
            return [mix(face,white,inset*(1-y)),d+0.5];
        });
    }
    const mask = [255,255,255];
    bake('ButtonRing'+suffix,w,115,d=>[mask,Math.min(d+0.5,2.5-d)]);
    bake('ButtonGlow'+suffix,w+56,171,d=>[mask,0.65*Math.exp(Math.min(d,0)/8)*clamp((d+28)/6)],28);
    bake('ButtonShadow'+suffix,w+24,139,d=>[mask,Math.exp(Math.min(d,0)/4)*clamp((d+12)/4)],12);
}

function panel(name,height,accent) {
    bake(name,828,height,(d,y)=>{
        const face = mix(navy,accent?green:slate,accent?0.28-0.18*y:0.5-0.4*y);
        const edge = mix(face,accent?teal:muted,accent?0.73:0.46);
        const ring = clamp(2.5-d);
        return [mix(face,edge,ring),clamp(d+0.5)*(0.93+0.07*ring)];
    });
}
panel('StatBoxTeal',273,true);
panel('StatBoxNeutral',273,false);
panel('AudioPanelBg',350,false);
