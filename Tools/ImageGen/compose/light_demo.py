"""Interactive lighting demo: queue customers with normal maps reacting to 2D lights (WebGL, one HTML file).

usage: light_demo.py out.html
Takes the customer sprites and their normal maps from Assets (main and Alternative variants), places them like
compose_queue.py does, and writes a self-contained page: the queue walks in and idles, a lamp follows the mouse,
a hanging lamp sways and flickers, window light from the side; ambient, softness and height are adjustable.
"""
import sys, io, json, base64, pathlib
import numpy as np
from PIL import Image

sys.path.insert(0, str(pathlib.Path(__file__).parent))
from compose_queue import CAFES, placement, counter_layer, tint, light_gain

ROOT = pathlib.Path("Assets/Content/Textures/Sprites/Customers")
VARIANTS = {"main": ROOT, "alt": ROOT / "Alternative"}
HALF = 0.5  # the page works at half resolution of the level art

BG_NORMALS = pathlib.Path("Assets/Content/Textures/Sprites/Levels/Normals")  # <Level>_Normal.png, half resolution
COUNTER_NORMAL = pathlib.Path("Tools/ImageGen/out/bg_normals/Counter_Normal.png")  # full frame of the hall with the counter

SCENES = {
    # ambient: room light on unlit sides; window: side light source (x, y, z in full-res px) and color
    "01_FirstCup": dict(title="«Первая чашка» — день", ambient=[0.62, 0.57, 0.52],
                        window=dict(pos=[3300, 350, 500], color=[1.0, 0.92, 0.8], power=0.45),
                        lamp=dict(pos=[1530, 470, 260], color=[1.0, 0.78, 0.5])),
    "03_BlueRecord": dict(title="«Синяя пластинка» — вечер", ambient=[0.30, 0.32, 0.46],
                          window=dict(pos=[1400, 300, 900], color=[0.55, 0.65, 1.0], power=0.25),
                          lamp=dict(pos=[1830, 400, 240], color=[1.0, 0.72, 0.38])),
}


def uri(img, fmt="PNG", **kw):
    buf = io.BytesIO()
    img.save(buf, fmt, **kw)
    return f"data:image/{fmt.lower()};base64," + base64.b64encode(buf.getvalue()).decode()


def half(v):
    return [round(x * HALF) for x in v]


def build():
    data = {}
    for name, sc in SCENES.items():
        cfg = CAFES[name]
        back = Image.open(cfg["back"]).convert("RGBA")
        counter, _ = counter_layer(back.size)
        counter = tint(counter, light_gain(back, 0.8))
        box = counter.getbbox()
        counter = counter.crop(box)
        hw = lambda im: im.resize((round(im.width * HALF), round(im.height * HALF)), Image.LANCZOS)
        variants = {}
        for vname, folder in VARIANTS.items():
            people = []
            for n, cx, s in sorted(cfg["queue"], key=lambda q: q[2]):  # farthest first = draw order
                path, size, (x0, y0), bottom = placement(folder, n, cx, s, cfg["horizon"])
                size = (round(size[0] * HALF), round(size[1] * HALF))
                alb = Image.open(path).convert("RGBA").resize(size, Image.LANCZOS)
                nrm = Image.open(folder / "Normals" / f"{path.stem}_Normal.png").convert("RGB").resize(size, Image.LANCZOS)
                people.append(dict(albedo=uri(alb), normal=uri(nrm), x=round(x0 * HALF), bottom=round(bottom * HALF),
                                   w=size[0], h=size[1]))
            variants[vname] = people
        data[name] = dict(title=sc["title"], ambient=sc["ambient"],
                          window=dict(pos=half(sc["window"]["pos"]), color=sc["window"]["color"], power=sc["window"]["power"]),
                          lamp=dict(pos=half(sc["lamp"]["pos"]), color=sc["lamp"]["color"]),
                          bg=uri(hw(back).convert("RGB"), "JPEG", quality=88),
                          bg_normal=uri(Image.open(BG_NORMALS / f"{pathlib.Path(cfg['back']).stem}_Normal.png").convert("RGB")
                                         .resize((round(back.width * HALF), round(back.height * HALF)), Image.LANCZOS)),
                          counter=dict(img=uri(hw(counter)), normal=uri(hw(Image.open(COUNTER_NORMAL).convert("RGB").resize(back.size).crop(box))),
                                       x=round(box[0] * HALF), y=round(box[1] * HALF)),
                          size=[round(back.width * HALF), round(back.height * HALF)], variants=variants)
    return data


PAGE = r"""<!DOCTYPE html>
<html lang="ru"><head><meta charset="utf-8"><title>Посетители: нормали и свет</title>
<style>
 body{margin:0;background:#1d1b22;color:#e9e2d6;font:14px/1.4 system-ui,sans-serif}
 .wrap{max-width:1400px;margin:0 auto;padding:12px}
 canvas{width:100%;display:block;border-radius:6px;cursor:crosshair;background:#000}
 .panel{display:flex;flex-wrap:wrap;gap:8px 18px;align-items:center;margin:10px 0}
 .panel label{display:flex;align-items:center;gap:6px;white-space:nowrap}
 select,button{background:#2c2833;color:#e9e2d6;border:1px solid #4a4452;border-radius:4px;padding:4px 8px}
 button{cursor:pointer} input[type=range]{width:110px}
 .hint{color:#a79f93;font-size:13px}
</style></head><body><div class="wrap">
<div class="panel">
 <select id="cafe"></select>
 <select id="variant"><option value="main">основной вариант</option><option value="alt">альтернативный (грубее)</option></select>
 <select id="mode"><option value="0">свет</option><option value="1">без света (как нарисовано)</option><option value="2">карта нормалей</option><option value="3">свет без нормалей</option></select>
 <button id="arrive">приход очереди</button>
</div>
<canvas id="c"></canvas>
<div class="panel">
 <label><input type="checkbox" id="mouse" checked>лампа у курсора</label>
 <label><input type="checkbox" id="lamp" checked>подвесная лампа качается</label>
 <label><input type="checkbox" id="flicker">мерцание</label>
 <label><input type="checkbox" id="window" checked>свет из окна</label>
 <label><input type="checkbox" id="bgn" checked>нормали зала</label>
 <label><input type="checkbox" id="idle" checked>айдл</label>
</div>
<div class="panel">
 <label>окружение <input type="range" id="ambient" min="0" max="150" value="100"></label>
 <label>яркость ламп <input type="range" id="power" min="0" max="250" value="100"></label>
 <label>мягкость <input type="range" id="wrap" min="0" max="100" value="35"></label>
 <label>высота лампы у курсора <input type="range" id="height" min="20" max="600" value="140"></label>
 <label>свет на зал <input type="range" id="bgk" min="0" max="100" value="70"></label>
</div>
<div class="hint">Лампа у курсора следует за мышью, колесо — высота. Посетители освещаются по карте нормалей,
зал — по своей карте нормалей (сгенерирована, «нормали зала»), стойка — по своей; «свет на зал» — насколько сильно. «Свет без нормалей» — для сравнения: так выглядело бы
простое затемнение спрайта.</div>
</div>
<script>
const DATA = __DATA__;
const $ = id => document.getElementById(id);
const cv = $('c'), gl = cv.getContext('webgl', {premultipliedAlpha: false});
const VS = `attribute vec2 a; uniform vec4 r; uniform vec2 res; varying vec2 uv; varying vec2 px;
 void main(){ uv=a; px=r.xy+a*r.zw; vec2 c=px/res*2.0-1.0; gl_Position=vec4(c.x,-c.y,0,1); }`;
const FS = `precision mediump float; varying vec2 uv; varying vec2 px;
 uniform sampler2D alb, nrm; uniform int mode; uniform float lit, useN, wrap;
 uniform vec3 amb; uniform vec3 lp[3]; uniform vec3 lc[3]; uniform float lr[3];
 void main(){
  vec4 a=texture2D(alb,uv); if(a.a<0.01) discard;
  vec3 n=vec3(0.0,0.0,1.0);
  if(useN>0.5){ n=texture2D(nrm,uv).xyz*2.0-1.0; n.y=-n.y; n=normalize(n); }
  if(mode==2){ gl_FragColor=vec4(useN>0.5? texture2D(nrm,uv).rgb : vec3(0.5,0.5,1.0), a.a); return; }
  if(mode==1){ gl_FragColor=a; return; }
  vec3 light=amb;
  for(int i=0;i<3;i++){
   vec3 L=lp[i]-vec3(px,0.0); float d=length(L); L/=d;
   float diff=max((dot(n,L)+wrap)/(1.0+wrap),0.0);
   light+=lc[i]*diff/(1.0+pow(d/lr[i],2.0));
  }
  gl_FragColor=vec4(a.rgb*mix(vec3(1.0),light,lit),a.a);
 }`;
function sh(t,s){const o=gl.createShader(t);gl.shaderSource(o,s);gl.compileShader(o);
 if(!gl.getShaderParameter(o,gl.COMPILE_STATUS))throw gl.getShaderInfoLog(o);return o;}
const pr=gl.createProgram(); gl.attachShader(pr,sh(gl.VERTEX_SHADER,VS)); gl.attachShader(pr,sh(gl.FRAGMENT_SHADER,FS));
gl.linkProgram(pr); gl.useProgram(pr);
const U={}; ['r','res','alb','nrm','mode','lit','useN','wrap','amb','lp','lc','lr'].forEach(k=>U[k]=gl.getUniformLocation(pr,k));
const buf=gl.createBuffer(); gl.bindBuffer(gl.ARRAY_BUFFER,buf);
gl.bufferData(gl.ARRAY_BUFFER,new Float32Array([0,0,1,0,0,1,0,1,1,0,1,1]),gl.STATIC_DRAW);
const al=gl.getAttribLocation(pr,'a'); gl.enableVertexAttribArray(al); gl.vertexAttribPointer(al,2,gl.FLOAT,false,0,0);
gl.enable(gl.BLEND); gl.blendFunc(gl.SRC_ALPHA,gl.ONE_MINUS_SRC_ALPHA);
gl.uniform1i(U.alb,0); gl.uniform1i(U.nrm,1);

const cache={};
function tex(src){ if(cache[src]) return cache[src];
 const t=gl.createTexture(), im=new Image(); t.ready=false;
 im.onload=()=>{gl.bindTexture(gl.TEXTURE_2D,t);
  gl.pixelStorei(gl.UNPACK_COLORSPACE_CONVERSION_WEBGL,gl.NONE);
  gl.texImage2D(gl.TEXTURE_2D,0,gl.RGBA,gl.RGBA,gl.UNSIGNED_BYTE,im);
  [gl.TEXTURE_WRAP_S,gl.TEXTURE_WRAP_T].forEach(p=>gl.texParameteri(gl.TEXTURE_2D,p,gl.CLAMP_TO_EDGE));
  gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MIN_FILTER,gl.LINEAR); t.ready=true;};
 im.src=src; return cache[src]=t; }
const flat=gl.createTexture(); gl.bindTexture(gl.TEXTURE_2D,flat);
gl.texImage2D(gl.TEXTURE_2D,0,gl.RGBA,1,1,0,gl.RGBA,gl.UNSIGNED_BYTE,new Uint8Array([128,128,255,255]));

for(const k in DATA){const o=document.createElement('option');o.value=k;o.textContent=DATA[k].title;$('cafe').append(o);}
let scene, t0=performance.now(), arriveAt=-10, mouse=[0,0];
const seeds=[...Array(8)].map((_,i)=>({f:0.55+0.23*((i*37)%7)/7, p:i*1.7, sway:0.6+((i*53)%5)/5}));
function setScene(){ scene=DATA[$('cafe').value]; cv.width=scene.size[0]; cv.height=scene.size[1];
 gl.viewport(0,0,cv.width,cv.height); mouse=[scene.lamp.pos[0]-220, scene.lamp.pos[1]+120]; arriveAt=performance.now()/1000; }
$('cafe').onchange=setScene; $('arrive').onclick=()=>arriveAt=performance.now()/1000;
cv.onmousemove=e=>{const b=cv.getBoundingClientRect(); mouse=[(e.clientX-b.left)/b.width*cv.width,(e.clientY-b.top)/b.height*cv.height];};
cv.onwheel=e=>{e.preventDefault(); const h=$('height'); h.value=+h.value-Math.sign(e.deltaY)*20;};

function draw(texA, texN, x, y, w, h, useN, lit){
 if(!texA.ready) return;
 gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D,texA);
 gl.activeTexture(gl.TEXTURE1); gl.bindTexture(gl.TEXTURE_2D,texN&&texN.ready?texN:flat);
 gl.uniform4f(U.r,x,y,w,h); gl.uniform1f(U.useN,useN); gl.uniform1f(U.lit,lit);
 gl.drawArrays(gl.TRIANGLES,0,6);
}
const ease=t=>t<=0?0:t>=1?1:1-Math.pow(1-t,3);
function frame(now){
 const t=now/1000, mode=+$('mode').value, P=$('power').value/100;
 gl.uniform2f(U.res,cv.width,cv.height); gl.uniform1i(U.mode,mode===3?0:mode);
 gl.uniform1f(U.wrap,$('wrap').value/100);
 const am=$('ambient').value/100; gl.uniform3f(U.amb,scene.ambient[0]*am,scene.ambient[1]*am,scene.ambient[2]*am);
 // lights: 0 mouse lamp, 1 hanging lamp, 2 window
 const L=scene.lamp, W=scene.window;
 let fl=1; if($('flicker').checked){ fl=0.82+0.18*Math.sin(t*23)*Math.sin(t*7.3)+(Math.random()<0.03?-0.35:0); }
 const sw=$('lamp').checked?Math.sin(t*1.3)*90:0;
 const pos=[[mouse[0],mouse[1],+$('height').value],[L.pos[0]+sw,L.pos[1],L.pos[2]],W.pos];
 const on=[$('mouse').checked,$('lamp').checked,$('window').checked];
 const col=[[1.0,0.8,0.55],L.color,W.color], rad=[260,320,1400], k=[P,P*fl,W.power];
 gl.uniform3fv(U.lp,pos.flat()); gl.uniform1fv(U.lr,rad);
 gl.uniform3fv(U.lc,col.map((c,i)=>c.map(v=>on[i]?v*k[i]:0)).flat());
 gl.clearColor(0,0,0,1); gl.clear(gl.COLOR_BUFFER_BIT);
 const bgk=$('bgk').value/100, useN=mode===3?0:1;
 draw(tex(scene.bg),tex(scene.bg_normal),0,0,cv.width,cv.height,$('bgn').checked&&useN?1:0,bgk);
 const ppl=scene.variants[$('variant').value], idle=$('idle').checked;
 ppl.forEach((p,i)=>{
  const order=ppl.length-1-i;                 // first in line arrives first
  const a=ease((t-arriveAt-order*0.35)/1.4);
  const s=seeds[i];
  const walk=(1-a)*(cv.width-p.x+60), step=a<1?Math.abs(Math.sin((t-arriveAt)*9+i))*6*(1-a):0;
  const breathe=idle?1+0.007*Math.sin(t*s.f*2+s.p):1, sway=idle?Math.sin(t*s.f+s.p)*1.6*s.sway:0;
  const h=p.h*breathe;
  draw(tex(p.albedo),tex(p.normal),p.x+walk+sway,p.bottom-h-step,p.w,h,useN,1);
 });
 const c=scene.counter, ct=tex(c.img);
 draw(ct,tex(c.normal),c.x,c.y,ct.w||0,ct.h||0,$('bgn').checked&&useN?1:0,bgk);
 requestAnimationFrame(frame);
}
// counter texture needs its size
for(const k in DATA){const c=DATA[k].counter, im=new Image(); im.onload=()=>{const t=tex(c.img); t.w=im.width; t.h=im.height;}; im.src=c.img;}
setScene(); requestAnimationFrame(frame);
</script></body></html>
"""


def main():
    out = pathlib.Path(sys.argv[1])
    out.parent.mkdir(parents=True, exist_ok=True)
    html = PAGE.replace("__DATA__", json.dumps(build()))
    out.write_text(html, encoding="utf-8")
    print(out, f"{len(html) / 1e6:.1f} MB")


if __name__ == "__main__":
    main()
