// Desenha a tela do jogo por cima do 3D como o Unity faz: mistura em luz linear, imagens com mipmap e mascara com borda suave.
import * as T from 'three';
const SPR={};
const tela2=(w,h,f)=>{const c=document.createElement('canvas');c.width=w;c.height=h;f(c.getContext('2d'));return c;};
const textura=(c,mip)=>{const t=new T.CanvasTexture(c);t.colorSpace=T.SRGBColorSpace;t.generateMipmaps=!!mip;t.minFilter=mip?T.LinearMipmapNearestFilter:T.LinearFilter;t.magFilter=T.LinearFilter;return t;};
// parecidos com os do Unity: Background 32x32 com borda de 10, Knob redondo
const sprite=n=>SPR[n]??=!n?textura(tela2(4,4,g=>{g.fillStyle='#fff';g.fillRect(0,0,4,4);})):n.includes('Knob')?textura(tela2(64,64,g=>{g.fillStyle='#fff';g.beginPath();g.arc(32,32,30,0,7);g.fill();}),true):textura(tela2(32,32,g=>{g.fillStyle='#fff';g.beginPath();g.roundRect(.5,.5,31,31,7);g.fill();}));
const VS='varying vec2 vUv;varying vec2 vP;void main(){vUv=uv;vec4 w=modelMatrix*vec4(position,1.);vP=w.xy;gl_Position=projectionMatrix*viewMatrix*w;}';
const FS='uniform sampler2D map;uniform vec4 cor;uniform vec4 clipe;uniform vec2 suave;uniform float vies;varying vec2 vUv;varying vec2 vP;void main(){vec4 t=texture2D(map,vUv,vies);float a=t.a*cor.a;vec2 m=clamp((clipe.zw-clipe.xy-abs(vP*2.-clipe.xy-clipe.zw))*.25/(.25*suave+1.),0.,1.);gl_FragColor=vec4(t.rgb*cor.rgb,a*m.x*m.y);}';
const cheio=(fs,u)=>{const m=new T.Mesh(new T.PlaneGeometry(2,2),new T.ShaderMaterial({vertexShader:'varying vec2 v;void main(){v=uv;gl_Position=vec4(position.xy,0.,1.);}',fragmentShader:fs,uniforms:u,depthTest:false,depthWrite:false,blending:T.NoBlending,toneMapped:false}));m.frustumCulled=false;return m;};
const lin=c=>{const k=new T.Color().setRGB(c[0],c[1],c[2],T.SRGBColorSpace);return new T.Vector4(k.r,k.g,k.b,c[3]);};
export async function criaHud(r,W,H,nos,estado,op={}){
 await document.fonts.load('60px Baloo');
 const d=r.getPixelRatio(),PW=Math.round(W*d),PH=Math.round(H*d),z=PW/1920;
 const rt=new T.WebGLRenderTarget(PW,PH,{type:T.HalfFloatType,depthBuffer:false,minFilter:T.NearestFilter,magFilter:T.NearestFilter});
 const copia=new T.FramebufferTexture(PW,PH);copia.minFilter=copia.magFilter=T.NearestFilter;
 const cena=new T.Scene(),cam=new T.OrthographicCamera(0,1920,1080,0,-10,10);
 const fundo=cheio('uniform sampler2D m;varying vec2 v;void main(){vec3 c=texture2D(m,v).rgb;gl_FragColor=vec4(mix(c/12.92,pow((c+.055)/1.055,vec3(2.4)),step(.04045,c)),1.);}',{m:{value:copia}});fundo.renderOrder=-1;cena.add(fundo);
 const fim=new T.Scene();fim.add(cheio('uniform sampler2D m;varying vec2 v;void main(){vec3 c=clamp(texture2D(m,v).rgb,0.,1.);gl_FragColor=vec4(mix(c*12.92,1.055*pow(c,vec3(1./2.4))-.055,step(.0031308,c)),1.);}',{m:{value:rt.texture}}));
 const imgs={};const ld=new T.TextureLoader();
 const img=async n=>imgs[n]??=await ld.loadAsync('/jogo/Imagens/'+n+'.png').then(t=>{t.colorSpace=T.SRGBColorSpace;t.generateMipmaps=true;t.minFilter=op.tri?T.LinearMipmapLinearFilter:T.LinearMipmapNearestFilter;t.magFilter=T.LinearFilter;return t;});
 for(const n of ['Mapa_andar','Mapa_cone','Mapa_seta','Mapa_servidor','Mapa_gerador','Mapa_cofre','Mapa_destruido','Mapa_chefe','Chefe_rosto','Dano','Velocidade','Carimbo','Mapa_prova','Carimbo_demissao','Jornal_chefe'])await img(n).catch(()=>{});
 const N=[];
 // retangulo cortado em nove, com a borda no tamanho certo
 const nove=(w,h,b)=>{const ax=(s)=>{const k=2*b>s?s/2:b;return [0,k,s-k,s];},X=ax(w),Y=ax(h),U=[0,10/32,22/32,1],p=[],u=[],ix=[];for(let j=0;j<4;j++)for(let i=0;i<4;i++){p.push(X[i],Y[j],0);u.push(U[i],U[j]);}for(let j=0;j<3;j++)for(let i=0;i<3;i++){const a=j*4+i;ix.push(a,a+1,a+5,a,a+5,a+4);}const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('uv',new T.Float32BufferAttribute(u,2));g.setIndex(ix);return g;};
 nos.forEach((n,i)=>{const g=new T.Group(),pai=n.p<0?null:N[n.p],pt=pai?pai.n.t:[1920,1080],pv=pai?pai.n.v:[0,0];const o={n,g,base:[(n.a[0]-pv[0])*pt[0],(n.a[1]-pv[1])*pt[1]],m:null,clipe:pai?.clipe,suave:pai?.suave};
  if(n.mask){o.mascara=n.mask;}
  if(n.k!=='nada'){const u={map:{value:null},cor:{value:new T.Vector4(1,1,1,1)},clipe:{value:new T.Vector4(-1e4,-1e4,1e4,1e4)},suave:{value:new T.Vector2()},vies:{value:n.k==='raw'?(op.vies??0):0}};
   const mat=new T.ShaderMaterial({vertexShader:VS,fragmentShader:FS,uniforms:u,transparent:true,depthTest:false,depthWrite:false,toneMapped:false,side:T.DoubleSide});
   let ge;if(n.k==='img'&&!n.sp.includes('Knob'))ge=nove(n.t[0],n.t[1],5/n.ppu);else{ge=new T.PlaneGeometry(1,1);if(n.k!=='txt')ge.scale(n.t[0],n.t[1],1);ge.translate(n.k==='txt'?0:n.t[0]/2,n.k==='txt'?0:n.t[1]/2,0);}
   if(n.k==='img')u.map.value=sprite(n.sp);
   o.m=new T.Mesh(ge,mat);o.m.frustumCulled=false;o.m.renderOrder=i;if(n.k!=='txt')o.m.position.set(-n.v[0]*n.t[0],-n.v[1]*n.t[1],0);g.add(o.m);}
  (pai?pai.g:cena).add(g);N.push(o);});
 const escreve=(o,txt)=>{if(o.txt===txt)return;o.txt=txt;const n=o.n,L=String(txt).split('\n'),f=n.tam;const med=tela2(4,4,()=>{}).getContext('2d');med.font=f+'px Baloo';const w=Math.ceil(Math.max(2,...L.map(t=>med.measureText(t).width)))+8,h=Math.ceil(L.length*f*1.602)+8;
  const c=tela2(Math.max(1,Math.round(w*z)),Math.max(1,Math.round(h*z)),g=>{g.scale(z,z);g.font=f+'px Baloo';g.fillStyle='#fff';const esq=n.al==='MiddleLeft';g.textAlign=esq?'left':'center';L.forEach((t,k)=>g.fillText(t,esq?4:w/2,h/2+.277*f+(k-(L.length-1)/2)*f*1.602));});
  o.m.material.uniforms.map.value?.dispose();o.m.material.uniforms.map.value=textura(c);const W2=c.width/z,H2=c.height/z;o.m.scale.set(W2,H2,1);
  const cx=(.5-n.v[0])*n.t[0],cy=(.5-n.v[1])*n.t[1];o.m.position.set(n.al==='MiddleLeft'?-n.v[0]*n.t[0]-4+W2/2:cx,cy,0);};
 // barra que enche e esvazia: o Unity refaz o retangulo no tamanho novo, com os cantos do mesmo jeito
 const largura=(o,w)=>{const n=o.n;if(n.k!=='img'||n.sp.includes('Knob')||w===(o.w??n.t[0]))return;o.w=w;o.m.visible=w>.01;if(!o.m.visible)return;o.m.geometry.dispose();o.m.geometry=nove(w,n.t[1],5/n.ppu);o.m.position.x=-n.v[0]*w;};
 const hud={nos:N,vies:v=>N.forEach(o=>{if(o.n.k==='raw')o.m.material.uniforms.vies.value=v;}),
  muda(es){for(const [i,vis,x,y,rot,s,cor,tex,txt,w] of es){const o=N[i];if(!vis){o.g.visible=false;continue;}o.g.visible=true;o.g.position.set(o.base[0]+x,o.base[1]+y,0);o.g.rotation.z=rot;o.g.scale.set(s,s,1);if(o.m){o.m.material.uniforms.cor.value.copy(lin(cor));if(o.n.k==='raw')o.m.material.uniforms.map.value=imgs[tex];if(o.n.k==='txt')escreve(o,txt);if(w!==undefined)largura(o,w);}}},
  mostra(nome,v){N.filter(o=>o.n.n===nome).forEach(o=>o.g.visible=v);},texto(nome,t){N.filter(o=>o.n.n===nome).forEach(o=>escreve(o,t));},
  desenha(){cena.updateMatrixWorld(true);for(const o of N)if(o.mascara){const v=new T.Vector3().setFromMatrixPosition(o.g.matrixWorld),x=v.x-o.n.v[0]*o.n.t[0],y=v.y-o.n.v[1]*o.n.t[1];const c=[x,y,x+o.n.t[0],y+o.n.t[1]];o.g.traverse(q=>{if(q.material?.uniforms?.clipe){q.material.uniforms.clipe.value.set(...c);q.material.uniforms.suave.value.set(...o.mascara);}});}
   r.copyFramebufferToTexture(copia);const tm=r.toneMapping;r.toneMapping=T.NoToneMapping;r.setRenderTarget(rt);r.render(cena,cam);r.setRenderTarget(null);r.render(fim,cam);r.toneMapping=tm;}};
 hud.muda(estado);return hud;}
